namespace Chapter14_Delegates;

public static class DelegateExercises
{
    // 문제 1
    // 전달받은 message를 출력하는 local method 또는 lambda를 Action<string>에 저장해 반환하세요.
    public static Action<string> CreatePrinter()
    {
        Action<string> printer = message => Console.WriteLine(message);
        return printer;
    }

    // 문제 2
    // 두 int를 더해 반환하는 method를 Func<int, int, int>에 저장해 반환하세요.
    public static Func<int, int, int> CreateAdder()
    {
        Func<int, int, int> adder = (a, b) => a + b;
        return adder;
    }

    // 문제 3
    // useAddition이 true이면 Add, false이면 Subtract method를 반환하세요.
    // 두 method를 먼저 선언하고 method group을 선택해 반환합니다.
    public static Func<int, int, int> SelectOperation(bool useAddition)
    {
        int Add(int a, int b)
        {
            return a + b;
        }
        int Sub(int a, int b)
        {
            return a - b;
        }
        Func<int, int, int> oper;
        if (useAddition)
        {
            oper = Add;
            return oper;
        }
        else
        {
            oper = Sub;
            return oper;
        }
    }

    // 문제 4
    // 전달받은 action을 정확히 count번 실행하세요.
    public static void ExecuteRepeatedly(Action action, int count)
    {
        for (int i = 0; i < count; i++)
        {
            action();
        }
    }

    // 문제 5
    // value와 transformer를 이용해 변환 결과를 반환하세요.
    public static int TransformNumber(int value, Func<int, int> transformer)
    {
        return transformer(value);
    }

    // 문제 6
    // work를 먼저 실행하고, 작업이 끝난 다음 onCompleted를 실행하세요.
    public static void RunAndNotify(Action work, Action onCompleted)
    {
        work();
        onCompleted();
    }
}
