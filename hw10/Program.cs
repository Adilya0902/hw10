using System;

public class BankAccount : IEquatable<BankAccount>
{
    public int Number { get; }
    public decimal Balance { get; set; }

    public BankAccount(int number, decimal balance = 0)
    {
        Number = number;
        Balance = balance;
    }

    public static bool operator ==(BankAccount a, BankAccount b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Number == b.Number && a.Balance == b.Balance;
    }

    public static bool operator !=(BankAccount a, BankAccount b) => !(a == b);

    public bool Equals(BankAccount other) => other != null && this == other;
    public override bool Equals(object obj) => Equals(obj as BankAccount);
    public override int GetHashCode() => HashCode.Combine(Number, Balance);

    public override string ToString() => $"Счет #{Number}, Баланс: {Balance}";
}