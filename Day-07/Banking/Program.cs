using Banking;

Console.WriteLine("Savings Account");

SavingsAccount sa = new SavingsAccount(15000, 0.05);

sa.Credit(500);

Console.WriteLine("Savings Balance: " + sa.GetBalance());
Console.WriteLine("Interest: " + sa.CalculateInterest());
Console.WriteLine(sa);

Console.WriteLine("\nChecking Account");

CheckingAccount ca = new CheckingAccount(2000, 10);

ca.Credit(500);
ca.Debit(200);

Console.WriteLine("Checking Balance: " + ca.GetBalance());
Console.WriteLine(ca);