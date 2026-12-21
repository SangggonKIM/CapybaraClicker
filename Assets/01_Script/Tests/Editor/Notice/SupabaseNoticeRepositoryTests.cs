using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// 서버 공지 행을 Notice 목록으로 바꾸는 규칙(최신순 정렬, 종류 변환, 보여 줄 수 없는 행 건너뛰기)을 확인하는 테스트.
public class SupabaseNoticeRepositoryTests
{
    private static NoticeDTO Row(long id, string type, string title, string description = "내용")
    {
        // 테스트용 서버 행을 만든다
        return new NoticeDTO { Id = id, Type = type, Title = title, Description = description };
    }

    [Test]
    public void 행이_없으면_빈_목록이다()
    {
        // 실행·확인: null이나 빈 목록은 빈 공지 목록이어야 한다.
        Assert.That(SupabaseNoticeRepository.ToNotices(null), Is.Empty);
        Assert.That(SupabaseNoticeRepository.ToNotices(new List<NoticeDTO>()), Is.Empty);
    }

    [Test]
    public void 최신순으로_정렬한다()
    {
        // 실행: id가 섞인 행을 바꾼다.
        IReadOnlyList<Notice> notices = SupabaseNoticeRepository.ToNotices(new List<NoticeDTO>
        {
            Row(2, "Notice", "둘"),
            Row(5, "Event", "다섯"),
            Row(1, "Update", "하나"),
        });

        // 확인: id가 큰 공지가 먼저 와야 한다.
        Assert.That(notices.Count, Is.EqualTo(3));
        Assert.That(notices[0].Id, Is.EqualTo(5));
        Assert.That(notices[1].Id, Is.EqualTo(2));
        Assert.That(notices[2].Id, Is.EqualTo(1));
    }

    [Test]
    public void 행의_값을_공지로_옮긴다()
    {
        // 실행: 한 행을 바꾼다.
        Notice notice = SupabaseNoticeRepository.ToNotices(new List<NoticeDTO>
        {
            Row(3, "Event", "주말 이벤트", "골드 2배"),
        })[0];

        // 확인: 종류는 NoticeType으로, 나머지 값은 그대로 옮겨져야 한다.
        Assert.That(notice.Id, Is.EqualTo(3));
        Assert.That(notice.Type, Is.EqualTo(NoticeType.Event));
        Assert.That(notice.Title, Is.EqualTo("주말 이벤트"));
        Assert.That(notice.Description, Is.EqualTo("골드 2배"));
    }

    [Test]
    public void 제목이_빈_행은_경고하고_건너뛴다()
    {
        // 준비: 건너뛸 때 남기는 경고를 예상한다.
        LogAssert.Expect(LogType.Warning, new Regex("공지 2번을 보여 줄 수 없어 건너뜁니다"));

        // 실행: 제목이 빈 행과 null 행이 섞인 목록을 바꾼다.
        IReadOnlyList<Notice> notices = SupabaseNoticeRepository.ToNotices(new List<NoticeDTO>
        {
            Row(1, "Notice", "정상"),
            Row(2, "Notice", ""),
            null,
        });

        // 확인: 정상 행 하나만 남아야 한다.
        Assert.That(notices.Count, Is.EqualTo(1));
        Assert.That(notices[0].Id, Is.EqualTo(1));
    }
}
