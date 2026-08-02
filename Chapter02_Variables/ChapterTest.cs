namespace Chapter02_Variables;

// 챕터 2 테스트입니다.
// 아래 TODO를 직접 작성한 뒤 강사에게 검토를 요청하세요.
public static class ChapterTest
{
    public static void Run()
    {
        // 문제 1
        // nickname이라는 string 변수를 만들고 자신의 별명을 저장하세요.
        string nickname = "마른비";

        // 문제 2
        // studyHours라는 int 변수를 만들고 오늘 공부한 시간을 정수로 저장하세요.
        int studyHours = 3;

        // 문제 3
        // temperature라는 double 변수를 만들고 23.5를 저장하세요.
        double temperature = 23.5;

        // 문제 4
        // isFun이라는 bool 변수를 만들고 C# 공부가 재미있는지 true 또는 false로 저장하세요.
        bool isFun = true;

        // 문제 5
        // 위에서 만든 네 변수를 문자열 보간($"...")을 사용해 한 문장으로 출력하세요.
        // 문장 형식은 자유입니다.
        Console.WriteLine($"내 이름은 {nickname}이고, 오늘{studyHours}시간 공부했어. 오늘 기온은 {temperature}도이고(사실 아닌데, 너가 하라해서 거짓말 하는중. 30도가 넘어 개더워), C# 공부는 재밌어={isFun}");

        // 문제 6
        // level이라는 int 변수를 만들고 1을 저장하세요.
        // 그다음 level의 값을 2로 변경하고 출력하세요.
        int level = 1;
        level = 2;
        Console.WriteLine(level);
    }
}
