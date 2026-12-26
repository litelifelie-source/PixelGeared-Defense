# Pixel Random Defense (Unity 6)

Unity Hub에서 이 폴더(`PixelRandomDefense`)를 **Add project from disk** 로 추가해 열면 바로 사용할 수 있는 2D 도트 랜덤 디펜스 프로젝트입니다.

- **대상 Unity 버전**: `6000.3.22f1` (기존 프로젝트와 동일)
- **실행 방법**:
  1. Unity Hub에서 프로젝트 열기
  2. (선택) 상단 메뉴 `Tools → Pixel Random Defense → Create Main Scene` 실행
  3. **Play** 버튼 클릭 (`GameBootstrap`이 자동 초기화되므로 빈 씬에서 Play해도 실행됩니다)

## 스크립트 구조
- `Assets/Scripts/Core/GameData.cs` — 유닛 18종, 등급(일반~신화), 신화 조합식 데이터
- `Assets/Scripts/Core/PixelSpriteGenerator.cs` — 런타임 12×12 도트 스프라이트 생성 (`FilterMode.Point`)
- `Assets/Scripts/Core/BoardManager.cs` — `6×4` 배치 보드, 외곽 몬스터 트랙, 사거리 표시
- `Assets/Scripts/Core/GameManager.cs` — 확률 소환, 젬 도박, 합성/일괄 합성, 신화 조합, 강화, 웨이브(1~20)
- `Assets/Scripts/Core/RetroAudio.cs` — 8비트 프로시저럴 효과음
- `Assets/Scripts/Gameplay/` — `UnitActor`, `EnemyActor`, `ProjectileActor`, `BeamEffect`, `FloatingText`
- `Assets/Scripts/UI/HUDController.cs` — uGUI HUD 자동 생성 (소환/도박/강화/조합/판매/오버레이)
- `Assets/Scripts/Editor/PixelRandomDefenseSetup.cs` — 메인 씬 생성 에디터 메뉴
