using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 공지 목록을 들고 있고, 시작할 때와 그 뒤 일정 간격(NoticeSettings.RefreshInterval)마다 서버에서 다시 읽어 알리는 매니저.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    private INoticeRepository _repository;

    // 마지막으로 읽어 온 공지 목록(최신순)
    private IReadOnlyList<Notice> _notices = Array.Empty<Notice>();

    public IReadOnlyList<Notice> Notices => _notices;

    // 한 번이라도 공지를 읽어 왔는지
    public bool HasLoaded { get; private set; }

    // 마지막 읽기가 실패했는지. 실패해도 이전 목록은 그대로 둔다
    public bool IsLastLoadFailed { get; private set; }

    // 공지 목록을 새로 읽어 왔을 때 알린다
    public event Action OnNoticesChanged;

    // 공지 목록 읽기에 실패했을 때 알린다
    public event Action OnNoticesLoadFailed;

    protected override void Awake()
    {
        base.Awake();

        // 저장소 구현체를 만든다
        _repository = new SupabaseNoticeRepository();
    }

    private void Start()
    {
        // 오브젝트가 사라지면 멈추는 자동 갱신을 시작한다
        RefreshLoopAsync(this.GetCancellationTokenOnDestroy()).Forget();
    }

    // 지금 바로 읽고, 정해진 간격마다 다시 읽는다. 오브젝트가 사라지면 멈춘다.
    private async UniTaskVoid RefreshLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (true)
            {
                // 1단계: 공지를 읽어 온다
                await RefreshAsync(cancellationToken);

                // 2단계: 다음 갱신까지 기다린다. 게임 속도(timeScale)와 상관없이 실제 시간으로 잰다
                await UniTask.Delay(NoticeSettings.RefreshInterval, ignoreTimeScale: true, cancellationToken: cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // 오브젝트가 사라져 멈춘 것이므로 아무것도 하지 않는다
        }
    }

    // 서버에서 공지를 한 번 읽어 목록을 바꾸고 알린다. 실패하면 이전 목록을 두고 실패를 알린다.
    private async UniTask RefreshAsync(CancellationToken cancellationToken)
    {
        // 1단계: 저장소에서 읽는다. 연결 실패 같은 예외는 실패로 처리한다
        IReadOnlyList<Notice> notices;
        try
        {
            notices = await _repository.LoadAllAsync();
        }
        catch (Exception e) when (!(e is OperationCanceledException))
        {
            // 기다리는 동안 오브젝트가 사라졌으면 알리지 않는다
            cancellationToken.ThrowIfCancellationRequested();

            Debug.LogWarning($"공지를 불러오지 못했습니다. {NoticeSettings.RefreshInterval.TotalMinutes}분 뒤 다시 시도합니다: {e.Message}");
            IsLastLoadFailed = true;
            OnNoticesLoadFailed?.Invoke();
            return;
        }

        // 2단계: 기다리는 동안 오브젝트가 사라졌으면 알리지 않는다
        cancellationToken.ThrowIfCancellationRequested();

        // 3단계: 목록을 바꾸고 알린다
        _notices = notices;
        HasLoaded = true;
        IsLastLoadFailed = false;
        OnNoticesChanged?.Invoke();
    }
}
