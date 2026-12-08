# MIRS 운영 가이드

[English](MIRS_OPERATING_GUIDE.md)

MIRS에 **UPDATE AVAILABLE**이 표시되면 **UPDATE**로 MIRS를 닫고 새 버전을 설치합니다. **LATER**를 누르면 계속 작업할 수 있고, MIRS를 다음에 열 때 다시 알립니다.

## 장비 설정

- **SETTING → BASIC INFORMATION → EDIT**에서 Workstation ID를 입력합니다. MANUAL에서는 라인·설비 번호도 입력합니다. AUTO는 RFID 태그에서 두 번호를 읽습니다.
- 현장 기준으로 5~7번 라인은 **MANUAL**, 8번 라인은 **AUTO**를 선택합니다.
- **RFID → EDIT**에서 IO Master 주소, 리더 포트와 읽기 방식을 설정합니다. **AUTO**는 자동 읽기, **COMMAND**는 읽기 명령을 사용합니다.
- **OPC UA → EDIT**에서 Active와 Standby 주소 및 인증 방식을 설정합니다. 각 편집창에서 **APPLY**를 누릅니다.
- **WINDOWS STARTUP**에서 Windows 로그인 시 실행 여부를 설정합니다. **MAIN SCREEN BUTTONS**에서 **LOADING STOP**과 메인터넌스 호출 버튼 세 개의 표시 여부를 설정합니다.

## 검사와 저장

1. **AUTO**에서는 태그를 리더에 올립니다. **RFID TAG ERROR**가 뜨면 태그를 제거합니다. 태그를 제거하면 현재 선택이 초기화됩니다.
2. **MANUAL**에서는 **MODEL → ROBOT → SIZE → SIDE** 순서로 선택합니다. 선택한 모델은 다음 검사에도 적용됩니다.
3. 제품 정보가 입력되면 **PASS**가 자동 선택됩니다. 필요한 경우 모델에 맞는 불량을 최대 3개 선택한 뒤 **SAVE**를 누릅니다. AUTO에서 직전 저장 건과 라스트 ID·사이즈·좌우가 모두 같으면 저장을 차단합니다.

**VI** 화면에서는 불량 유형 버튼에 영어 이름과 베트남어 번역을 함께 표시합니다. **PASS**는 **Đạt**로 표시합니다.

**SETTING → SHIFT TIMES**에서 **TOTAL COUNT RESET · ON**(기본값)이면 **TOTAL COUNT**에 현재 교대의 저장 건수를 표시합니다. 기본 시작 시각은 06:00과 14:00입니다. **TOTAL COUNT RESET · OFF**이면 전체 저장 기록의 누적 건수를 표시하며 정해진 시각에 초기화하지 않습니다. MIRS를 재시작하면 건수를 다시 불러옵니다. 일별 CSV는 저장된 교대 시각을 기준으로 계속 기록합니다.

**TOTAL COUNT** 제목이나 숫자를 누르면 오늘 06:00–14:00과 14:00–22:00의 사이즈별 수량과 불량을 볼 수 있습니다. **TOTAL**, **FREE3.0**, **FREE5.0** 탭은 두 교대에 함께 적용됩니다.

## 현장 조작과 OPC UA

- **CALL TPM**, **CALL MODERN**, **CALL PROD** 중 하나를 누르면 선택한 팀을 호출하고 화면 중앙에 팀 이름을 잠깐 표시합니다. AUTO는 정상 RFID 태그를 먼저 읽어야 하며, MANUAL은 설정된 라인과 설비를 사용합니다. 호출이 확인되지 않으면 좌측 하단에 표시됩니다. STATUS와 HEARTBEAT는 2초마다 전송합니다.
- **LOADING STOP**은 대상 라인과 설비의 다음 제품 투입을 차단합니다. 진행 중인 작업은 계속됩니다. 확인창에서 **CONFIRM**을 누르면 OPC UA 서버에 요청을 보내고 버튼에 5초 카운트가 표시됩니다. 두 서버 중 한쪽만 쓰기를 확인하면 부분 확인으로 표시합니다.
- **SAVE**는 검사 결과를 먼저 로컬 대기열에 저장한 뒤 설정된 두 서버에 전송합니다. 한쪽이라도 `Good`이면 전송을 완료합니다. 재시도 가능한 건은 대기열에 남습니다.
- **OPC WRITE ERROR — CHECK LINE / MACHINE**이 뜨면 라인·설비 정보를 확인하고 **Communication** 로그에서 상세 원인을 봅니다. **OK**로 경고 창을 닫습니다.

## 설정과 저장 파일

**SETTING → OPEN SETTING FOLDER**를 누르면 `C:\VJ_SYSTEMS\MIRS\Config`가 열립니다.

| 파일 또는 폴더 | 용도 |
| --- | --- |
| `settings.json` | 장비 식별 정보, 모드, 연결 설정과 교대 시작 시각 |
| `inspection-options.json` | 검사 선택 항목, RFID 매핑과 불량명. **INSPECTION OPTIONS → SAVE FILE**에서 편집을 적용합니다. |
| `ui-texts.json` | 화면 문구. 파일을 수정한 뒤 MIRS를 재시작하고 **EN / VI**로 언어를 선택합니다. |
| `Config\Defaults` | 각 편집창의 **RESET DEFAULTS**에서 불러오는 기본값 |
| `Production\YYYY-MM-DD` | `saves.csv`는 건별 저장 내역, `totals.csv`는 교대별 합계 |
| `Logs` | 검사, 통신과 운영 로그 |
