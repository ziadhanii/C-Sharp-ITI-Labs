namespace Banking;

public class CheckingAccount : Account
{
    private double _transactionFee;

    public double TransactionFee
    {
        get { return _transactionFee; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Transaction fee must be greater than zero");
                _transactionFee = 0;
            }
            else
            {
                _transactionFee = value;
            }
        }
    }

    public CheckingAccount()
    {
    }

    public CheckingAccount(double balance, double transactionFee) : base(balance)
    {
        TransactionFee = transactionFee;
    }

    public CheckingAccount(double transactionFee)
    {
        _transactionFee = transactionFee;
    }

    public override void Credit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Credit amount must be greater than zero");
            return;
        }

        if (amount <= TransactionFee)
        {
            Console.WriteLine("Amount must be greater than transaction fee");
            return;
        }

        base.Credit(amount);

        Balance -= TransactionFee;
    }

    public override void Debit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Debit amount must be greater than zero");
            return;
        }

        double total = amount + TransactionFee;

        if (total > Balance)
        {
            Console.WriteLine("Debit amount exceeded account balance");
        }
        else
        {
            Balance -= total;
        }
    }

    public override string ToString()
    {
        return $"Checking Account Balance: {Balance}, Transaction Fee: {TransactionFee}";
    }
}