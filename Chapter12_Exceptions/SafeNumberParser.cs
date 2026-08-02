namespace Chapter12_Exceptions;

public static class SafeNumberParser
{
    // 문제 4
    // try 안에서 int.Parse(text)를 호출해 정수로 변환한 값을 반환하세요.
    // FormatException 또는 ArgumentNullException이 발생하면 defaultValue를 반환하세요.
    public static int ParseOrDefault(string? text, int defaultValue)
    {
        // TODO
        try
        {
            if (string.IsNullOrEmpty(text))
                throw new ArgumentNullException(nameof(text));
            return int.Parse(text);
        }
        catch (FormatException)
        {
            return defaultValue;
        }
        catch (ArgumentNullException)
        {
            return defaultValue;
        }
    }

    // 문제 5
    // try 안에서 first와 second를 int.Parse로 변환하고 나눗셈 결과를 반환하세요.
    // second가 0이면 DivideByZeroException을 직접 발생시키세요.
    // FormatException 또는 DivideByZeroException이 발생하면 null을 반환하세요.
    public static double? DivideOrNull(string first, string second)
    {
        // TODO
        try
        {
            if (int.Parse(second) == 0)
                throw new DivideByZeroException(second);
            return (double)int.Parse(first) / int.Parse(second);
        }
        catch (FormatException)
        {
            return null;
        }
        catch (DivideByZeroException)
        {
            return null;
        }
    }
}
