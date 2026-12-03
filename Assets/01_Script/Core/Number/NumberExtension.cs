using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 줄여 적는 double 확장 메서드 모음
public static class NumberExtension
{
    private const double Step = 1000d;

    private static readonly string[] Units =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        // 숫자가 아니거나 무한대면 있는 그대로 적는다
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // 음수는 부호를 떼어 두고 양수처럼 줄인 뒤 다시 붙인다
        if (value < 0d)
        {
            return "-" + ToFormattedString(-value);
        }

        // 1,000 미만은 소수 없이 그대로 적는다
        if (value < Step)
        {
            return Math.Floor(value).ToString("0", CultureInfo.InvariantCulture);
        }

        // 1,000 아래가 될 때까지 나누며 단위를 올린다
        int unitIndex = 0;
        double scaled = value;
        while (scaled >= Step && unitIndex < Units.Length - 1)
        {
            scaled /= Step;
            unitIndex++;
        }

        // 보여 줄 자리수로 반올림한다
        double rounded = RoundForDisplay(scaled);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= Step && unitIndex < Units.Length - 1)
        {
            rounded = RoundForDisplay(rounded / Step);
            unitIndex++;
        }

        // 반올림한 값에 맞는 소수 자리수로 글자를 만들고 단위를 붙인다
        string number = rounded.ToString("F" + GetDecimals(rounded), CultureInfo.InvariantCulture);
        return number + Units[unitIndex];
    }

    private static double RoundForDisplay(double scaled)
    {
        // 값의 크기에 맞는 소수 자리수로 반올림한다
        return Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);
    }

    private static int GetDecimals(double scaled)
    {
        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리
        if (scaled >= 100d)
        {
            return 0;
        }

        return scaled >= 10d ? 1 : 2;
    }
}
