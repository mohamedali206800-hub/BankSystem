using System.Runtime;

abstract class BankAccount
{
    
    public string IBAN {get;}
    public decimal Balance {get; protected set;}
    protected BankAccount(string iban, decimal balance)
    {
        if(string.IsNullOrWhiteSpace(iban))
            throw new ArgumentException("IBAN Cannot be empty ");

        if(balance < 0)
            throw new ArgumentException("balance cannot  be negative");    

        IBAN = iban;
        Balance = balance;
    }
    public void Deposit(decimal amount)
    {
        if(amount <= 0)
        throw new ArgumentException("Amount must be greater than zero");
        Balance += amount;
    }
    public abstract void Withdraw(decimal amount);
}