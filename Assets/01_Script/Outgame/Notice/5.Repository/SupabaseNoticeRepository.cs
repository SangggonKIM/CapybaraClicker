using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// Supabase notices 테이블에서 공지를 읽어 Notice 목록으로 바꾸는 저장소.
public class SupabaseNoticeRepository : INoticeRepository
{
    public async UniTask<IReadOnlyList<Notice>> LoadAllAsync()
    {
        // 1단계: notices 테이블의 모든 행을 읽는다. 연결에 실패하면 예외가 그대로 올라간다
        List<NoticeDTO> rows = await SupabaseApi.GetAllAsync<NoticeDTO>();

        // 2단계: 행을 공지로 바꾼다
        return ToNotices(rows);
    }

    // 서버 행을 최신순(id 큰 순) 공지 목록으로 바꾼다. 네트워크 없이 테스트할 수 있도록 따로 뺐다.
    // 제목이 비어 있는 행은 보여 줄 수 없으므로 경고만 남기고 건너뛴다.
    public static IReadOnlyList<Notice> ToNotices(IEnumerable<NoticeDTO> rows)
    {
        List<Notice> notices = new List<Notice>();

        // 1단계: 행이 없으면 빈 목록이다
        if (rows == null)
        {
            return notices;
        }

        // 2단계: 행마다 종류 문자열을 바꿔 공지를 만든다. 만들 수 없는 행은 건너뛴다
        foreach (NoticeDTO row in rows)
        {
            if (row == null)
            {
                continue;
            }

            try
            {
                notices.Add(new Notice(row.Id, NoticeTypeParser.Parse(row.Type), row.Title, row.Description));
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning($"공지 {row.Id}번을 보여 줄 수 없어 건너뜁니다: {e.Message}");
            }
        }

        // 3단계: 새 공지가 위에 오도록 id 큰 순으로 정렬한다
        notices.Sort((a, b) => b.Id.CompareTo(a.Id));
        return notices;
    }
}
