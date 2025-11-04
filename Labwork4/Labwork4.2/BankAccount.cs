namespace Labwork4._2;

public class BankAccount
{
    public string Owner { get;}
    public double Balance { get; private set; }

    public event EventHandler<OverdraftEventArgs> Overdraft;

    public BankAccount(string owner, int balance)
    {
        Owner = owner;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
    }

    public void Withdraw(double amount)
    {
        
        if (Balance - amount < 0)
        {
            Overdraft?.Invoke(this, new OverdraftEventArgs(Balance - amount));
        }
        else
        {
            Balance -= amount;
        }
    }
}