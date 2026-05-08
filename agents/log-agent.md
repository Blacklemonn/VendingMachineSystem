# LogAgent — 로그 시스템

## 역할
모든 주요 사용자 행위 이벤트를 수신하고 Log 프리팹을 `Canvas/Optional/Log/ScrollView`에 생성한다.  
새 로그는 하단에 쌓이고 ScrollView는 자동으로 최하단을 유지한다.

---

## 입력
- 로그 메시지 문자열 (BusinessAgent, UIAgent 등에서 직접 호출)

## 출력
- Log 프리팹 인스턴스 (ScrollView Content에 추가)
- ScrollView 최하단 자동 스크롤

---

## UI 레이아웃 설정

### ScrollView Content 오브젝트 설정 (Inspector)
```
Content
├── Anchor: Top-Stretch
├── Pivot: (0.5, 1)             ← 상단 기준 확장
├── VerticalLayoutGroup
│   ├── Child Alignment: Upper Center
│   ├── Control Child Size: Height ✓
│   └── Spacing: 4
└── ContentSizeFitter
    └── Vertical Fit: Preferred Size
```

> 새 항목을 `AddComponent`할 때 `transform.SetAsLastSibling()`으로 하단에 추가하고,  
> `ScrollRect.verticalNormalizedPosition = 0`으로 스크롤을 최하단으로 이동한다.

## 로그 메시지 포맷

| 이벤트 | 포맷 |
|---|---|
| 재화 획득 | `[HH:mm:ss] [획득] ₩500 추가 / 현재 잔액: ₩1,200` |
| 한도 초과 | `[HH:mm:ss] [경고] 최대 잔액 초과 — ₩10,000으로 제한됨` |
| 구매 성공 | `[HH:mm:ss] [구매] 콜라 ₩1,200 / 잔액: ₩0` |
| 잔액 부족 | `[HH:mm:ss] [실패] 잔액 부족 — 콜라 ₩1,200 필요, 현재 ₩800` |
| 재고 없음 | `[HH:mm:ss] [실패] 재고 없음 — 콜라` |
| 음료 소비 | `[HH:mm:ss] [소비] 음료 소비됨` |
| 기계 비활성 | `[HH:mm:ss] [오류] 기계 비활성 상태 — 동작 불가` |

---

## 검증 체크리스트

- [ ] Log ScrollView Content에 `VerticalLayoutGroup` + `ContentSizeFitter` 설정
- [ ] 새 로그가 `SetAsLastSibling()`으로 하단에 추가됨
- [ ] `ScrollRect.verticalNormalizedPosition = 0` 로 자동 스크롤
- [ ] 타임스탬프 포맷 `[HH:mm:ss]` 정확히 적용
- [ ] 1 프레임 대기 후 스크롤 이동 (레이아웃 업데이트 완료 보장)
- [ ] `logContent`, `logPrefab`, `scrollRect` Inspector 연결 확인

---

## 제약
- LogService는 `MonoBehaviour` 유지 (Coroutine 필요)
- 로그 항목 수 제한이 필요한 경우 최대 100개 유지 (오래된 항목 Destroy)
- 로그에서 비즈니스 로직 실행 금지 — 수신 및 표시만 담당
