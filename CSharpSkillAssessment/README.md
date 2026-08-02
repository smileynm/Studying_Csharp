# C# 실력 진단 테스트

이 프로젝트는 객관식 30점과 구현 과제 70점으로 현재 C# 실력을 진단합니다.

## 진행 방법

프로젝트 폴더에서 아래 명령을 실행하세요.

```powershell
dotnet run
```

퀴즈가 끝나면 `Exercises/UserSolutions.cs`의 TODO를 직접 구현합니다. 검색이나 AI 도움 없이 작성해야 현재 실력을 정확히 측정할 수 있습니다.

구현을 마친 뒤 전체 채점을 실행합니다.

```powershell
dotnet run -- --grade
```

결과는 콘솔과 다음 파일에 저장됩니다.

- `Results/final-report.txt`: 사람이 읽기 쉬운 상세 보고서
- `Results/final-report.json`: 구조화된 결과 데이터
- `Results/quiz-session.json`: 퀴즈 응답 기록

## 규칙

- `UserSolutions.cs`만 수정하세요.
- 공개된 메서드 및 속성의 이름이나 형식을 바꾸지 마세요.
- 컴파일 오류가 나면 오류 메시지를 읽고 스스로 수정해 보세요.
- 테스트를 마친 뒤 `final-report.txt`와 `UserSolutions.cs`를 강사에게 보여주세요.

도움말은 `dotnet run -- --help`, 프로그램 자체 점검은 `dotnet run -- --self-test`로 실행할 수 있습니다.
