# MDRS 운영 가이드

[English](MDRS_OPERATING_GUIDE.md)

## 불량 기록

1. **MODEL → SIZE → SIDE** 순으로 선택합니다.
2. 실제 불량을 1~3개 선택하고 **SAVE**를 누릅니다.
3. 저장이 실패하면 화면에 안내가 표시됩니다. 연결을 확인한 뒤 화면에 남아 있는 선택을 확인하고 다시 저장할 수 있습니다.

**DB Server**는 설정된 SQL Server TCP 포트의 접속 가능 여부를 1초마다 표시합니다. **SETTINGS**에서 DB Server 설정을 변경하거나 SQL 연결을 테스트할 수 있습니다.

당일 생산 현황과 교대별 카운터는 저장에 성공한 불량 건을 기준으로 표시합니다. 설정과 로그는 기본적으로 `C:\VJ_SYSTEMS\MDRS` 아래에 있습니다.

## 설치와 업데이트

Windows x64 PC에서 [MDRS 설치 매니페스트](http://192.168.100.5:8003/MDRS/MDRS.application)를 열고 설치한 뒤 **MDRS** 바로가기로 실행합니다. 기존 MIRS는 별도 앱으로 유지됩니다.
