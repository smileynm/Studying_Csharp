namespace CSharpSkillAssessment.Exercises;

// 이 파일의 TODO 세 곳을 직접 구현하세요.
// 메서드 이름, 매개변수, 반환 형식은 변경하지 마세요.
public static class UserSolutions
{
    // 과제 1 (15점)
    // 정수 목록에서 짝수만 더해 반환하세요.
    // numbers가 null이면 ArgumentNullException을 발생시켜야 합니다.
    public static int SumEvenNumbers(IEnumerable<int>? numbers)
    {
        // TODO: 여기에 코드를 작성하세요.
        if (numbers is null)
            throw new ArgumentNullException(nameof(numbers));
        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                sum += number;
        }
        return sum;
        throw new NotImplementedException();
    }

    // 과제 2 (20점)
    // 문자열에서 영문 모음(a, e, i, o, u)의 개수를 대소문자 구분 없이 반환하세요.
    // text가 null 또는 빈 문자열이면 0을 반환하세요.
    public static int CountVowels(string? text)
    {
        // TODO: 여기에 코드를 작성하세요.

        int count = 0;
        if (string.IsNullOrEmpty(text))
            return count;
        string lowerText = text.ToLower();
        foreach (var vowel in lowerText)
        {
            if (vowel == 'a' || vowel == 'e' || vowel == 'i' || vowel == 'o' || vowel == 'u')
                count++;
        }
        return count;
        throw new NotImplementedException();
    }
}

// 과제 3 (35점)
// 아래 조건을 만족하는 은행 계좌 클래스를 완성하세요.
// - 생성 시 소유자 이름과 초기 잔액을 받습니다.
// - 소유자 이름이 공백이면 ArgumentException을 발생시킵니다.
// - 초기 잔액이 음수이면 ArgumentOutOfRangeException을 발생시킵니다.
// - Deposit: 0보다 큰 금액만 입금할 수 있습니다.
// - Withdraw: 0보다 크고 현재 잔액 이하인 금액만 출금할 수 있습니다.
// - 잘못된 입출금 요청은 false, 성공하면 true를 반환합니다.
public sealed class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string owner, decimal initialBalance)
    {
        // TODO: 여기에 코드를 작성하세요.
        Owner = owner;
        Balance = initialBalance;
        if (string.IsNullOrWhiteSpace(owner))
            throw new ArgumentException(nameof(owner));
        if (initialBalance < 0)
            throw new ArgumentOutOfRangeException(nameof(initialBalance));
        //throw new NotImplementedException();
    }

    public bool Deposit(decimal amount)
    {
        // TODO: 여기에 코드를 작성하세요.
        if (amount <= 0)
        {
            return false;
        }
        Balance += amount;
        return true;
        //throw new NotImplementedException();
    }

    public bool Withdraw(decimal amount)
    {
        // TODO: 여기에 코드를 작성하세요.
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }
        Balance -= amount;
        return true;
        //throw new NotImplementedException();
    }
}
