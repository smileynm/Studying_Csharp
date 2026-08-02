namespace Chapter03_InputAndOperators;

// 챕터 3 테스트입니다.
// 아래 TODO를 직접 작성한 뒤 강사에게 검토를 요청하세요.
public static class ChapterTest
{
    public static void Run()
    {
        // 문제 1
        // width에 8, height에 5를 저장하세요.
        // 두 변수를 곱해 직사각형의 넓이를 출력하세요.
        int width = 8, height = 5;
        Console.WriteLine(width * height);


        // 문제 2
        // candies에 17, people에 5를 저장하세요.
        // 한 사람당 받는 사탕 개수와 남는 사탕 개수를 각각 출력하세요.
        // 힌트: 나눗셈 연산자 /와 나머지 연산자 %를 사용합니다.
        int candies = 17, people = 5;
        Console.WriteLine(candies / people);
        Console.WriteLine(candies % people);


        // 문제 3
        // Console.ReadLine()으로 사용자의 별명을 입력받고,
        // 문자열 보간을 사용해 "반가워요, (별명)님!" 형식으로 출력하세요.
        string? nickname = Console.ReadLine();
        Console.WriteLine($"반가워요, {nickname}님!");

        // 문제 4
        // 사용자에게 숫자 하나를 입력받으세요.
        // int.TryParse를 사용해 입력값을 int로 변환하세요.
        // 변환된 숫자에 10을 더한 결과를 출력하세요.
        // 이번 문제에서는 사용자가 올바른 정수를 입력한다고 가정해도 됩니다.
        string? value = Console.ReadLine();
        //Console.WriteLine(int.TryParse(value, out int number));
        int.TryParse(value, out int number);
        Console.WriteLine(number+10);

        // 문제 5
        // 아래 결과를 먼저 머릿속으로 예상한 뒤 직접 출력해 확인하세요.
        // 예상 결과를 주석으로 작성하세요.
        Console.WriteLine(7 / 2);
        Console.WriteLine(7.0 / 2);
        // 3
        // 3.5

    }
}
