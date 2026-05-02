# sanabi-clone 구조 분석 및 C# 설계

## 디렉터리 책임
- `.claude/rules/`: 구현 시 준수할 규칙(물리/아키텍처/FSM/네이밍)
- `.claude/skills/`: 반복 작업 자동화를 위한 스킬 문서
- `Scripts/Core`: 공통 상수, EventBus, 시스템 전반 계약
- `Scripts/Player`: 훅샷 중심 이동 FSM
- `Scripts/Enemy`: Patrol → Chase → Telegraph → Attack FSM
- `Scripts/Audio`, `Scripts/Level`: 오디오/레벨 시스템 확장 포인트

## 구현 원칙 반영
- 직접 노드 참조 최소화: EventBus 신호 기반 통신
- 플레이어 이동은 velocity + move_and_slide() 기반
- 중력 상시 적용
- 훅샷은 Attach/Release 이벤트와 스윙 가속으로 구성

## 필수 물리 상수 고정
- `PLAYER_GRAVITY = 2800`
- `PLAYER_JUMP_FORCE = -900`
