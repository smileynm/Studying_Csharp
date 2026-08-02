namespace Chapter04_Conditionals;

// 챕터 4 테스트입니다.
// 아래 TODO를 직접 작성한 뒤 강사에게 검토를 요청하세요.
public static class ChapterTest
{
    public static void Run()
    {
        // 문제 1
        // number에 원하는 정수를 저장하세요.
        // number가 0보다 크면 "양수입니다."를 출력하고,
        // 그렇지 않으면 "0 또는 음수입니다."를 출력하세요.
        int number = 25;
        if (number > 0)
        {
            Console.WriteLine("양수입니다.");
        }
        else
        {
            Console.WriteLine("0 또는 음수입니다.");
        }


        // 문제 2
        // score에 0부터 100 사이의 점수를 저장하세요.
        // 90점 이상은 "A", 80점 이상은 "B", 그 외에는 "C"를 출력하세요.
        // 조건 검사 순서를 주의하세요.
        int score = 55;
        if (score >= 90)
        {
            Console.WriteLine("A");
        }
        else if (score >= 80)
        {
            Console.WriteLine("B");
        }
        else
        {
            Console.WriteLine("C");
        }


        // 문제 3
        // age에 나이, hasPermission에 보호자 동의 여부를 저장하세요.
        // 나이가 14세 이상이고 보호자 동의도 있으면 "가입 가능"을 출력하고,
        // 그렇지 않으면 "가입 불가"를 출력하세요.
        // 힌트: && 연산자를 사용합니다.
        int age = 30;
        bool hasPermission = false;

        if (age >= 14 && hasPermission)
        {
            Console.WriteLine("가입 가능");
        }
        else
        {
            Console.WriteLine("가입 불가");
        }
        // 이거 그냥 관념적으로, 14세 이상이면 보호자 동의 없어도 가입 가능한게 맞지만, 지시사항이 이러니까 그냥 이렇게만 구현한다?


        // 문제 4
        // 사용자에게 정수를 입력받으세요.
        // int.TryParse가 성공하면 그 숫자가 짝수인지 홀수인지 출력하세요.
        // 변환에 실패하면 "숫자를 입력하세요."를 출력하세요.
        // 힌트: 짝수는 2로 나눈 나머지가 0입니다.
        string? value = Console.ReadLine();
        if (int.TryParse(value, out int num))
        {
            if (num % 2 == 0)
            {
                Console.WriteLine("짝수");
            }
            else
            {
                Console.WriteLine("홀수");
            }
        }
        else
        {
            Console.WriteLine("숫자를 입력하세요.");
        }


        // 문제 5
        // isWeekend와 isHoliday라는 bool 변수를 만드세요.
        // 둘 중 하나라도 true이면 "쉬는 날"을 출력하고,
        // 둘 다 false이면 "일하는 날"을 출력하세요.
        // 힌트: || 연산자를 사용합니다.
        bool isWeekend = true, isHoliday = false;
        if (isWeekend || isHoliday)
        {
            Console.WriteLine("쉬는 날");
        }
        else
        {
            Console.WriteLine("일하는 날");
        }
    }
}
