# Vending Machine — CLAUDE.md

## 데이터
- 소스: `Assets/Resources/Items.json` → `Resources.Load<TextAsset>("Items")`
- 모델: `MachineData { machineid, status, products }` / `ProductData { name, price, quantity }`
- `price`, `quantity` 파싱·재포맷 금지 — 원본 string 그대로 UI 바인딩

## 아키텍처
- 네임스페이스: `VendingMachine`
- `MoneyService`, `PurchaseService` → 순수 C# 클래스 (MonoBehaviour 금지)
- `LogService` → MonoBehaviour (Coroutine 필요)
- 레이어 간 통신: `event Action<T>`
- Inspector 주입 필수 — `FindObjectOfType`, `GameObject.Find` 금지

## UI 경로
- ID Text / Power Light → `Canvas/Vending Machine/Top/Group`
- 상품 목록 → `Canvas/Vending Machine/Body/ScrollView` / 프리팹: `Assets/Prefabs/Vending Machine Item`
- 인벤토리 → `Canvas/Vending Machine/Inventory/ScrollView` / 프리팹: `Assets/Prefabs/Beverage`
- 로그 → `Canvas/Optional/Log/ScrollView` / 프리팹: `Assets/Prefabs/Log`
- 재화 버튼 → `Canvas/Optional/Editor`

## 규칙
- Power Light: Active → `Color(0,1,0,1)` / Inactive → `Color(1,0,0,1)`
- 재화 최대 10,000원 — 초과 시 클램프 후 로그 / 포맷: `₩N,NNN`
- 구매 검증 순서: ① status Active ② 가격 파싱 ③ 수량 > 0 ④ 잔액 차감 — 실패 시 로그 후 중단
- Beverage 소비: `SetActive(false)` — `Destroy` 금지
- 로그 포맷: `[HH:mm:ss] [태그] 메시지` / `SetAsLastSibling()` + 1프레임 후 `verticalNormalizedPosition = 0`
- 로그 Content: `VerticalLayoutGroup` + `ContentSizeFitter(Preferred Size)`

##코드 수정 원칙

- 기존 스크립트의 클래스명, 메서드명, 필드명, Inspector 직렬화 구조 변경 금지
- 기능 추가는 기존 코드 하단에 append — 기존 로직 재작성 금지
- 새 기능이 기존 메서드와 충돌 시 override 또는 partial 활용
- 프리팹 참조 변수명 변경 금지 (Inspector 연결 깨짐 방지)