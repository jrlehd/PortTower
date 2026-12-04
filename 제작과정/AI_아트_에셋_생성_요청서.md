# 🎨 Chess Tower Defense — 다른 AI / 이미지 생성 모델 전달용 아트 에셋 제작 요청서

> **목적:** 다른 AI 모델에게 이 문서와 **기존 참고 이미지(아래 3번 항목)**를 함께 전달하여, 프로젝트 전체 화풍·시점·규격이 100% 통일된 맵, 타일맵, 캐릭터, 타워, 투사체, UI 이미지를 생성하기 위한 마스터 가이드입니다.

---

## 1. 게임 컨셉 & 비주얼 핵심 방향 (필수 학습 내용)
* **장르:** **킹덤러쉬(Kingdom Rush) 스타일의 2D/2.5D 타워 디펜스**
* **핵심 컨셉:** **체스 왕국 디펜스 (Chess Tower Defense)**
  * **아군 진영 (킹 & 타워):** 로얄 블루 + 골드 장식 + 푸른빛 도는 쿨 그레이 석재(중세 왕국 체스 기물)
  * **적군 진영 (타락한 블랙 체스):** 칠흑 같은 다크 블랙/다크 퍼플 + 빛나는 붉은 눈/보라색 마력
* **카메라 시점 & 스케일 (매우 중요 — 킹덤러쉬 스크린샷 기준):**
  * 완전 수직 90도 탑다운(위에서 아래로 납작하게 보는 시점) **금지**
  * **멀리서 약간 사선(약 40~45도 2.5D 쿼터뷰)으로 넓게 내려다보는 타워 디펜스 전장 구도**로 통일
  * 캐릭터와 적은 화면을 꽉 채우는 큰 크기가 아니라, **넓은 전장 위를 아기자기하게 행군하는 작은 2등신 카툰 비율**로 보이도록 설계
  * 맵은 단순한 평지 그림이 아니라 **숲 테두리, 언덕 단차, 구불구불한 길, 통나무/바위/폐허/풍차 같은 배경 디테일**이 풍부하게 들어가서 한눈에 *"타워 디펜스 전장"* 느낌이 나야 함
* **화풍 & 모션:**
  * 굵고 선명한 어두운 외곽선(`Thick crisp dark outlines`), 깔끔한 2D 핸드페인팅 셀 셰이딩
  * **걷기 모션:** 실제 사람처럼 뻣뻣하고 리얼한 걸음이 아니라, **킹덤러쉬처럼 통통 튀고 경쾌하며 과장된 카툰풍 걷기 모션**으로 제작

---

## 2. 모든 이미지 생성 시 절대 규칙
1. **배경 투명화 & 그림자 금지 (매우 중요):**
   * 순수 흰색(`#FFFFFF`) 단색 배경으로 생성한 뒤, 외곽 Flood-Fill로 배경만 투명 PNG(RGBA)로 변환한다.
   * **캐릭터/적/타워/장애물 스프라이트 자체에는 바닥 그림자를 절대 그리지 않는다.** (유니티에서 필요 시 별도 반투명 원형 그림자 오브젝트로 처리)
2. **글자 / 숫자 / 격자선 / 테두리 절대 금지:**
   * 시트 이미지 안에 텍스트, 프레임 번호, 회색 분할선, UI 박스가 들어가면 안 된다.
3. **5×5 균일 시트 규격:**
   * 애니메이션 시트는 원칙적으로 **5열 × 5행(25프레임)** 균일 격자로 배치하며, 인접 칸과 겹치지 않게 여백을 둔다.
4. **동일 유닛/타워 상태별 외형 100% 일치 (최우선 규칙):**
   * 한 캐릭터나 타워의 여러 모션(`Idle`, `Walk`, `Attack`, `Die` 등)을 따로 상상해서 그리지 않는다.
   * **반드시 기준 시트(`Idle` 또는 `Walk`) 1장을 먼저 확정한 뒤, 나머지 시트 생성 시 그 기준 시트 이미지를 직접 참조로 첨부하여 색감·비율·장식·바닥 높이가 100% 동일하게 나오도록 생성한다.**

---

## 3. 다른 AI에게 예시로 함께 전달할 추천 참고 이미지 목록
이미 프로젝트에 생성되어 있는 아래 이미지들을 **화풍·색감·규격 기준(Style Reference)**으로 함께 첨부하세요.

### ① 타워 & 아군 진영 최고 기준 이미지 (가장 추천)
* **`Assets/Art/Towers/RookTower_Idle_5x5_Sheet.png`** & **`RookTower_Attack_5x5_Sheet.png`**
  * *추천 이유:* 45도 2.5D 시점, 쿨 그레이 석재 색감, 로얄 블루/골드 방패·깃발 장식, `Idle`과 `Attack`의 완벽한 일관성, 5×5 균일 배치의 표준 레퍼런스입니다.
* **`Assets/Art/Towers/BishopTower_Idle_5x5_Sheet.png`** & **`BishopTower_Attack_5x5_Sheet.png`**
  * *추천 이유:* 마법 이펙트(하늘색 마력 수정·연쇄 번개)와 타워 본체가 겹치지 않고 깔끔하게 표현된 최신 레퍼런스입니다.
* **`Assets/Art/Towers/KnightTower_Idle_5x5_Sheet.png`**
  * *추천 이유:* 나이트 타워 `Attack` 시트 제작 시 반드시 직접 참조해야 할 기준 이미지입니다. (※ 단, 1행 1열 첫 프레임에 빠진 파란 깃털은 보완 필요)

### ② 주인공(킹) 기준 이미지
* **`Assets/Art/Characters/King_Idle_5x5_Sheet.png`**
  * *추천 이유:* 킹의 얼굴, 왕관, 갑옷, 파란 망토, 검·방패 디자인 기준입니다. (※ 기존 `King_Move`는 다리 움직임이 적어, 걷기 시트 보완 시 이 `King_Idle`을 기준으로 다리가 확실히 교차하도록 재제작 권장)

### ③ 기존 맵/타일 참고 (개선 방향 비교용)
* **`Assets/Art/Maps/Grass_Map_Base.png`**, **`Assets/Art/Maps/Desert_Map_Base.png`**
* **`Assets/Art/Tiles/Grass_Tower_Slots.png`**, **`Assets/Art/Tiles/Desert_Tower_Slots.png`**
  * *전달 시 주의사항:* "이 기존 맵들은 너무 수직/단조로워 타워디펜스 전장 느낌이 약하므로, **더 멀리서 40~45도 사선으로 내려다보는 킹덤러쉬풍 입체 지형**으로 업그레이드해 달라"고 명시하세요.

---

## 4. 제작해야 할 에셋 전체 목록 (체크리스트)

### A. 시작 화면 (Title Screen) — 슬레이 더 스파이어(Slay the Spire) 참고
* **`Assets/Art/UI/Title_Background.png`** (✅ 완료 — 16:9 와이드 배경 일러스트)
* **`Assets/Art/UI/Title_Button_Normal.png` & `Title_Button_Hover.png`** (✅ 완료 — 메뉴 버튼 프레임 기본/호버 투명 PNG)

### B. 맵 배경 & 타일맵 & 장애물 (3레이어 완전 분리 필수)
> [!IMPORTANT]
> 맵 통짜 이미지 1장만 그리지 말고, **① 바닥/길(`Map_Base`) ② 타워 설치 슬롯(`Tower_Slots`) ③ 장애물·장식(`Obstacles`)** 3종으로 반드시 분리해야 유니티에서 타워 배치·가려짐(Y-Sorting)이 가능합니다.

1. **1스테이지: 초원 왕국 (Grassland)**
   * `Grass_Map_Base.png`: 멀리서 45도 사선으로 보는 초원 전장. 언덕 단차, 구불구불한 돌길/흙길, 입구·기지 방면 성문 바닥, 가장자리 숲/절벽 실루엣 포함. (타워 슬롯과 나무 장애물은 빼고 순수 지형+길만)
   * `Grass_Tower_Slots.png` (투명 PNG 시트): 45도 사선 원형/팔각 체스 석판 받침대 (기본, 이끼 낀 석판, 금테 왕실 석판 등 2~4종)
   * `Grass_Obstacles_Sheet.png` (투명 PNG 시트): 45도 사선 나무 무리(숲 경계), 바위, 덤불, **이끼 낀 부서진 체스 석상 잔해**
   * `DefenseFlag_Sheet.png` (선택 / 투명 PNG): 길 끝(기지 입구)에 꽂혀 펄럭이는 파란 왕실 수비 깃발 (또는 길 위 이동 방향 표시 마커)
2. **2스테이지: 사막 유적 (Desert)**
   * `Desert_Map_Base.png`: 멀리서 45도 사선으로 보는 사막 협곡/유적 전장. 모래 언덕 단차, 사암 보도블록/마른 강바닥 길, 무너진 성문 터.
   * `Desert_Tower_Slots.png` (투명 PNG 시트): 45도 사선 사암 체스 석판 받침대
   * `Desert_Obstacles_Sheet.png` (투명 PNG 시트): 45도 사선 **거대 짐승 뼈/해골**, 선인장, 사막 바위, 모래에 파묻힌 체스 말 조각

### C. 주인공: 킹 (Player - King)
* **`King_Idle_5x5_Sheet.png`** (✅ 완료)
* **`King_Attack_5x5_Sheet.png`** (✅ 완료)
* **`King_Move_5x5_Sheet.png` (개선 필요 — 카툰풍 다리 움직임 보완 + 여유 시 3방향 확장):**
  * **1순위 측면 걷기 (`Side`):** 기존 `King_Idle` 외형 그대로 **양다리·양팔·망토가 확실히 교차하며 경쾌하게 걷는 카툰풍 5×5 시트**
  * **2순위 확장 (여유 시):** 정면 걷기(`King_Move_Front_5x5`), 후면 걷기(`King_Move_Back_5x5`)
* **`King_Skill_5x5_Sheet.png`** (✅ 완료 — 왕관·검 황금빛 지휘/스킬 시전 5×5 투명 PNG)
* **킹 스킬 이펙트 (개별 투명 PNG 또는 4×2/5×5 이펙트 시트):**
  * `Skill_Q_Overclock_Aura.png`: 타워 주변에 뜨는 황금색 왕의 칙령 마법진/오라
  * `Skill_Space_Knockback_Wave.png`: 전방으로 퍼지는 푸른/흰색 충격파 바람 파동
  * `Skill_E_Stun_Frost.png`: 지정 위치에 터지는 얼음 결정/서리 폭발 이펙트

### D. 적 몬스터: 블랙 폰 & 블랙 퀸 (Enemies)
> [!NOTE]
> 킹덤러쉬처럼 넓은 맵에서 작고 아기자기하게 행군하는 **2등신 카툰풍 비율 + 경쾌한 카툰 걷기**로 제작합니다. (그림자 없음)
> **우선순위:** 길 방향 전환이 많은 **블랙 폰부터 `Side / Front / Back` 3방향**을 먼저 만들고, **블랙 퀸(보스)**은 `Side` 먼저 완성 후 여유 시 `Front / Back`을 추가합니다.

1. **일반 적: 타락한 블랙 폰 (Corrupted Black Pawn)**
   * **리뉴얼 걷기 3방향 (5×5 투명 PNG, 킹덤러쉬식 작은 카툰풍 병사 체스 폰):**
     * `Pawn_Walk_Side_5x5_Sheet.png` (오른쪽/측면 걷기 — 좌우는 `flipX`로 반전)
     * `Pawn_Walk_Front_5x5_Sheet.png` (아래쪽/정면 걸어오는 모습)
     * `Pawn_Walk_Back_5x5_Sheet.png` (위쪽/후면 멀어지는 모습)
   * **상태/피격 시트 (기준 폰 시트 참조해 외형 100% 일치):**
     * `Pawn_Knockback_Sheet.png` (밀쳐지는 모션)
     * `Pawn_Freeze_Sheet.png` & `Pawn_Unfreeze_Sheet.png` (얼음에 갇힘 / 깨지며 풀림)
     * `Pawn_Die_5x5_Sheet.png` (쓰러지며 소멸하는 사망 모션)
2. **보스 몬스터: 블랙 퀸 (Black Queen Boss)**
   * **컨셉:** 폰보다 1.5~2배 크고 위압적인 다크 블랙/퍼플 갑옷·왕관·망토·보라색 마력 오라를 두른 카툰풍 체스 퀸 보스
   * **필요 시트 (5×5 투명 PNG, 기준 시트 먼저 확정 후 참조 제작):**
     * `Boss_Walk_Side_5x5_Sheet.png` (1순위 기본 걷기 — 여유 시 `Front`/`Back` 확장)
     * `Boss_Attack_5x5_Sheet.png` (어둠/보라 마력 방출 또는 기지 타격 모션)
     * `Boss_Die_5x5_Sheet.png` (왕관이 떨어지며 붕괴하는 보스 사망 모션)

### E. 타워 3종 (+ 시크릿 퀸) & 투사체/무기
1. **룩 타워 (`RookTower`):**
   * `RookTower_Idle_5x5_Sheet.png` (✅ 완료) / `RookTower_Attack_5x5_Sheet.png` (✅ 완료)
   * **투사체 (`Rook_Projectile.png`):** (✅ 완료 — 황금빛 관통 에너지 포탄, 투명 PNG)
2. **비숍 타워 (`BishopTower`):**
   * `BishopTower_Idle_5x5_Sheet.png` (✅ 완료) / `BishopTower_Attack_5x5_Sheet.png` (✅ 완료)
   * **투사체/무기 (`Bishop_Lightning.png`):** (✅ 완료 — 하늘색 연쇄 마법 번개, 투명 PNG)
3. **나이트 타워 (`KnightTower`):**
   * `KnightTower_Idle_5x5_Sheet.png` (✅ 완료 — 단, 1행 1열 깃털 누락 보완 권장)
   * **`KnightTower_Attack_5x5_Sheet.png`** (✅ 완료 — 금빛 눈 발광 + 마력 창 발사 5×5 투명 PNG)
   * **투사체/무기 (`Knight_Projectile.png`):** (✅ 완료 — 황금/파란 마력 창, 투명 PNG)
4. **시크릿 퀸 타워 (`QueenTower`):**
   * `QueenTower_Icon.png`: 타워 설치/해금 현황 UI용 실루엣/아이콘 (투명 PNG)

### F. 스테이지 이동용 포탈
* **`RedPortal_5x5_Sheet.png`** (✅ 완료 — `Assets/Art/Towers/RedPortal_5x5_Sheet.png`, 5×5 투명 PNG)

### G. 인게임 UI 아이콘 · 증강 카드 · 체력/건설 게이지 (`Assets/Art/UI/`)
> [!TIP]
> 글자 위주의 딱딱한 버튼 대신 **직관적인 아이콘 + 마우스 호버/클릭 시 설명 툴팁** 구조로 바꾸기 위한 UI 에셋 목록입니다. (모두 투명 PNG)

1. **타워 설치/관리 원형 링 아이콘 (정사각형 아이콘, 128×128 또는 시트):**
   * `Tower_Icon_Rook.png`, `Tower_Icon_Bishop.png`, `Tower_Icon_Knight.png`, `Tower_Icon_Queen.png` (킹덤러쉬 타워 설치 버튼 안에 들어갈 타워 초상화/심볼 아이콘)
   * *(선택)* 관리 링용 아이콘: `Icon_Upgrade.png`(상승 화살표/모루), `Icon_Relocate.png`(이동 화살표), `Icon_Sell.png`(금화 주머니)
2. **플레이어 스킬 아이콘 (하단 `[Q]`, `[Space]`, `[E]` 버튼용, 마우스 호버 시 설명 툴팁 표시):**
   * `Skill_Icon_Q_Decree.png`: 왕의 칙령 (황금 왕관과 빛나는 버프 검 심볼)
   * `Skill_Icon_Space_Knockback.png`: 진형 압축 넉백 (방패/바람 충격파 심볼)
   * `Skill_Icon_E_Stun.png`: 서리 스턴 (얼음 결정/번개 다트 심볼)
3. **체스 증강 선택 카드 3종 (`Assets/Art/UI/Augment_Cards_Sheet.png` ✅ 완료 — 2×2 투명 PNG 시트):**
   * 카드 프레임 + **캐슬링** + **앙파상** + **퀸스 갬빗** 일러스트 포함.
4. **적 체력바 & 타워 건설 게이지 (월드 공간 UI):**
   * `Enemy_HP_Bar.png` (배경 틀 + 초록/빨강 채움 바 — 몬스터 머리 위 표시용)
   * `Tower_Build_Bar.png` (타워 건설 중 `1초` 동안 타워 발밑에 차오르는 공사 진행 바 + 선택 시 `Tower_Construction_Base.png` 모래/나무 발판)

---

## 5. 다른 AI에게 바로 복붙해서 쓰는 요청 프롬프트 예시
> *"첨부한 `AI_아트_에셋_생성_요청서.md`와 참고 이미지(`RookTower_Idle_5x5_Sheet.png`, `King_Idle_5x5_Sheet.png`)를 먼저 완전히 숙지해줘.  
> 모든 이미지는 `#FFFFFF` 순수 흰색 배경(또는 배경 없음)에 글자/격자선 없이 만들고, 같은 오브젝트의 다른 모션은 반드시 기준 시트 이미지를 참조해 외형과 색감을 100% 통일해줘.  
> 먼저 **[4번 항목의 B-1 `Grass_Map_Base.png`]**부터 45도 사선 킹덤러쉬풍으로 시안을 만들어줘."*
