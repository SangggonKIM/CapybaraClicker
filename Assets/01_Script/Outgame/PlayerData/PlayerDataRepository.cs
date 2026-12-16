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

    public bool IsLoaded => _isLoaded;

    // 서버 로드/저장
    public async UniTask<PlayerDataLoadResult> LoadAsync()
    {
        // 1단계: 서버에 플레이어 데이터를 요청한다
        ServerResponse response = await ServerApi.GetAsync("/player");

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

    public async UniTask SaveAsync()
    {
        // 불러오기 전에는 빈 데이터로 서버를 덮어쓰지 않도록 저장하지 않는다
        if (!_isLoaded)
        {
            Debug.LogWarning("플레이어 데이터를 불러오기 전이라 서버에 저장하지 않습니다.");
            return;
        }

        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json);
        if (response.IsSuccess)
        {
            Debug.Log("서버 저장 완료!");
        }
        else
        {
            Debug.Log("서버 저장 실패!");
        }
    }

    // 재화 저장/불러오기
    // 업그레이트 레벨 저장/불러오기

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        Debug.Log("저장");

        _data.currencies[currency.Type] = currency.Amount;

        SaveAsync().Forget();
    }

    public int LoadLevel(UpgradeType type)
    {
        return (int)_data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        Debug.Log("저장");

        _data.upgrades[type] = level;

        SaveAsync().Forget();
    }
}
