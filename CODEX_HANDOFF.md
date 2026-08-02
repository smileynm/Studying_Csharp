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
- 챕터 13: LINQ 기초

실력 진단 결과는 `CSharpSkillAssessment/Results/final-report.json`을 기준으로 합니다.

- 평가일: 2026-07-28
- 객관식: 21/30
- 구현 과제: 70/70
- 총점: 91/100
- 판정: 중상급 이상
- 보완 권장 영역: 컬렉션, 예외 처리, LINQ
- 강점: 실제 구현 과제 수행 능력

## 3. 현재 학습 위치

현재 진행 중인 단원은 `Chapter14_Delegates`의 **대리자 기초**입니다.

직전 단원에서 학습한 개념:

- 람다식의 기본 형태
- `Where`를 이용한 필터링
- `Select`를 이용한 변환
- `OrderBy`, `OrderByDescending`을 이용한 정렬
- `ToList()`를 이용한 결과 확정
- `Sum`, `Average`를 이용한 집계
- `FirstOrDefault`와 nullable 참조 형식
- LINQ의 지연 실행 개념

LINQ 문제 1~6은 모두 작성 완료했으며 마지막 검증 결과는 build 성공, 경고 0개, 오류 0개입니다.

현재 실습 파일은 `Chapter14_Delegates/DelegateExercises.cs`입니다.

현재 구현 상태:

| 문제 | 내용 | 상태 |
|---|---|---|
| 1 | `Action<string>` 생성 | 미완성 |
| 2 | `Func<int, int, int>` 생성 | 미완성 |
| 3 | 조건에 따라 실행할 method 선택 | 미완성 |
| 4 | 전달받은 `Action` 반복 실행 | 미완성 |
| 5 | 전달받은 `Func`로 값 변환 | 미완성 |
| 6 | 작업 후 완료 callback 실행 | 미완성 |

새 실습은 의도적으로 `NotImplementedException` 상태이며, `Program.cs`의 `ChapterTest.Run()`도 주석 처리되어 있습니다. 학습자가 문제를 모두 구현한 뒤 주석을 해제합니다.

## 4. 바로 다음에 할 일

1. `Chapter14_Delegates/LESSON.md`에서 method 호출과 method 전달의 차이를 학습합니다.
2. `Action`과 `Func`의 제네릭 자리를 자료형별로 해석합니다.
3. `DelegateExercises.cs`의 문제 1~6을 학습자가 직접 구현합니다.
4. 구현 후 `Program.cs`의 `ChapterTest.Run()` 주석을 해제합니다.
5. 아래 명령으로 챕터를 빌드하고 실행합니다.

```powershell
dotnet build Chapter14_Delegates/Chapter14_Delegates.csproj
dotnet run --project Chapter14_Delegates/Chapter14_Delegates.csproj
```

6. 출력과 callback 실행 순서가 `LESSON.md`의 예상 결과와 일치하는지 확인합니다.
7. LINQ의 lambda를 `Func<T, bool>` 관점에서 다시 설명합니다.

## 5. 이후 학습 계획

`CURRICULUM.md`의 중복된 번호는 정리했습니다. Chapter 14 이후에는 복습 2, 파일 읽기와 쓰기, 제네릭, 비동기 프로그래밍 순서로 진행합니다.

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
dotnet build Chapter14_Delegates/Chapter14_Delegates.csproj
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

> 저장소의 `CODEX_HANDOFF.md`, `CURRICULUM.md`, `Chapter14_Delegates/LESSON.md`를 먼저 읽어줘. 현재 대리자 기초 단원을 시작할 차례야. method 호출과 method 전달의 차이부터 설명하고, 정답을 바로 작성하지 말고 내가 `DelegateExercises.cs`의 문제를 직접 풀도록 수업을 진행해줘.

## 8. 문서 유지 규칙

매 학습 종료 시 이 문서에서 다음 항목을 최신화합니다.

- 마지막 갱신일
- 완료한 챕터
- 현재 파일과 정확한 중단 지점
- 남은 오류 또는 미완성 문제
- 바로 다음에 할 일
- 마지막 빌드 및 테스트 결과

채팅 기록 자체는 기기 간 동기화되지 않을 수 있으므로, 다음 작업에 꼭 필요한 결정과 설명은 이 문서에 남깁니다.
