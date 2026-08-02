namespace Chapter12_Exceptions;

public static class ChapterTest
{
    // 이 파일은 수정하지 않습니다.
    public static void Run()
    {
        Console.WriteLine("[정상적인 수강 신청]");
        CourseRegistration registration = new CourseRegistration("마른비", 2);
        registration.AddSeats(1);
        registration.CancelSeats(2);
        Console.WriteLine($"남은 신청 좌석: {registration.Seats}");

        Console.WriteLine();
        Console.WriteLine("[잘못된 객체 생성]");
        try
        {
            _ = new CourseRegistration("   ", 0);
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"예외 처리 성공: {exception.GetType().Name}");
        }

        Console.WriteLine();
        Console.WriteLine("[잘못된 좌석 취소]");
        try
        {
            registration.CancelSeats(100);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("좌석보다 많은 수량은 취소할 수 없습니다.");
        }

        Console.WriteLine();
        Console.WriteLine("[안전한 숫자 변환]");
        Console.WriteLine(SafeNumberParser.ParseOrDefault("123", -1));
        Console.WriteLine(SafeNumberParser.ParseOrDefault("사과", -1));
        Console.WriteLine(SafeNumberParser.ParseOrDefault(null, -1));

        Console.WriteLine();
        Console.WriteLine("[안전한 나눗셈]");
        Console.WriteLine(SafeNumberParser.DivideOrNull("10", "4"));
        Console.WriteLine(SafeNumberParser.DivideOrNull("10", "0") is null);
        Console.WriteLine(SafeNumberParser.DivideOrNull("사과", "2") is null);
    }
}
