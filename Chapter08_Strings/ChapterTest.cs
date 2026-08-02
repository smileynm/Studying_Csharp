namespace Chapter08_Strings;

// 챕터 8 테스트입니다.
// 아래 메서드들의 TODO를 구현하세요.
public static class ChapterTest
{
    public static void Run()
    {
        Console.WriteLine(GetLength("CSharp"));
        Console.WriteLine(GetFirstCharacter("Hello"));
        Console.WriteLine(ContainsWord("I like CSharp", "CSharp"));
        Console.WriteLine(NormalizeName("  MaReunBi  "));
        Console.WriteLine(CountWords("C# 공부는 정말 재미있다"));
        Console.WriteLine(CountVowels("Hello CSharp"));
    }

    // 문제 1
    // text의 글자 수를 반환하세요.
    public static int GetLength(string text)
    {
        // TODO
        return text.Length;
    }

    // 문제 2
    // text의 첫 번째 문자를 반환하세요.
    // text에는 한 글자 이상 들어 있다고 가정합니다.
    public static char GetFirstCharacter(string text)
    {
        // TODO
        return text[0];
    }

    // 문제 3
    // text 안에 word가 포함되어 있으면 true를 반환하세요.
    // 대소문자는 구분해도 됩니다.
    public static bool ContainsWord(string text, string word)
    {
        // TODO
        if (text.Contains(word))
        {
            return true;
        }
        return false;
    }

    // 문제 4
    // name 앞뒤의 공백을 제거하고 모든 영문자를 소문자로 바꿔 반환하세요.
    // 힌트: Trim과 ToLower를 차례로 사용할 수 있습니다.
    public static string NormalizeName(string name)
    {
        // TODO
        return name.ToLower().Trim();
    }

    // 문제 5
    // 공백으로 구분된 문장의 단어 개수를 반환하세요.
    // 단어 사이에는 공백이 하나씩만 있다고 가정합니다.
    // text가 ""이면 0을 반환하세요.
    public static int CountWords(string text)
    {
        // TODO
        if (text == "")
            return 0;
        return text.Split(' ').Length;
    }

    // 문제 6
    // 영문 문자열에 들어 있는 모음(a, e, i, o, u)의 개수를 반환하세요.
    // 대문자 모음도 세어야 합니다.
    public static int CountVowels(string text)
    {
        // TODO
        int count = 0;
        string lowerText = text.ToLower();
        foreach (char vowels in lowerText)
        {
            if (vowels == 'a' || vowels == 'e' || vowels == 'i' || vowels == 'o' || vowels == 'u')
                count++;
        }
        return count;
    }
}
