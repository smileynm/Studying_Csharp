namespace Chapter05_Loops;

// 챕터 5 테스트입니다.
// 아래 TODO를 직접 작성한 뒤 강사에게 검토를 요청하세요.
public static class ChapterTest
{
    public static void Run()
    {
        // 문제 1
        // for 반복문으로 1부터 5까지 한 줄에 하나씩 출력하세요.
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(i);
        }


        // 문제 2
        // for 반복문으로 2, 4, 6, 8, 10을 출력하세요.
        // 반복 변수의 증가식을 조절해 보세요.
        for (int i = 2; i <= 10; i += 2)
        {
            Console.WriteLine(i);
        }


        // 문제 3
        // 1부터 10까지의 모든 정수를 더한 결과를 출력하세요.
        // 합계를 저장할 변수를 반복문 바깥에 만들어야 합니다.
        int sum = 0;
        for (int i = 1; i <= 10; i++)
        {
            sum += i;
        }
        Console.WriteLine(sum);


        // 문제 4
        // while 반복문을 사용해 5부터 1까지 역순으로 출력하세요.
        // 반복할 때마다 변수의 값을 1씩 줄이세요.
        int num = 5;
        while (num >= 1)
        {
            Console.WriteLine(num);
            --num;
        }


        // 문제 5
        // for 반복문으로 1부터 10까지 확인하세요.
        // 3의 배수는 continue로 건너뛰고 나머지 숫자만 출력하세요.
        for (int i = 1; i <= 10; i++)
        {
            if (i % 3 == 0)
                continue;
            Console.WriteLine(i);
        }


        // 문제 6
        // 사용자에게 2부터 9 사이의 정수를 입력받으세요.
        // 해당 숫자의 구구단을 1부터 9까지 출력하세요.
        // 예: 2 x 1 = 2
        // 이번에는 올바른 정수가 입력된다고 가정해도 됩니다.
        string? value = Console.ReadLine();
        int.TryParse(value, out int val);
        for (int i = 1; i <= 9; i++)
        {
            Console.WriteLine($"{val} x {i} = {val * i}");
        }
    }
}
