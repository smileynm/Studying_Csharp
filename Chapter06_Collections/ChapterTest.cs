namespace Chapter06_Collections;

// 챕터 6 테스트입니다.
// 아래 TODO를 직접 작성한 뒤 강사에게 검토를 요청하세요.
public static class ChapterTest
{
    public static void Run()
    {
        // 문제 1
        // 10, 20, 30, 40을 저장한 int 배열 numbers를 만드세요.
        // 배열의 첫 번째 값과 마지막 값을 각각 출력하세요.
        int[] numbers = { 10, 20, 30, 40 };
        Console.WriteLine(numbers[0]);
        Console.WriteLine(numbers[3]);


        // 문제 2
        // 문제 1의 numbers를 foreach로 순회하며 모든 값을 출력하세요.
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }


        // 문제 3
        // "C#", "Java", "Python"을 저장한 List<string> languages를 만드세요.
        // "JavaScript"를 추가하고 "Java"를 삭제한 뒤 모든 값을 출력하세요.
        List<string> languages = new List<string>() { "C#", "Java", "Python" };
        languages.Add("JavaScript");
        languages.Remove("Java");
        foreach(string language in languages)
        {
            Console.WriteLine(language);
        }


        // 문제 4
        // 75, 90, 60, 85가 들어 있는 int 배열을 만드세요.
        // 반복문을 사용해 합계와 평균을 계산해서 각각 출력하세요.
        // 평균에서 소수 부분이 필요할 수 있으므로 double 변수를 활용하세요.
        int[] values = { 75, 90, 60, 85 };
        int sum = 0;
        double avg = 0;
        foreach (int var in values)
        {
            sum += var;
        }
        avg = (double)sum / values.Length;
        Console.WriteLine(sum);
        Console.WriteLine(avg);

        // 문제 5
        // 문제 4의 배열에서 가장 큰 값을 찾아 출력하세요.
        // 최댓값의 초기값으로 배열의 첫 번째 요소를 사용해 보세요.
        int max = values[0];
        foreach(int var in values)
        {
            if (var >= max)
                max = var;
        }
        Console.WriteLine(max);


        // 문제 6
        // 빈 List<string> shoppingList를 만드세요.
        // 사용자에게 상품 이름을 두 번 입력받아 리스트에 추가하세요.
        // 리스트의 요소 개수와 두 상품을 foreach로 출력하세요.
        List<string> shoppingList = new List<string>();
        for (int i = 0; i <= 1; i++)
        {
            string? product = Console.ReadLine();
            if (product is not null)
            {
                shoppingList.Add(product);
            }
        }
        Console.WriteLine(shoppingList.Count);
        foreach (string shopping in shoppingList)
        {
            // 이거 애매해서 그냥 foreach 안에 넣음.
            // 너의 지시문이 "리스트의 요소 개수와 두 상품을" 이라고 지시해서 그냥 둘 다 foreach에 넣었어.
            //Console.WriteLine(shoppingList.Count);
            Console.WriteLine(shopping);
        }
    }
}
