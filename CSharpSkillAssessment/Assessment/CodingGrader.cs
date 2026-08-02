using CSharpSkillAssessment.Exercises;

namespace CSharpSkillAssessment.Assessment;

public sealed record CodingResult(int Score, List<string> Checks);

public static class CodingGrader
{
    public static CodingResult Grade()
    {
        var score = 0;
        var checks = new List<string>();

        Check("과제 1: 일반 입력", 8,
            () => UserSolutions.SumEvenNumbers(new[] { 1, 2, 3, 4, -6 }) == 0);
        Check("과제 1: 빈 입력", 3,
            () => UserSolutions.SumEvenNumbers(Array.Empty<int>()) == 0);
        Check("과제 1: null 예외 처리", 4,
            () => Throws<ArgumentNullException>(() => UserSolutions.SumEvenNumbers(null)));

        Check("과제 2: 대소문자와 문장 처리", 10,
            () => UserSolutions.CountVowels("Hello, CSharp Universe!") == 7);
        Check("과제 2: 모음이 없는 입력", 4,
            () => UserSolutions.CountVowels("rhythm") == 0);
        Check("과제 2: null과 빈 문자열", 6,
            () => UserSolutions.CountVowels(null) == 0 && UserSolutions.CountVowels("") == 0);

        Check("과제 3: 계좌 생성", 7, () =>
        {
            var account = new BankAccount("홍길동", 100m);
            return account.Owner == "홍길동" && account.Balance == 100m;
        });
        Check("과제 3: 생성자 유효성 검사", 7,
            () => Throws<ArgumentException>(() => new BankAccount(" ", 0m))
                  && Throws<ArgumentOutOfRangeException>(() => new BankAccount("홍길동", -1m)));
        Check("과제 3: 정상 입출금", 9, () =>
        {
            var account = new BankAccount("홍길동", 100m);
            return account.Deposit(50m) && account.Withdraw(30m) && account.Balance == 120m;
        });
        Check("과제 3: 잘못된 금액 거부", 6, () =>
        {
            var account = new BankAccount("홍길동", 100m);
            return !account.Deposit(0m) && !account.Deposit(-1m)
                   && !account.Withdraw(0m) && !account.Withdraw(101m)
                   && account.Balance == 100m;
        });
        Check("과제 3: 잔액 전액 출금", 6, () =>
        {
            var account = new BankAccount("홍길동", 100m);
            return account.Withdraw(100m) && account.Balance == 0m;
        });

        return new CodingResult(score, checks);

        void Check(string name, int points, Func<bool> test)
        {
            try
            {
                if (test())
                {
                    score += points;
                    checks.Add($"[통과] {name} (+{points}점)");
                }
                else
                {
                    checks.Add($"[미통과] {name} (0/{points}점)");
                }
            }
            catch (Exception exception)
            {
                checks.Add($"[미통과] {name} - {exception.GetType().Name} (0/{points}점)");
            }
        }
    }

    private static bool Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
        catch
        {
            return false;
        }
    }
}
