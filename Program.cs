class Program
{
   static void Main(string[] args)
   { 
   List<BankAccount> accounts = new List<BankAccount>();
   while(true)
   { 
    Console.WriteLine("1- Create account:");
    Console.WriteLine("2- Deposit");
    Console.WriteLine("3- withdraw:");
    Console.WriteLine("4- Show balance:");
    Console.WriteLine("5- exit:");
    Console.WriteLine("Choose:");
    
    
    string? choice = Console.ReadLine();
    try   {
    if(choice == "1")
        {
            Console.WriteLine("Enter IBAN:");
            string? iban = Console.ReadLine();
            Console.WriteLine("Enter Balance:");
            decimal balance = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("Account Type: 1-savings 2-current");
            string? type = Console.ReadLine();
            if (type == "1")
                {
                    accounts.Add(new SavingsAccount(iban !, balance));
                    Console.WriteLine($"Account Created. Total Account {accounts.Count} ");
                } 
            else if (type == "2")
                {
                    accounts.Add(new CurrentAccount(iban !, balance));
                    Console.WriteLine($"Account Created. Total Account {accounts.Count} ");
                }
                else
                Console.WriteLine("wrong number:");     
        }
        else if (choice == "2")
        {
            Console.WriteLine("Enter IBAN");
            string? inputiban= Console.ReadLine();
            bool found = false;
            foreach(BankAccount acc in accounts)
                {
                    if(acc.IBAN == inputiban)
                    { 
                    found = true;     
                    Console.WriteLine("Found it:"); 
                    Console.WriteLine("Enter amount");
                    decimal amount = decimal.Parse(Console.ReadLine()!);
                    acc.Deposit(amount);
                    Console.WriteLine($"Deposited. New Balance: {acc.Balance}");
                    }                


                }
                if(! found)
                    {
                        Console.WriteLine("Not Found");
                    }

        }
        else if (choice == "3")
        {
            Console.WriteLine("Enter IBAN");
            string? withdrawiban = Console.ReadLine();
            bool found = false;
            foreach(BankAccount acc1 in accounts)
                {
                    if(acc1.IBAN == withdrawiban)
                    {
                        found = true;
                        Console.WriteLine("Found it:");
                        Console.WriteLine("Enter Withdraw value:");
                        decimal amount1 = decimal.Parse(Console.ReadLine()!);
                        acc1.Withdraw(amount1);
                        Console.WriteLine($"Withdrawed. New Balance: {acc1.Balance}");

                    }
                } 
                if (! found)
                        {
                            Console.WriteLine("Not Found");
                        }
        }
        else if (choice == "4")
        {
            Console.WriteLine("Enter IBAN");
            string? showiban = Console.ReadLine();
            bool found = false;
            foreach(BankAccount acc2 in accounts)
                {
                    if (acc2.IBAN == showiban)
                    {
                        found = true;
                        Console.WriteLine("Found it:");
                        Console.WriteLine($"The Balance: {acc2.Balance}");
                    }
                    
                }
                if (! found)
                        {
                            Console.WriteLine("Not Found");
                        }
        }
        else if (choice == "5")
        {
            Console.WriteLine("Your choose exit");
            break;
        }
        else
        {
            Console.WriteLine("Wrong Number:");
        }
      }
      catch(ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(FormatException)
            {
                Console.WriteLine("Please Enter a Valid Number:");
            }
            catch(InsufficientFundsException ex)
            {
                Console.WriteLine(ex.Message);
            }
    }   
            
        
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    /*List<BankAccount> accounts = new List<BankAccount>();
    accounts.Add(new SavingsAccount("EG123", 1000));
    accounts.Add(new SavingsAccount("EG458", 2000));
    accounts.Add(new CurrentAccount("EG892", 3000));
    accounts.Add(new CurrentAccount("EG531", 4000));
    accounts[0].Withdraw(500);
    Console.WriteLine(accounts[0].Balance);
    accounts[2].Withdraw(3400);
    Console.WriteLine(accounts[2].Balance);
    accounts[1].Deposit(500);
    Console.WriteLine(accounts[1].Balance);
    
    try
    {
    accounts[2].Withdraw(200);
    Console.WriteLine(accounts[2].Balance);
    }
    catch(InsufficientFundsException ex)
        {
            Console.WriteLine(ex.Message);
        }*/

   }
}
