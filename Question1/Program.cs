using System;
using System.Collections.Generic;

// MODELS 

public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

// INTERFACES 
public interface ITransactionProcessor
{
    void Process(Transaction transaction);
}

//  PROCESSOR IMPLEMENTATIONS 
public class BankTransferProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Bank Transfer] Processing {transaction.Category} your  payment of {transaction.Amount:C}");
    }
}

public class MobileMoneyProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Mobile Money] Processing {transaction.Category} your payment of {transaction.Amount:C}");
    }
}

public class CryptoWalletProcessor : ITransactionProcessor
{
    public void Process(Transaction transaction)
    {
        Console.WriteLine($"[Crypto Wallet] Processing {transaction.Category} your payment of {transaction.Amount:C}");
    }
}


public class Account
{
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; }

    public Account(string accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        Balance = initialBalance;
    }

    public virtual void ApplyTransaction(Transaction transaction)
    {
        Balance -= transaction.Amount;
    }
}

// Sealed class — no further inheritance allowed
public sealed class SavingsAccount : Account
{
    public SavingsAccount(string accountNumber, decimal initialBalance)
        : base(accountNumber, initialBalance) { }

    public override void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Amount > Balance)
        {
            Console.WriteLine("Insufficient funds");
        }
        else
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"Transaction applied. Updated balance: {Balance:C}");
        }
    }
}

// MAIN APPLICATION 
public class FinanceManagerApp
{
    private List<Transaction> _transactions = new();

    public void Run()
    {
        // 1: Create Savings Account
        var account = new SavingsAccount("ACC1031", 1000m);

        // 2: Create  transactions
        var transaction1 = new Transaction(1, DateTime.Now, 50m, "Groceries");
        var transaction2 = new Transaction(2, DateTime.Now, 20m, "Hair care");
        var transaction3 = new Transaction(3, DateTime.Now, 800m, "Entertainment");

        // 3:Process each transaction with the correct processor
        ITransactionProcessor mobileProcessor = new MobileMoneyProcessor();
        ITransactionProcessor bankProcessor = new BankTransferProcessor();
        ITransactionProcessor cryptoProcessor = new CryptoWalletProcessor();

        mobileProcessor.Process(transaction1);
        account.ApplyTransaction(transaction1);
        _transactions.Add(transaction1);

        bankProcessor.Process(transaction2);
        account.ApplyTransaction(transaction2);
        _transactions.Add(transaction2);

        cryptoProcessor.Process(transaction3);
        account.ApplyTransaction(transaction3);
        _transactions.Add(transaction3);
    }
}

// ENTRY POINT  TO PROGRAM
public class Program
{
    public static void Main()
    {
        var app = new FinanceManagerApp();
        app.Run();
    }
}
