namespace Banking;

public class Account
{
    protected double Balance { get; set; }

    public Account()
    {
        Balance = 0;
    }

    public Account(double balance)
    {
        if (balance < 0)
        {
            Console.WriteLine(" Initial balance cannot be negative. Setting balance to 0");
        }
        Balance = balance;
    }

    public virtual void Credit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Credit amount must be greater than zero.");
            return;
        }

        Balance += amount;
    }

    public virtual void Debit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Debit amount must be greater than zero");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Debit amount exceeded account balance");
        }
        else
        {
            Balance -= amount;
        }
    }

    public virtual double GetBalance()
    {
        return Balance;
    }

    public override string ToString()
    {
        return $"Account Balance: {Balance}";
    }
}