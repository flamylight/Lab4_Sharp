using Labwork4._2;

class Program
{
    static void AccountOverdraft(object sender, OverdraftEventArgs e)
    {
        BankAccount account = (BankAccount)sender;
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Overdraft alert!");
        Console.WriteLine($"Customer: {account.Owner}");
        Console.WriteLine($"Current balance: {e.Balance}");
        Console.ResetColor();
    }
    
    static void Main()
    {
        BankAccount account = new BankAccount("Yurii", 1200);
        
        account.Overdraft += AccountOverdraft;
        
        account.Deposit(100);
        Console.WriteLine($"Balance: {account.Balance}");
        
        account.Withdraw(1350);
        
    }
}