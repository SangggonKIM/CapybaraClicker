using System;
using System.Globalization;
using UnityEngine;

// 이메일별 키로 칸 수와 마지막 날짜를 PlayerPrefs에 저장하고 읽는 저장소. 깨진 값은 0칸으로 읽는다
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string CountKeySuffix = "_Attendance_ClaimedCount";
    private const string DateKeySuffix = "_Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    // 키: {이메일}_Attendance_ClaimedCount, {이메일}_Attendance_LastClaimDate
    // 날짜 형식: "yyyy-MM-dd" + CultureInfo.InvariantCulture
    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 비어 있으면 계정을 구별할 수 없으니 만들 수 없다
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    // 두 키를 읽어 AttendanceRecord를 만든다. 읽을 수 없거나 범위 밖이거나 짝이 맞지 않으면 new AttendanceRecord(0, null)
    public AttendanceRecord Load()
    {
        // 1단계: 두 키의 문자열을 읽는다
        string savedCount = PlayerPrefs.GetString(_email + CountKeySuffix, string.Empty);
        string savedDate = PlayerPrefs.GetString(_email + DateKeySuffix, string.Empty);

        // 2단계: 칸 수를 정수로 읽는다. 읽을 수 없으면 0칸으로 돌린다
        if (!int.TryParse(savedCount, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
        {
            return new AttendanceRecord(0, null);
        }

        // 3단계: 날짜가 있으면 형식대로 읽는다. 읽을 수 없으면 0칸으로 돌린다
        DateTime? date = null;
        if (!string.IsNullOrEmpty(savedDate))
        {
            if (!DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                return new AttendanceRecord(0, null);
            }

            date = parsed;
        }

        // 4단계: 범위와 짝이 맞는지는 AttendanceRecord 생성자에 맡기고, 어긋나면 0칸으로 돌린다
        try
        {
            return new AttendanceRecord(count, date);
        }
        catch (ArgumentException)
        {
            return new AttendanceRecord(0, null);
        }
    }

    // 날짜 → 칸 수 순서로 기록하고 PlayerPrefs.Save()를 마지막에 한 번 부른다
    public void Save(AttendanceRecord record)
    {
        // 1단계: 날짜를 문화권과 상관없는 문자열로 저장한다(없으면 키를 지운다)
        string dateKey = _email + DateKeySuffix;
        if (record.LastClaimDate.HasValue)
        {
            PlayerPrefs.SetString(dateKey, record.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }
        else
        {
            PlayerPrefs.DeleteKey(dateKey);
        }

        // 2단계: 칸 수를 저장한다
        PlayerPrefs.SetString(_email + CountKeySuffix, record.ClaimedCount.ToString(CultureInfo.InvariantCulture));

        // 3단계: 디스크에 기록한다
        PlayerPrefs.Save();
    }
}
