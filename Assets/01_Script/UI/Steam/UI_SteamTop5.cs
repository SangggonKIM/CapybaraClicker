using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Steam ID 입력을 SteamManager에 넘기고, 조회 결과(아바타, 닉네임, 보유 게임 수, TOP 5와 게임 이미지, 오류 문구)를 그리는 화면
public class UI_SteamTop5 : MonoBehaviour
{
    private const int RowCount = 5;
    private const string EmptyGuide = "Steam ID를 입력하고 조회를 누르세요.";
    private const string LoadingText = "불러오는 중...";
    private const string NoPlayedGames = "플레이 기록이 있는 게임이 없습니다.";

    [SerializeField] private TMP_InputField _steamIdInput;
    [SerializeField] private Button _searchButton;
    [SerializeField] private TMP_Text _nicknameText;
    [SerializeField] private TMP_Text _totalGamesText;
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private TMP_Text[] _gameNameTexts = new TMP_Text[RowCount];
    [SerializeField] private TMP_Text[] _playtimeTexts = new TMP_Text[RowCount];
    [SerializeField] private RawImage _avatarImage;

    // 아바타 뒤의 테두리. 아바타가 도착했을 때만 켠다.
    [SerializeField] private GameObject _avatarFrame;
    [SerializeField] private RawImage[] _gameImages = new RawImage[RowCount];

    // 막대 차트의 채움 부분. 왼쪽에 붙어 있고, 오른쪽 앵커(anchorMax.x)로 길이를 정한다.
    [SerializeField] private RectTransform[] _playtimeBarFills = new RectTransform[RowCount];

    private void Start()
    {
        // 1단계: 연결이 빠졌으면 바로 알린다
        if (SteamManager.Instance == null)
        {
            throw new InvalidOperationException("씬에 SteamManager가 없습니다.");
        }

        if (_gameNameTexts.Length != RowCount || _playtimeTexts.Length != RowCount
            || _gameImages.Length != RowCount || _playtimeBarFills.Length != RowCount)
        {
            throw new InvalidOperationException($"순위 줄은 {RowCount}개씩 연결해야 합니다.");
        }

        // 2단계: 매니저 알림을 구독하고 버튼을 연결한다
        SteamManager.Instance.OnTop5Changed += Refresh;
        _searchButton.onClick.AddListener(OnSearchClicked);

        // 3단계: 처음 상태를 그린다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌을 수 있으니 확인하고 해제한다
        if (SteamManager.Instance != null)
        {
            SteamManager.Instance.OnTop5Changed -= Refresh;
        }
    }

    private void OnSearchClicked()
    {
        SteamManager.Instance.RequestTop5(_steamIdInput.text);
    }

    // 매니저 상태로 화면 전체를 다시 그린다
    private void Refresh()
    {
        SteamManager manager = SteamManager.Instance;
        SteamTop5Result result = manager.LastResult;

        // 1단계: 불러오는 중이면 버튼을 막고 표를 비운다 (매니저가 이전 이미지를 이미 지웠다)
        _searchButton.interactable = !manager.IsLoading;
        if (manager.IsLoading)
        {
            ClearProfile();
            _messageText.text = LoadingText;
            return;
        }

        // 2단계: 아직 조회 전이거나 실패면 표를 비우고 문구만 보인다
        if (result == null || !result.IsSuccess)
        {
            ClearProfile();
            _messageText.text = result == null ? EmptyGuide : result.Message;
            return;
        }

        // 3단계: 성공이면 프로필과 TOP 5를 그리고, 도착한 이미지를 붙인다
        DrawProfile(result.Data);
        DrawImages(manager);
        _messageText.text = result.Data.top5_games.Count == 0 ? NoPlayedGames : string.Empty;
    }

    private void DrawProfile(SteamTop5DTO data)
    {
        _nicknameText.text = $"{data.nickname}의 게임 플레이 기록";
        _totalGamesText.text = $"보유 게임 {data.total_games}개";

        // 받은 순위만큼 채우고 나머지 줄은 비운다. 막대는 가장 긴 시간을 꽉 찬 길이로 둔다.
        float maxHours = SteamPlaytimeChart.GetMaxHours(data.top5_games);
        for (int i = 0; i < RowCount; i++)
        {
            bool hasGame = i < data.top5_games.Count;
            SteamGameDTO game = hasGame ? data.top5_games[i] : null;
            _gameNameTexts[i].text = hasGame ? $"{game.rank}위  {game.name}" : string.Empty;
            _playtimeTexts[i].text = hasGame ? $"{game.playtime_hours:0.0}시간" : string.Empty;
            SetBar(_playtimeBarFills[i], hasGame ? SteamPlaytimeChart.GetRatio(game.playtime_hours, maxHours) : 0f);
        }
    }

    // 매니저가 받아 둔 이미지를 붙인다. 아직 없으면 칸을 숨긴다.
    private void DrawImages(SteamManager manager)
    {
        SetAvatar(manager.AvatarTexture);
        for (int i = 0; i < RowCount; i++)
        {
            SetImage(_gameImages[i], manager.GetGameTexture(i));
        }
    }

    private void SetAvatar(Texture2D texture)
    {
        SetImage(_avatarImage, texture);
        _avatarFrame.SetActive(texture != null);
    }

    private void ClearProfile()
    {
        _nicknameText.text = string.Empty;
        _totalGamesText.text = string.Empty;
        SetAvatar(null);
        for (int i = 0; i < RowCount; i++)
        {
            _gameNameTexts[i].text = string.Empty;
            _playtimeTexts[i].text = string.Empty;
            SetImage(_gameImages[i], null);
            SetBar(_playtimeBarFills[i], 0f);
        }
    }

    private static void SetBar(RectTransform fill, float ratio)
    {
        fill.anchorMax = new Vector2(ratio, fill.anchorMax.y);
    }

    private static void SetImage(RawImage image, Texture2D texture)
    {
        image.texture = texture;
        image.enabled = texture != null;
    }
}
