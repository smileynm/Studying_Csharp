namespace Chapter14_Delegates;

public static class ChapterTest
{
    // 이 파일은 수정하지 않습니다.
    public static void Run()
    {
        Console.WriteLine("[문제 1: Action<string>]");
        Action<string> printer = DelegateExercises.CreatePrinter();
        printer("안녕하세요");

        Console.WriteLine();
        Console.WriteLine("[문제 2: Func<int, int, int>]");
        Func<int, int, int> adder = DelegateExercises.CreateAdder();
        Console.WriteLine(adder(7, 5));

        Console.WriteLine();
        Console.WriteLine("[문제 3: 실행할 method 선택]");
        Console.WriteLine(DelegateExercises.SelectOperation(true)(10, 3));
        Console.WriteLine(DelegateExercises.SelectOperation(false)(10, 3));

        Console.WriteLine();
        Console.WriteLine("[문제 4: callback 반복 실행]");
        int executionCount = 0;
        DelegateExercises.ExecuteRepeatedly(() => executionCount++, 3);
        Console.WriteLine(executionCount);

        Console.WriteLine();
        Console.WriteLine("[문제 5: Func로 값 변환]");
        int transformed = DelegateExercises.TransformNumber(6, number => number * number);
        Console.WriteLine(transformed);

        Console.WriteLine();
        Console.WriteLine("[문제 6: 완료 callback]");
        List<string> order = new List<string>();
        DelegateExercises.RunAndNotify(
            () => order.Add("작업"),
            () => order.Add("완료"));
        Console.WriteLine(string.Join(" → ", order));
    }
}
