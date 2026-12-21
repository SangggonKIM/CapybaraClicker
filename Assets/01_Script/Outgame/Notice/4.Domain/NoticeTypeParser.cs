// 서버가 보낸 공지 종류 문자열을 NoticeType으로 바꾼다.
public static class NoticeTypeParser
{
    // 종류를 알 수 없을 때 쓰는 기본 종류
    public const NoticeType Fallback = NoticeType.Notice;

    // 문자열을 종류로 바꾼다. 비었거나 모르는 값이면 공지를 숨기지 않도록 기본 종류(Notice)를 돌려준다.
    public static NoticeType Parse(string value)
    {
        // 1단계: 앞뒤 공백을 지운다. 비어 있으면 기본 종류다
        string trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return Fallback;
        }

        // 2단계: 서버 값과 정확히 같은 이름만 그 종류로 본다
        switch (trimmed)
        {
            case "Notice":
                return NoticeType.Notice;
            case "Event":
                return NoticeType.Event;
            case "Update":
                return NoticeType.Update;
            default:
                return Fallback;
        }
    }
}
