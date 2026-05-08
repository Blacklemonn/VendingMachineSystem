# BusinessAgent — 핵심 비즈니스 로직

## 역할
재화 획득, 상품 구매, 음료 소비의 핵심 규칙을 처리한다.  
`status == "Inactive"` 시 모든 동작을 차단하고 로그만 기록한다.

---

## 입력
- 현재 `MachineData.status`
- 사용자 인터랙션 이벤트 (버튼 클릭, 아이템 선택)

## 출력
- 상태 변경 (잔액, 수량)
- 이벤트 발행 (LogAgent 수신용)

---

## 검증 체크리스트

- [ ] `status == "Inactive"` 시 재화 획득 버튼 동작 안 함 + 로그 기록
- [ ] 잔액이 10,000 초과 시 10,000으로 클램프
- [ ] 구매 전 status → 가격 → 수량 → 잔액 순서로 검증
- [ ] 성공 시에만 Beverage 프리팹 생성
- [ ] `TrySpend` 실패 시 잔액 변경 없음

---

## 제약
- `MoneyService`, `PurchaseService`는 순수 C# 클래스 (MonoBehaviour 상속 금지)
- UI 컴포넌트 직접 참조 금지 — 이벤트로 Controller에 위임
- `FindObjectOfType` 금지
