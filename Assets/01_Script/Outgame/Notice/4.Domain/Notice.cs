using System;

// 공지 하나를 나타내는 값 객체. 번호, 종류, 제목, 내용을 담고 만든 뒤에는 바뀌지 않는다.
public readonly struct Notice
{
    // 서버 notices 테이블의 id
    public long Id { get; }

    // 공지 종류(공지, 이벤트, 업데이트)
    public NoticeType Type { get; }

    // 제목. 비어 있지 않다
    public string Title { get; }

    // 내용. 없으면 빈 문자열이다
    public string Description { get; }

    // 공지를 만든다. 정의되지 않은 종류나 빈 제목이면 예외를 던진다.
    public Notice(long id, NoticeType type, string title, string description)
    {
        // 1단계: 정의된 종류인지 확인한다
        if (!Enum.IsDefined(typeof(NoticeType), type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "정의되지 않은 공지 종류입니다.");
        }

        // 2단계: 제목이 비어 있으면 목록에 보여 줄 수 없으므로 막는다
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("공지 제목이 비어 있습니다.", nameof(title));
        }

        // 3단계: 검증을 통과한 값을 저장한다. 내용이 없으면 빈 문자열로 둔다
        Id = id;
        Type = type;
        Title = title;
        Description = description ?? string.Empty;
    }
}
