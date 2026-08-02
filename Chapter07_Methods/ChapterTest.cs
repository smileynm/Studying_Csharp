namespace Chapter07_Methods;

// 챕터 7 테스트입니다.
// 아래 메서드들의 TODO를 구현하세요.
// 메서드 이름, 매개변수, 반환 자료형은 변경하지 마세요.
public static class ChapterTest
{
    public static void Run()
    {
        // 문제 1의 메서드 호출
        PrintMessage();

        // 문제 2의 메서드 호출
        PrintName("마른비");

        // 문제 3의 반환값 사용
        int multiplicationResult = Multiply(6, 7);
        Console.WriteLine($"6 x 7 = {multiplicationResult}");

        // 문제 4의 반환값 사용
        int largerNumber = GetLarger(15, 27);
        Console.WriteLine($"더 큰 수: {largerNumber}");

        // 문제 5의 반환값 사용
        int[] scores = { 80, 90, 70, 100 };
        double average = CalculateAverage(scores);
        Console.WriteLine($"평균: {average}");

        // 문제 6의 반환값 사용
        bool contains = ContainsNumber(new[] { 3, 6, 9, 12 }, 9);
        Console.WriteLine($"9가 들어 있나요? {contains}");
    }

    // 문제 1
    // 매개변수와 반환값이 없는 메서드입니다.
    // "메서드 연습 시작!"을 출력하세요.
    public static void PrintMessage()
    {
        // TODO
        Console.WriteLine("메서드 연습 시작!");
    }

    // 문제 2
    // 전달받은 name을 사용해 "안녕하세요, (이름)님!"을 출력하세요.
    public static void PrintName(string name)
    {
        // TODO
        Console.WriteLine($"안녕하세요, {name}님!");
    }

    // 문제 3
    // 두 정수를 곱한 값을 반환하세요.
    public static int Multiply(int first, int second)
    {
        // TODO
        int result = first * second;
        return result;
    }

    // 문제 4
    // 두 정수 중 더 큰 값을 반환하세요.
    // 두 값이 같으면 어느 쪽을 반환해도 됩니다.
    public static int GetLarger(int first, int second)
    {
        // TODO
        int max;
        if (first >= second)
            max = first;
        else
        {
            max = second;
        }
        return max;
    }

    // 문제 5
    // 정수 배열의 평균을 계산해 반환하세요.
    // 배열에는 요소가 한 개 이상 들어 있다고 가정합니다.
    public static double CalculateAverage(int[] numbers)
    {
        // TODO
        int sum = 0;
        double avg;
        foreach (int number in numbers)
        {
            sum += number;
        }
        avg = (double)sum / numbers.Length;
        return avg;
    }

    // 문제 6
    // numbers 안에 target과 같은 값이 하나라도 있으면 true,
    // 끝까지 찾지 못하면 false를 반환하세요.
    public static bool ContainsNumber(int[] numbers, int target)
    {
        // TODO
        foreach (int number in numbers)
        {
            if (number == target)
                return true;
        }
        return false;
    }
}
