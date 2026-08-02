namespace Chapter10_Encapsulation;

// 완성된 강의 예제입니다.
public class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string owner, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(owner))
        {
            owner = "이름 없음";
        }

        if (initialBalance < 0)
        {
            initialBalance = 0;
        }

        Owner = owner;
        Balance = initialBalance;
    }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        Balance += amount;
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
}
