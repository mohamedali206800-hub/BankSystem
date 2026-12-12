class SavingsAccount : BankAccount
{
    public SavingsAccount(string iban, decimal balance) :base(iban , balance)
    {
        
    }
    public override void Withdraw(decimal amount)
    {
        if(amount <= 0)
        throw new ArgumentException("Amount must be greater than zero");

        if (amount > Balance)
        throw new InsufficientFundsException("Withdrawal amount exceeds available balance.");
        Balance = Balance - amount;
    }
}