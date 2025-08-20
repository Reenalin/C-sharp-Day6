using System;

public class BankAccount
{
    // ---------- Fields (Encapsulation with private modifier) ----------
    private string accountHolder;   // private → hidden data 
    private double balance;         // private → hidden data

    // ---------- Static Member ----------
    public static double InterestRate = 4.5; // shared by all accounts

    // ---------- Constructor ----------
    public BankAccount(string name, double initialDeposit)
    {
        accountHolder = name;
        balance = initialDeposit;
    }

    // ---------- Public Methods (Encapsulation: controlled access) ----------
    public void Deposit(double amount)  
    {
        if (amount > 0)
            balance += amount;
        else
            Console.WriteLine("Invalid deposit amount!");
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
            balance -= amount;
        else
            Console.WriteLine("Insufficient balance!");
    }

    // Getter method → gives controlled access to private balance
    public double GetBalance()
    {
        return balance;
    }

    // Display account details
    public void DisplayAccount()
    {
        Console.WriteLine($"Account Holder: {accountHolder}, Balance: {balance}");
    }
}

// ---------- Program Class ----------
class Program
{
    static void Main()
    {
        // ---------- Objects (instances of class) ----------
        BankAccount acc1 = new BankAccount("Alice", 1000);
        BankAccount acc2 = new BankAccount("Bob", 500);

        // Accessing methods (Encapsulation in action)
        acc1.Deposit(200);
        acc2.Withdraw(100);

        // Display details
        acc1.DisplayAccount(); // Account Holder: Alice, Balance: 1200
        acc2.DisplayAccount(); // Account Holder: Bob, Balance: 400

        // Accessing Static Member (belongs to class, not objects)
        Console.WriteLine($"Current Bank Interest Rate: {BankAccount.InterestRate}%");
    }
}
 