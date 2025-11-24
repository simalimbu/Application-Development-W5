public class BankAccount
{
	private string accountNumber;
	private double balance;

	public string AccountNumber
	{
		get { return accountNumber; }
	}

	public double Balance
	{
		get { return balance; }
		private set
		{
			if (value > 0)
			{
				balance = value;
			}
			else
			{
				Console.WriteLine("Balance cannot be zero or negative.");
			}
		}
	}

	// Constructor to assign account number and initial balance
	public BankAccount(string accNum, double initialBalance)
	{
		accountNumber = accNum;
		Balance = initialBalance;   // uses property validation
	}

	public void Deposit(double amount)
	{
		if (amount > 0)
		{
			balance += amount;
			Console.WriteLine($"Deposited: {amount}");
		}
		else
		{
			Console.WriteLine("Deposit amount should be positive.");
		}
	}

	public void Withdraw(double amount)
	{
		if (amount <= 0)
		{
			Console.WriteLine("Withdraw amount should be positive.");
		}
		else if (amount > balance)
		{
			Console.WriteLine("Insufficient balance.");
		}
		else
		{
			balance -= amount;
			Console.WriteLine($"Withdrawn: {amount}");
		}
	}
}
