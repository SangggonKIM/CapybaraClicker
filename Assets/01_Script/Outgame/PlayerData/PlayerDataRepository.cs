using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 캐싱하고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 서버에서 한 번이라도 불러왔는지. 불러오기 전 빈 데이터로 서버를 덮어쓰지 않게 막는다
    private bool _isLoaded;

    // 로그인으로 받은 접근 토큰. 서버 요청마다 Authorization 헤더로 보낸다
    private readonly string _accessToken;

    public bool IsLoaded => _isLoaded;

    // 재화가 캐시에 기록되면 그 종류를 알린다
    public event Action<CurrencyType> OnCurrencyRecorded;

    // 업그레이드 레벨이 캐시에 기록되면 알린다
    public event Action OnUpgradeRecorded;

    public PlayerDataRepository(string accessToken)
    {
        _accessToken = accessToken;
    }

    // 서버 로드/저장
    public async UniTask<PlayerDataLoadResult> LoadAsync()
    {
        // 1단계: 서버에 플레이어 데이터를 요청한다
        ServerResponse response = await ServerApi.GetAsync("/player", _accessToken);

        // 2단계: 응답을 결과로 바꾼다
        PlayerDataLoadResult result = ParseLoadResponse(response);

        // 3단계: 성공했을 때만 캐시를 바꾸고 불러온 상태로 표시한다
        if (result.IsSuccess)
        {
            _data = result.Data;
            _isLoaded = true;
        }

        return result;
    }

    // 서버 응답을 불러오기 결과로 바꾼다. 네트워크 없이 테스트할 수 있도록 따로 뺐다
    public static PlayerDataLoadResult ParseLoadResponse(ServerResponse response)
    {
        // 1단계: 응답이 없거나 성공 코드가 아니면 그 코드로 실패를 돌려준다
        if (response == null)
        {
            return PlayerDataLoadResult.Failure(0);
        }

        if (!response.IsSuccess)
        {
            return PlayerDataLoadResult.Failure(response.StatusCode);
        }

        // 2단계: 본문을 읽는다. 깨진 JSON이나 빈 본문은 실패로 돌려준다
        PlayerData data;
        try
        {
            data = JsonConvert.DeserializeObject<PlayerData>(response.Body ?? string.Empty);
        }
        catch (JsonException e)
        {
            Debug.LogError($"플레이어 데이터를 읽을 수 없습니다: {e.Message}");
            return PlayerDataLoadResult.Failure(response.StatusCode);
        }

        if (data == null)
        {
            return PlayerDataLoadResult.Failure(response.StatusCode);
        }

        // 3단계: 빠진 항목은 빈 목록으로 채운다
        data.currencies ??= new Dictionary<CurrencyType, double>();
        data.upgrades ??= new Dictionary<UpgradeType, double>();

        return PlayerDataLoadResult.Success(response.StatusCode, data);
    }

    // 캐시 전체를 서버에 저장하고, 서버에 저장했는지 돌려준다.
    // 데이터는 첫 대기 전에 직렬화하므로, 호출한 순간의 캐시가 그대로 보내진다.
    public async UniTask<bool> SaveAsync()
    {
        // 1단계: 불러오기 전에는 빈 데이터로 서버를 덮어쓰지 않도록 저장하지 않는다
        if (!_isLoaded)
        {
            Debug.LogWarning("플레이어 데이터를 불러오기 전이라 서버에 저장하지 않습니다.");
            return false;
        }

        // 2단계: 지금 캐시를 직렬화해 서버에 보낸다
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _accessToken);

        // 3단계: 결과를 남기고 돌려준다
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료!");
            return true;
        }

        Debug.LogWarning($"서버 저장 실패(응답 코드 {response.StatusCode}). 다음 자동 저장 때 다시 시도합니다.");
        return false;
    }

    // 재화 저장/불러오기
    // 업그레이트 레벨 저장/불러오기

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    // 재화를 캐시에 기록하고 어떤 재화가 바뀌었는지 알린다. 서버로 보내는 시점은 PlayerDataManager가 정한다.
    public void Save(Currency currency)
    {
        // 1단계: 캐시에 기록한다
        _data.currencies[currency.Type] = currency.Amount;

        // 2단계: 바뀐 재화 종류를 알린다
        OnCurrencyRecorded?.Invoke(currency.Type);
    }

    public int LoadLevel(UpgradeType type)
    {
        return (int)_data.upgrades.GetValueOrDefault(type);
    }

    // 업그레이드 레벨을 캐시에 기록하고 바뀌었다고 알린다. 서버로 보내는 시점은 PlayerDataManager가 정한다.
    public void SaveLevel(UpgradeType type, int level)
    {
        // 1단계: 캐시에 기록한다
        _data.upgrades[type] = level;

        // 2단계: 업그레이드가 바뀌었다고 알린다
        OnUpgradeRecorded?.Invoke();
    }
}
