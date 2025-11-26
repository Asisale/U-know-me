
namespace Task1
{
    // BankAccount class
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;
            if (initialBalance > 0)
                balance = initialBalance;
            else
                throw new ArgumentException("Initial balance must be greater than zero.");
        }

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
                    balance = value;
                else
                    throw new ArgumentException("Balance cannot be zero or negative.");
            }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount:C}. Remaining balance: {balance:C}");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient balance.");
            }
            else
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Create bank account object
            BankAccount account = new BankAccount("ACC12345", 1000);

            // Display account info
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Initial Balance: {account.Balance:C}");

            // Deposit money
            account.Deposit(500);

            // Withdraw money
            account.Withdraw(300);

            // Display remaining balance
            Console.WriteLine($"Final Balance: {account.Balance:C}");
        }
    }
}
