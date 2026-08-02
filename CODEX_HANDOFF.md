# Codex 학습 인수인계

마지막 갱신: 2026-08-02 (Asia/Seoul)

이 문서는 다른 PC나 새로운 Codex 작업에서 C# 학습을 같은 지점부터 이어가기 위한 기준 문서입니다. 새 작업을 시작하면 먼저 이 파일과 `CURRICULUM.md`, 현재 챕터의 `LESSON.md`를 읽습니다.

## 1. 학습자와 진행 방식

- 학습자 이름: 마른비
- 저장소: `https://github.com/smileynm/Studying_Csharp.git`
- 기본 브랜치: `main`
- 학습 흐름: `강의 → 예제 실행 → 직접 실습 → 테스트 → 코드 검토`
- 코드를 바로 대신 완성하기보다, 학습자가 먼저 구현하고 오류와 개념을 설명받는 방식으로 진행합니다.
- 설명은 한국어로 하고 C# 문법의 입력값, 반환값, 실행 순서를 구체적으로 풀어 설명합니다.
- 테스트 파일은 학습자가 수정하지 않도록 합니다.

## 2. 현재까지 완료한 범위

- 챕터 1: 프로그램 구조, 출력, 주석
- 챕터 2: 변수와 자료형
- 챕터 3: 연산자와 사용자 입력
- 챕터 4: 조건문
- 챕터 5: 반복문
- 챕터 6: 배열과 `List<T>`
- 챕터 7: 메서드
- 챕터 8: 문자열 처리
- 챕터 9: 클래스와 객체
- 복습 1: 챕터 1~9 종합 복습
- 챕터 10: 캡슐화와 유효성 검사
- 챕터 11: 상속, 인터페이스, 다형성
- 챕터 12: 예외 처리

실력 진단 결과는 `CSharpSkillAssessment/Results/final-report.json`을 기준으로 합니다.

- 평가일: 2026-07-28
- 객관식: 21/30
- 구현 과제: 70/70
- 총점: 91/100
- 판정: 중상급 이상
- 보완 권장 영역: 컬렉션, 예외 처리, LINQ
- 강점: 실제 구현 과제 수행 능력

## 3. 현재 학습 위치

현재 진행 중인 단원은 `Chapter13_Linq`의 **LINQ 기초**입니다.

학습한 개념:

- 람다식의 기본 형태
- `Where`를 이용한 필터링
- `Select`를 이용한 변환
- `OrderBy`, `OrderByDescending`을 이용한 정렬
- `ToList()`를 이용한 결과 확정
- `Sum`, `Average`를 이용한 집계
- `FirstOrDefault`와 nullable 참조 형식
- LINQ의 지연 실행 개념

실습 파일은 `Chapter13_Linq/LinqExercises.cs`입니다.

현재 구현 상태:

| 문제 | 내용 | 상태 |
|---|---|---|
| 1 | 짝수 필터링 | 작성 완료 |
| 2 | 기준보다 큰 값 필터링 후 정렬 | 작성 완료 |
| 3 | 문자열 대문자 변환 | 작성 완료 |
| 4 | 상품 가격 내림차순 정렬 | 작성 완료 |
| 5 | 재고가 있는 상품의 전체 가치 계산 | 작성 중, 컴파일 오류 있음 |
| 6 | 이름으로 첫 상품 검색 | 미완성 |

문제 5의 현재 코드는 `Where(...)`의 결과인 시퀀스를 `decimal` 변수에 대입하고 있습니다. 다음 학습에서는 이 오류를 통해 아래 차이를 먼저 확인합니다.

- `Where`: 조건에 맞는 여러 요소를 반환
- `Sum`: 여러 요소에서 숫자 하나를 집계
- 상품 한 개의 재고 가치: `Price * Stock`

학습자가 힌트를 토대로 문제 5를 직접 고친 후 문제 6을 구현하도록 안내합니다. 완성 답안을 먼저 제시하지 않습니다.

마지막 검증 결과(2026-08-02):

- 명령: `dotnet build Chapter13_Linq/Chapter13_Linq.csproj --no-restore`
- 결과: 실패, 경고 0개, 오류 1개
- 오류: `LinqExercises.cs` 53행의 `IEnumerable<Product>` → `decimal` 변환 불가(`CS0029`)

## 4. 바로 다음에 할 일

1. `Chapter13_Linq/LESSON.md`의 `Where`, `Sum`, `FirstOrDefault` 부분을 짧게 복습합니다.
2. `LinqExercises.CalculateInventoryValue`의 컴파일 오류를 학습자가 직접 수정합니다.
3. `LinqExercises.FindProduct`를 `FirstOrDefault`로 구현합니다.
4. 아래 명령으로 챕터를 빌드하고 실행합니다.

```powershell
dotnet build Chapter13_Linq/Chapter13_Linq.csproj
dotnet run --project Chapter13_Linq/Chapter13_Linq.csproj
```

5. 출력에서 다음을 확인합니다.

   - 짝수: `2, 10, 8`
   - 5보다 큰 수의 정렬: `7, 8, 10`
   - 가격 내림차순 정렬
   - 재고가 0인 모니터를 제외한 전체 재고 가치
   - `마우스` 검색 성공
   - `스피커` 검색 결과가 `없음`

6. 완료 후 LINQ 개념을 학습자의 말로 설명하게 하고 `CURRICULUM.md`의 상태를 갱신합니다.
7. 다음 단원에 들어가기 전에 컬렉션·예외 처리·LINQ를 묶은 짧은 복습을 진행합니다.

## 5. 이후 학습 계획

`CURRICULUM.md`에는 과거 계획과 새 계획의 챕터 번호가 일부 중복되어 있습니다. 새 작업에서 번호만 보고 임의로 다음 단원을 선택하지 말고, 학습자와 순서를 확인한 뒤 진행표를 한 번 정리합니다.

중요한 반복 학습 주제:

- 메서드 직접 호출과 메서드 전달의 차이
- 메서드 그룹
- `Action`과 `Func`
- 콜백
- 람다식
- 대리자와 `event`
- 비동기 작업 완료 처리

세부 계획은 `DELEGATE_CALLBACK_ROADMAP.md`에 있습니다.

## 6. 새 PC에서 시작하는 방법

```powershell
git clone https://github.com/smileynm/Studying_Csharp.git
cd Studying_Csharp
dotnet build Chapter13_Linq/Chapter13_Linq.csproj
```

이미 복제한 저장소라면 학습 시작 전에 다음을 실행합니다.

```powershell
git pull
```

학습 종료 후 변경 내용을 검토하고 커밋합니다.

```powershell
git status
git add .
git commit -m "Study: update LINQ progress"
git push
```

## 7. 새 Codex 작업에 전달할 시작 요청

다음 문장을 새 Codex 작업에 그대로 전달할 수 있습니다.

> 저장소의 `CODEX_HANDOFF.md`, `CURRICULUM.md`, `Chapter13_Linq/LESSON.md`를 먼저 읽어줘. 현재 LINQ 실습 5번에서 멈췄어. 정답을 바로 작성하지 말고 현재 컴파일 오류의 원인을 질문과 힌트로 이해시킨 다음, 내가 직접 5번과 6번을 완성하도록 수업을 이어가줘. 구현 후에는 빌드와 실행 결과를 함께 검토해줘.

## 8. 문서 유지 규칙

매 학습 종료 시 이 문서에서 다음 항목을 최신화합니다.

- 마지막 갱신일
- 완료한 챕터
- 현재 파일과 정확한 중단 지점
- 남은 오류 또는 미완성 문제
- 바로 다음에 할 일
- 마지막 빌드 및 테스트 결과

채팅 기록 자체는 기기 간 동기화되지 않을 수 있으므로, 다음 작업에 꼭 필요한 결정과 설명은 이 문서에 남깁니다.
