using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 조회 결과의 요약 카드(총 플레이 시간, 해 본 게임 수, 안 한 게임 수)와 최근 2주 플레이 목록을 그리는 화면
public class UI_SteamSummary : MonoBehaviour
{
    private const int RecentRowCount = SteamManager.MaxRecentCount;
    private const string NoRecentGames = "최근 2주 동안 플레이한 게임이 없습니다.";

    // 조회에 성공했을 때만 켜는 영역 전체
    [SerializeField] private GameObject _contentRoot;

    [SerializeField] private TMP_Text _totalPlaytimeText;
    [SerializeField] private TMP_Text _playedGamesText;
    [SerializeField] private TMP_Text _unplayedGamesText;

    [SerializeField] private TMP_Text _recentEmptyText;
    [SerializeField] private GameObject[] _recentRows = new GameObject[RecentRowCount];
    [SerializeField] private RawImage[] _recentImages = new RawImage[RecentRowCount];
    [SerializeField] private TMP_Text[] _recentNameTexts = new TMP_Text[RecentRowCount];
    [SerializeField] private TMP_Text[] _recentPlaytimeTexts = new TMP_Text[RecentRowCount];
    [SerializeField] private TMP_Text[] _recentDateTexts = new TMP_Text[RecentRowCount];

    private void Start()
    {
        // 1단계: 연결이 빠졌으면 바로 알린다
        if (SteamManager.Instance == null)
        {
            throw new InvalidOperationException("씬에 SteamManager가 없습니다.");
        }

        if (_recentRows.Length != RecentRowCount || _recentImages.Length != RecentRowCount
            || _recentNameTexts.Length != RecentRowCount || _recentPlaytimeTexts.Length != RecentRowCount
            || _recentDateTexts.Length != RecentRowCount)
        {
            throw new InvalidOperationException($"최근 게임 줄은 {RecentRowCount}개씩 연결해야 합니다.");
        }

        // 2단계: 매니저 알림을 구독하고 처음 상태를 그린다
        SteamManager.Instance.OnTop5Changed += Refresh;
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

    // 매니저 상태로 영역 전체를 다시 그린다
    private void Refresh()
    {
        SteamManager manager = SteamManager.Instance;
        SteamTop5Result result = manager.LastResult;

        // 1단계: 불러오는 중이거나 성공 결과가 없으면 영역을 숨긴다
        bool visible = !manager.IsLoading && result != null && result.IsSuccess;
        _contentRoot.SetActive(visible);
        if (!visible)
        {
            return;
        }

        // 2단계: 요약 카드와 최근 게임을 그린다
        DrawSummary(result.Data.summary);
        DrawRecentGames(manager, result.Data);
    }

    private void DrawSummary(SteamSummaryDTO summary)
    {
        // 예전 서버 응답이면 summary가 0으로 채워져 있다
        SteamSummaryDTO values = summary ?? new SteamSummaryDTO();
        _totalPlaytimeText.text = $"{values.total_playtime_hours.ToString("#,0", CultureInfo.InvariantCulture)}시간";
        _playedGamesText.text = $"{values.played_games}개";
        _unplayedGamesText.text = $"{values.unplayed_games}개";
    }

    private void DrawRecentGames(SteamManager manager, SteamTop5DTO data)
    {
        // 1단계: 최근 게임이 없으면 안내 문구만 보인다
        int count = data.recent_games == null ? 0 : Mathf.Min(data.recent_games.Count, RecentRowCount);
        _recentEmptyText.text = count == 0 ? NoRecentGames : string.Empty;

        // 2단계: 받은 만큼 줄을 켜고 채운다
        for (int i = 0; i < RecentRowCount; i++)
        {
            bool hasGame = i < count;
            _recentRows[i].SetActive(hasGame);
            if (!hasGame)
            {
                continue;
            }

            SteamRecentGameDTO game = data.recent_games[i];
            _recentNameTexts[i].text = game.name;
            _recentPlaytimeTexts[i].text = $"{game.playtime_2weeks_hours:0.0}시간";
            _recentDateTexts[i].text = game.GetLastPlayedLabel(DateTime.Today);

            Texture2D texture = manager.GetRecentGameTexture(i);
            _recentImages[i].texture = texture;
            _recentImages[i].enabled = texture != null;
        }
    }
}
