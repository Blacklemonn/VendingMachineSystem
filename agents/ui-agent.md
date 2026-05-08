# UIAgent — UI 바인딩 및 프리팹 초기화

## 역할
`MachineData`를 받아 UI 컴포넌트에 바인딩하고, ScrollView에 프리팹을 동적으로 생성한다.  
비즈니스 로직 없이 **표현(View) 전담**.

---

## 입력
- `MachineData` (DataAgent 출력)

## 출력
- 바인딩된 UI 상태
- 생성된 `Vending Machine Item` 게임 오브젝트 목록

---

## 담당 UI 요소

| 요소 | 경로 | 바인딩 |
|---|---|---|
| ID Text | Canvas/Vending Machine/Top/Group/ID Text | `machineid` |
| Power Light | Canvas/Vending Machine/Top/Group/Power Light | `status` → 색상 |
| 상품 ScrollView | Canvas/Vending Machine/Body/ScrollView | `products` → 프리팹 |
| 인벤토리 ScrollView | Canvas/Vending Machine/Inventory/ScrollView | Beverage 프리팹 |


---

## 검증 체크리스트

- [ ] `idText`, `powerLight`, `productContent` Inspector 연결 확인
- [ ] Active: `(0,1,0,1)`, Inactive: `(1,0,0,1)` 색상 정확한지 확인
- [ ] `priceText.text = data.price` — 파싱/변환 없이 원본 문자열 그대로
- [ ] `quantityText.text = data.quantity` — 동일
- [ ] 상품 리스트 초기화 시 기존 자식 `Destroy` 후 재생성
- [ ] Beverage 소비 시 `SetActive(false)` (Destroy 금지)

---

## 제약
- View 클래스에서 금액 계산, 잔액 차감 등 비즈니스 로직 금지
- `FindObjectOfType` 사용 금지 — Inspector로 모든 참조 주입
- `price`, `quantity` 문자열 재포맷 금지
