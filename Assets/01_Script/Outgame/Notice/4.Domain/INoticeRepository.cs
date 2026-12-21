using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 공지 목록을 읽어 오는 저장소의 약속.
public interface INoticeRepository
{
    // 보여 줄 수 있는 공지를 최신순으로 모두 읽어 온다. 읽지 못하면 예외를 던진다.
    UniTask<IReadOnlyList<Notice>> LoadAllAsync();
}
