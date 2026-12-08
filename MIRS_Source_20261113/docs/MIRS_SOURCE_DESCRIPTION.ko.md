# MIRS 소스 코드 안내

[English](MIRS_SOURCE_DESCRIPTION.md)

MIRS는 .NET 8 WinForms 애플리케이션입니다. 실행 파일은 `MIRS.exe`, 소스 프로젝트는 `VJ_SIPING_INSPECTOR_SYSTEM`이며 현재 프로젝트 버전은 `1.0.6`입니다. 제목 표시줄은 ClickOnce 버전의 세 번째 값이 0이면 생략해 `1.0.0.6`을 `v1.0.6`으로 표시합니다.

## Visual Studio에서 열기

Visual Studio 2022의 .NET 데스크톱 개발 워크로드와 .NET 8 SDK가 필요합니다. 솔루션을 열고 NuGet.org에서 OPC UA 클라이언트 패키지(`OPCFoundation.NetStandard.Opc.Ua.Client`)를 복원합니다.

기존 폼과 메시지 상자 호출은 `Presentation/DevExpressCompatibility.cs`의 WinForms 호환 코드를 사용합니다.

## 소스 구조

아래 경로는 애플리케이션 프로젝트 폴더를 기준으로 합니다.

| 소스 | 역할 |
| --- | --- |
| `Program.cs` | 설정 로드, 서비스 연결과 시작·종료 |
| `Presentation/MainForm*.cs` | WinForms 화면, AUTO·MANUAL 검사, 저장 안내와 현장 조작 |
| `Presentation/SettingsForm.cs`, `Configuration/` | 설정 편집, 검사 선택 항목과 유효성 확인 |
| `Infrastructure/Dti513RestRfidReader.cs`, `Domain/RfidTagData.cs`, `Domain/InspectionProtocol.cs` | RFID 통신, 고정 길이 파싱과 프로토콜 규칙 |
| `Application/InspectionSubmissionService.cs`, `Infrastructure/JsonFileOutbox.cs`, `Application/OpcUaOutboxSender.cs` | 로컬 저장, AUTO 연속 중복 검사와 OPC UA 전송 |
| `Infrastructure/OpcUaParallelInspectionPublisher.cs`, `Infrastructure/OpcUaPublisher*.cs` | Active·Standby 동시 쓰기, 세션 관리와 서버별 결과 처리 |
| `Application/StationStatusReporter.cs` | 장비 STATUS·HEARTBEAT 전송 |
| `Infrastructure/ShiftProductionStore.cs`, `Domain/ProductionDashboard.cs`, `Presentation/ProductionDashboardForm*.cs` | 저장 기록, 교대별 합계와 당일 생산 현황판 |
| `Defaults/`, `Localization/` | 내장 기본값과 EN/VI 번역 연결 |
| `img/` | 빌드에 포함할 불량 PNG. MIRS 시작 시 운영 `img/` 폴더에 없는 파일만 복사합니다. |

폼의 배치는 `.Designer.cs`에 두고, 이벤트와 동작은 일반 폼 소스 및 분할 클래스에서 관리합니다.

## 데이터와 프로토콜

- AUTO는 구분자 없는 RFID 데이터 48바이트를 파싱하고 `inspection-options.json`의 검사 항목과 대조합니다. MANUAL은 설정의 라인·설비와 작업자가 선택한 제품 정보를 사용합니다. AUTO는 라스트 ID·사이즈·좌우가 직전 저장 건과 모두 같으면 저장을 막습니다.
- `OpcUaNodeIdBuilder`와 `OpcUaPayloadBuilder`가 검사 주소와 값을 만듭니다. 예시 주소는 `ns=2;s=RS08.MC01.A`입니다. 값은 제품 필드 12개, Workstation ID, 불량 코드 최대 3개를 담은 문자열 16개 배열입니다. 밑줄 패딩은 제거합니다. PASS는 `00`, 비어 있는 불량 칸은 `NA`이며 MANUAL의 입·출고 시각은 최초 전송 시점에 채웁니다.
- 설정된 두 서버에 검사 결과를 전송하고 한쪽이라도 `Good`이면 완료합니다. `Good` 없이 태그 주소가 거부되면 해당 건을 기록하고 대기열에서 제거하며 확인 팝업을 띄웁니다. 재시도 가능한 건은 Pending에 남습니다.
- Workstation ID가 `01`이면 `ns=2;s=MIRS.W01.STATUS`와 `ns=2;s=MIRS.W01.HEARTBEAT`에 2초마다 UInt16 값을 씁니다. STATUS는 정상 `1`, 이상 `3`이며, HEARTBEAT는 `0`과 `1`을 번갈아 보냅니다.
- **LOADING STOP**을 확인하면 대상 설비의 다음 제품 투입 차단을 요청합니다. 예시 주소 `ns=2;s=RS08.MC01.LOADING_STOP`에 두 자리 Workstation ID를 단일 문자열로 씁니다. 설정된 두 서버에 독립적으로 전송하며, 화면에서 전체 확인·부분 확인·미확인을 구분합니다.
- **CALL TPM**, **CALL MODERN**, **CALL PROD**는 두 자리 Workstation ID 뒤에 호출 코드(`01`, `02`, `03`)를 붙여 두 서버에 보냅니다. 예를 들어 Workstation `01`에서 PROD를 호출하면 `ns=2;s=RS08.MC01.CALL_TEAM`에 `0103`을 씁니다.

## 운영 데이터

기본 데이터 경로는 `C:\VJ_SYSTEMS\MIRS`이며 `Infrastructure/AppPaths.cs`에서 정의합니다.

당일 생산 현황판은 06:00–14:00과 14:00–22:00의 저장 건을 사이즈와 모델로 집계해 전체 수량, 왼쪽·오른쪽 신발 수량, 불량 수량을 표시합니다. 이 시간대는 **TOTAL COUNT**의 초기화 설정과 별개입니다.

| 경로 | 내용 |
| --- | --- |
| `Config/` | 장비 설정, RFID·불량 매핑, EN/VI 문구와 초기화 기본값 |
| `Production/YYYY-MM-DD/` | `saves.csv` 건별 저장 내역, `totals.csv` 교대 합계 |
| `Outbox/`, `Logs/` | 검사 전송 대기열과 운영 로그 |
| `img/` | 모델 프로토콜과 두 자리 불량 코드를 파일명으로 쓰는 불량 이미지. 예시 `FREE30____01.png` |
| `Manuals/` | `docs/`에서 내장한 영문·국문 운영 가이드 |
