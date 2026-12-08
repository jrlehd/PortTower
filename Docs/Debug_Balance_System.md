# 디버그 밸런스 조정 및 XML 저장/불러오기 시스템

## 1. 도입 목적 (포트폴리오 / 팀 협업 문서용)
- **팀원 간 밸런스 협업 창구**: 추후 팀 단위로 일정을 진행할 때, 프로그래머가 아닌 기획/아트 팀원도 코드를 직접 수정하지 않고 인게임 디버그 창(`Debug` 버튼 또는 `F1` 키)을 통해 타워(가격, 공격력, 사거리, 공격속도)와 적(체력, 이동속도, 처치 골드) 수치를 즉각 조절·테스트할 수 있도록 하기 위해 구현했습니다.
- **XML 형식 채택 이유**: 수정된 밸런스 수치를 바이너리나 압축 형태가 아닌 가독성 높은 **XML 파일(`balance_config.xml`)**로 저장함으로써, 다른 팀원도 파일을 열어 현재 밸런스 데이터를 직관적으로 확인하고 공유·검수할 수 있습니다.

## 2. 구현 구성
- [BalanceXmlManager.cs](../Assets/Scripts/Managers/BalanceXmlManager.cs): `XmlSerializer`를 이용해 `Application.persistentDataPath/balance_config.xml`에 타워·적 밸런스 데이터를 저장(`SaveXml`)하고 불러와(`LoadXml`) 씬과 새로 생성되는 유닛에 반영합니다.
- [DebugBalanceUI.cs](../Assets/Scripts/UI/DebugBalanceUI.cs): 인게임 디버그 창에서 수치를 입력해 **즉시 적용**, **XML 저장**, **XML 불러오기**를 수행합니다.
- [GameHUD.uxml](../Assets/UI/Documents/GameHUD.uxml) / [GameHUD.uss](../Assets/UI/Styles/GameHUD.uss): 상단 `Debug` 버튼 및 `DebugBalancePanel` UI를 제공합니다.
