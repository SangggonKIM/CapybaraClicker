using System;
using System.Globalization;

// 재화 종류와 금액을 하나로 묶은 값 객체. 만든 뒤에는 바뀌지 않고, 종류와 금액이 같으면 같은 값이다.
public readonly struct Currency : IEquatable<Currency>, IComparable<Currency>
{
    // 이 재화의 종류
    public CurrencyType Type { get; }

    // 이 재화의 금액 (0 이상의 유한한 값)
    public double Amount { get; }

    // 금액이 0인지 알려준다.
    public bool IsZero => Amount == 0d;

    // 종류와 금액으로 재화를 만든다. 잘못된 값이면 예외를 던진다.
    public Currency(CurrencyType type, double amount)
    {
        // 1단계: 정의된 종류인지 확인한다. Count는 개수를 뜻하는 값이라 막는다.
        if (!Enum.IsDefined(typeof(CurrencyType), type) || type == CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "사용할 수 없는 재화 종류입니다.");
        }

        // 2단계: NaN과 무한대를 막는다.
        if (double.IsNaN(amount) || double.IsInfinity(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 유한한 숫자여야 합니다.");
        }

        // 3단계: 음수를 막는다.
        if (amount < 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 음수일 수 없습니다.");
        }

        // 4단계: 검증을 통과한 값을 저장한다. -0은 0으로 통일한다.
        Type = type;
        Amount = amount == 0d ? 0d : amount;
    }

    // 같은 종류의 재화끼리 더한다.
    public static Currency operator +(Currency left, Currency right)
    {
        // 1단계: 종류가 같은지 확인한다.
        EnsureSameType(left, right);

        // 2단계: 금액을 더해 새 재화를 만든다.
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    // 같은 종류의 재화끼리 뺀다. 결과가 음수면 0에서 멈춘다.
    public static Currency operator -(Currency left, Currency right)
    {
        // 1단계: 종류가 같은지 확인한다.
        EnsureSameType(left, right);

        // 2단계: 금액을 빼되 0 아래로 내려가지 않게 한다.
        return new Currency(left.Type, Math.Max(0d, left.Amount - right.Amount));
    }

    // 배율을 곱해 새 재화를 만든다. 배율이 음수나 NaN이면 생성자에서 예외가 난다.
    public static Currency operator *(Currency currency, double multiplier)
    {
        return new Currency(currency.Type, currency.Amount * multiplier);
    }

    // 곱셈은 교환법칙이 되도록 숫자가 앞에 와도 허용한다.
    public static Currency operator *(double multiplier, Currency currency)
    {
        return currency * multiplier;
    }

    public static bool operator <(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount < right.Amount;
    }

    public static bool operator >(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount > right.Amount;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount <= right.Amount;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        EnsureSameType(left, right);
        return left.Amount >= right.Amount;
    }

    // 종류와 금액이 모두 같으면 같은 값이다. (다른 종류끼리의 동등 비교는 예외 없이 false)
    public static bool operator ==(Currency left, Currency right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        return !left.Equals(right);
    }

    public bool Equals(Currency other)
    {
        return Type == other.Type && Amount == other.Amount;
    }

    public override bool Equals(object obj)
    {
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Amount);
    }

    // 같은 종류끼리만 크기를 비교한다.
    public int CompareTo(Currency other)
    {
        EnsureSameType(this, other);
        return Amount.CompareTo(other.Amount);
    }

    // 화면에 적는 글자. 소수점 아래는 버리고 천 단위 쉼표를 넣는다. 예: 1,234
    public string ToFormattedString()
    {
        return Math.Floor(Amount).ToString("N0", CultureInfo.InvariantCulture);
    }

    public override string ToString()
    {
        return $"{Type} {ToFormattedString()}";
    }

    // 두 재화의 종류가 다르면 예외를 던진다.
    private static void EnsureSameType(Currency left, Currency right)
    {
        if (left.Type != right.Type)
        {
            throw new InvalidOperationException($"재화 종류가 달라 계산할 수 없습니다: {left.Type}, {right.Type}");
        }
    }
}
