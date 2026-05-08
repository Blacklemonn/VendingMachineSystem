# DataAgent — 데이터 로드 및 초기화

## 역할
`Assets/Resources/Items.json`을 로드하고 `MachineData` 모델로 파싱한 뒤, 다른 에이전트가 사용할 수 있도록 제공한다.

---

## 입력
- 없음 (Resources 폴더 내 고정 경로)

## 출력
- `MachineData` 인스턴스 (machineid, status, products)

---

## 검증 체크리스트

- [ ] `Resources/Items.json` 경로 정확한지 확인 (확장자 제외)
- [ ] `status` 값이 `"Active"` 또는 `"Inactive"` 중 하나인지 로그 출력
- [ ] `products` 리스트가 null이 아닌지 확인
- [ ] `price`, `quantity`를 파싱하거나 변환하지 않음

---

## 제약
- `JsonUtility` 외 외부 JSON 라이브러리 사용 금지
- `Resources.Load` 외 파일 시스템 접근 금지
- 이 클래스는 데이터 로드만 담당 — UI/로직 코드 포함 금지
