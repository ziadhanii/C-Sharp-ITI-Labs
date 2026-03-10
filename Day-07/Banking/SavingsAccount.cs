namespace Banking;

public class SavingsAccount : Account
{
    private double _interestRate;

    public SavingsAccount(double interestRate)
    {
        _interestRate = interestRate;
    }

    public double InterestRate
    {
        get { return _interestRate; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Interest rate must be greater than zero. Setting interest rate to 0");
                _interestRate = 0;
            }
            else
            {
                _interestRate = value;
            }
        }
    }

    public SavingsAccount()
    {
    }

    public SavingsAccount(double balance, double interestRate) : base(balance)
    {
        InterestRate = interestRate;
    }

    public double CalculateInterest()
    {
        return Balance * InterestRate;
    }

    public override string ToString()
    {
        return $"Savings Account Balance: {Balance}, Interest Rate: {InterestRate}";
    }
}