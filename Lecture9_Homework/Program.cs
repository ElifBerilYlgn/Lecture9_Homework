using System;

interface IPayable
{
    decimal Amount { get; }
    void Pay();
}

abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }

    public static decimal TotalPaid = 0m;

    public Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    public int CompareTo(Payment other)
    {
        return Amount.CompareTo(other.Amount);
    }
}

class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Paid {Amount} TL by credit card.");
        TotalPaid += Amount;
    }
}

class Cash : Payment
{
    public Cash(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Paid {Amount} TL in cash.");
        TotalPaid += Amount;
    }
}

class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine($"Paid {Amount} TL using a mobile wallet.");
        TotalPaid += Amount;
    }
}

class Program
{
    static void Main()
    {
        Payment[] payments =
        {
            new CreditCard(1500m),
            new Cash(250m),
            new MobileWallet(750m)
        };

        Array.Sort(payments);

        foreach (Payment payment in payments)
        {
            payment.Pay();
        }

        Console.WriteLine($"Total paid: {Payment.TotalPaid} TL");
    }
}