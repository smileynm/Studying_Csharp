namespace CSharpSkillAssessment.Assessment;

public static class QuestionBank
{
    public static IReadOnlyList<Question> All { get; } = new List<Question>
    {
        new(1, "기본 문법",
            "다음 코드의 출력은 무엇일까요?\nint x = 7 / 2;\nConsole.WriteLine(x);",
            new[] { "3", "3.5", "4", "컴파일 오류" }, 1, 3,
            "두 피연산자가 int이므로 정수 나눗셈이 수행되어 소수 부분이 버려집니다."),

        new(2, "조건문·반복문",
            "다음 반복문에서 Console.Write가 실행되는 횟수는?\nfor (int i = 0; i < 5; i += 2) Console.Write(i);",
            new[] { "2회", "3회", "4회", "5회" }, 2, 3,
            "i는 0, 2, 4가 되므로 총 3회 실행됩니다."),

        new(3, "참조와 값",
            "다음 코드의 출력은?\nint a = 10;\nint b = a;\nb = 20;\nConsole.WriteLine(a);",
            new[] { "10", "20", "0", "컴파일 오류" }, 1, 3,
            "int는 값 형식이므로 b에는 a의 값이 복사됩니다."),

        new(4, "컬렉션",
            "중복되지 않는 값을 빠르게 포함 여부 검사할 때 가장 알맞은 컬렉션은?",
            new[] { "List<T>", "Queue<T>", "HashSet<T>", "Stack<T>" }, 3, 3,
            "HashSet<T>는 중복을 허용하지 않으며 평균적으로 빠른 포함 여부 검사를 제공합니다."),

        new(5, "메서드",
            "호출한 쪽의 변수를 메서드 내부에서 직접 변경할 수 있게 하는 매개변수 한정자는?",
            new[] { "params", "ref", "async", "virtual" }, 2, 3,
            "ref 매개변수는 호출자의 변수를 참조로 전달합니다."),

        new(6, "객체지향",
            "클래스 내부 데이터를 외부에서 무분별하게 변경하지 못하도록 보호하는 개념은?",
            new[] { "상속", "다형성", "캡슐화", "오버로딩" }, 3, 3,
            "캡슐화는 내부 상태를 감추고 통제된 동작을 통해 접근하게 합니다."),

        new(7, "예외 처리",
            "IDisposable 자원이 예외 발생 여부와 관계없이 해제되도록 하는 가장 적절한 구문은?",
            new[] { "lock", "using", "checked", "yield" }, 2, 3,
            "using 구문 또는 using 선언은 범위를 벗어날 때 Dispose를 호출합니다."),

        new(8, "LINQ",
            "numbers.Where(n => n % 2 == 0)가 반환하는 것은?",
            new[] { "첫 번째 짝수", "짝수의 개수", "짝수로 구성된 시퀀스", "bool 값" }, 3, 3,
            "Where는 조건을 만족하는 요소의 IEnumerable<T> 시퀀스를 반환합니다."),

        new(9, "코드 분석",
            "List<int> values = null; 다음에 values.Add(1)을 실행하면 발생하는 예외는?",
            new[] { "IndexOutOfRangeException", "NullReferenceException", "FormatException", "InvalidOperationException" }, 2, 3,
            "null 참조를 통해 인스턴스 멤버를 호출했으므로 NullReferenceException이 발생합니다."),

        new(10, "비동기 기초",
            "Task를 반환하는 비동기 작업의 완료를 기다리면서 스레드를 막지 않는 키워드는?",
            new[] { "await", "lock", "break", "unsafe" }, 1, 3,
            "await는 비동기 작업이 완료될 때까지 현재 비동기 흐름을 일시 중단합니다.")
    };
}
