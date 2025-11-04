namespace Labwork4._2;

public class OverdraftEventArgs: EventArgs
{
    public double Balance { get; }

    public OverdraftEventArgs(double amount)
    {
        Balance = amount;
    }
}