class CurrentAccount : BankAccount
{
    private decimal overdraftLimit = 500;
    public CurrentAccount(string iban , decimal balance):base(iban, balance)
    {
        
    }
    public override void Withdraw(decimal amount)
    {
        if(amount <= 0)
        throw new ArgumentException("Amount must be greater than zero");

        if(Balance - amount < -overdraftLimit)
        throw new InsufficientFundsException("Withdrawal exceeds your overdraft limit.");
        Balance = Balance - amount;
    }
}