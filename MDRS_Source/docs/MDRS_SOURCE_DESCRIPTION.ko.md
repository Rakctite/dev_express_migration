# MDRS 소스 및 게시

[English](MDRS_SOURCE_DESCRIPTION.md)

`MDRS.sln`은 .NET 8 Windows Forms 앱을 빌드합니다. 기존 MIRS 솔루션과 독립적입니다. Visual Studio 2022에 .NET 데스크톱 개발 워크로드를 설치하고 솔루션을 엽니다.

## 화면 및 데이터

`Presentation/MainForm.cs`는 불량 선택과 저장 결과를 표시합니다. `Infrastructure`는 MES 연결, SQL 저장, 운영 설정과 생산 집계를 담당합니다. 저장 대상은 `DEFECTDB.dbo.SIPING_DEFECT`입니다. 기본 데이터 경로는 `C:\VJ_SYSTEMS\MDRS`이며 테스트 시 `MDRS_ROOT` 환경 변수로 변경할 수 있습니다.

## ClickOnce 게시

1. Visual Studio에서 **MDRS** 프로젝트의 **게시** 화면을 열고 **MDRS-ClickOnce** 프로필을 선택합니다.
2. 기존 서버 배포보다 높은 게시 버전을 지정하고 게시합니다. 게시 폴더는 `dist\MDRS_ClickOnce`입니다.
3. 웹서버의 `/MDRS/` 경로에 새 버전의 `Application Files`를 먼저 복사하고 `MDRS.application`을 마지막으로 교체합니다.
4. Windows x64 시험 PC에서 [설치 매니페스트](http://192.168.100.5:8003/MDRS/MDRS.application)를 열어 설치와 실행을 확인합니다.

게시 프로필은 .NET 8 런타임을 포함합니다. 매니페스트 서명은 게시 환경의 인증서 설정을 따릅니다.
