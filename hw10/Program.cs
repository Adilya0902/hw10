using System;
using System.Collections.Generic;

public class BankAccount
{
    private static int _counter = 1000;
    public int AccountNumber { get; private set; }
    public decimal Balance { get; private set; }
    internal BankAccount(decimal initialBalance = 0)
    {
        AccountNumber = ++_counter;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount) => Balance += amount;
    public void Withdraw(decimal amount) => Balance -= amount;

    public override string ToString() => $"Счет #{AccountNumber}, Баланс: {Balance}";
}
public class BankAccountFactory
{
    private readonly Dictionary<int, BankAccount> _accounts = new Dictionary<int, BankAccount>();

    public int CreateAccount() => CreateAccount(0);
    public int CreateAccount(decimal initialBalance)
    {
        var acc = new BankAccount(initialBalance);
        _accounts[acc.AccountNumber] = acc;
        return acc.AccountNumber;
    }

    public bool CloseAccount(int accountNumber)
    {
        return _accounts.Remove(accountNumber);
    }

    public BankAccount GetAccount(int number)
    {
        _accounts.TryGetValue(number, out var acc);
        return acc;
    }
}

class Program
{
    static void Main()
    {
        var factory = new BankAccountFactory();
        int num1 = factory.CreateAccount(500);
        int num2 = factory.CreateAccount(1000);
        Console.WriteLine($"Созданы счета: {num1}, {num2}");
        Console.WriteLine(factory.GetAccount(num1));
        Console.WriteLine("Закрытие счета 1: " + factory.CloseAccount(num1));
    }
}