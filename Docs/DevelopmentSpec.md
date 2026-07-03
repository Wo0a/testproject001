# 3인칭 캡슐 이동 게임 개발 사양서

## 1. 개발 환경

| 항목 | 내용 |
| --- | --- |
| 엔진 | Unity |
| Unity 버전 | 6000.4.3f1 |
| 렌더 파이프라인 | Universal Render Pipeline |
| 입력 시스템 | Unity Input System |
| 메인 씬 | `Assets/Scenes/SampleScene.unity` |

## 2. 폴더 구조

```text
Assets/
  Materials/
    CapsuleMetal.mat
    MonsterRed.mat
  Scenes/
    SampleScene.unity
  Scripts/
    CapsuleKeyboardMover.cs
    GameManager.cs
    Monster.cs
    PlayerCombat.cs
    SimpleMonsterAI.cs
    ThirdPersonCameraFollow.cs
    ZoneAccessController.cs
```

## 3. 씬 오브젝트 구성

### 3.1 Capsule

역할: 플레이어 캐릭터

주요 컴포넌트:

- `Transform`
- `MeshFilter`
- `CapsuleCollider`
- `MeshRenderer`
- `CapsuleKeyboardMover`

적용 머티리얼:

- `Assets/Materials/CapsuleMetal.mat`

### 3.2 Main Camera

역할: 3인칭 추적 카메라

주요 컴포넌트:

- `Camera`
- `AudioListener`
- `UniversalAdditionalCameraData`
- `ThirdPersonCameraFollow`

### 3.3 Plane Grid

역할: 플레이어 이동 공간

구성:

- 기본 Plane 9개
- 3x3 격자 배치
- 위치 기준: `x/z = -10, 0, 10`

### 3.4 Monster_*

역할: 플레이어가 사냥하는 대상

주요 컴포넌트:

- `Transform`
- `MeshFilter`
- `CapsuleCollider`
- `MeshRenderer`
- `Monster`
- `SimpleMonsterAI`

적용 머티리얼:

- `Assets/Materials/MonsterZone1.mat`
- `Assets/Materials/MonsterZone2.mat`
- `Assets/Materials/MonsterZone3.mat`
- `Assets/Materials/MonsterZone4.mat`

### 3.5 GameManager

역할: MVP 게임 진행 관리

주요 컴포넌트:

- `Transform`
- `GameManager`

기능:

- 몬스터 처치 수 저장
- 경험치 저장
- 골드 저장
- 레벨 계산
- 구역 해금 여부 계산
- 목표 처치 수 관리
- 간단한 HUD 출력

### 3.6 ZoneFloor_*

역할: 4개 사냥 구역 시각화

구성:

- `ZoneFloor_1`: 1구역, 좌측 아래
- `ZoneFloor_2`: 2구역, 우측 아래
- `ZoneFloor_3`: 3구역, 좌측 위
- `ZoneFloor_4`: 4구역, 우측 위

## 4. 스크립트 사양

### 4.1 CapsuleKeyboardMover

파일 위치: `Assets/Scripts/CapsuleKeyboardMover.cs`

역할:

- 키보드 입력 처리
- 카메라 기준 이동 방향 계산
- 이동 방향에 맞춘 캐릭터 회전

주요 필드:

| 필드 | 타입 | 기본값 | 설명 |
| --- | --- | --- | --- |
| `moveSpeed` | `float` | `5` | 이동 속도 |
| `turnSpeed` | `float` | `12` | 회전 보간 속도 |
| `cameraTransform` | `Transform` | Main Camera | 이동 기준 카메라 |

입력:

- `W`, `A`, `S`, `D`
- 방향키

동작 순서:

1. 키보드 입력을 읽는다.
2. 입력 벡터를 생성한다.
3. 카메라의 전방과 오른쪽 방향을 기준으로 월드 이동 방향을 계산한다.
4. 캐릭터 위치를 이동시킨다.
5. 캐릭터가 이동 방향을 바라보도록 회전시킨다.

### 4.2 ThirdPersonCameraFollow

파일 위치: `Assets/Scripts/ThirdPersonCameraFollow.cs`

역할:

- 플레이어 캐릭터 추적
- 우클릭 드래그 기반 카메라 회전
- 부드러운 카메라 이동

주요 필드:

| 필드 | 타입 | 기본값 | 설명 |
| --- | --- | --- | --- |
| `target` | `Transform` | Capsule | 추적 대상 |
| `targetOffset` | `Vector3` | `(0, 1.2, 0)` | 카메라가 바라볼 기준점 |
| `distance` | `float` | `7` | 카메라 거리 |
| `height` | `float` | `2.5` | 카메라 높이 보정 |
| `mouseSensitivity` | `float` | `120` | 마우스 회전 감도 |
| `followSmoothTime` | `float` | `0.08` | 추적 부드러움 |
| `minPitch` | `float` | `10` | 최소 상하 각도 |
| `maxPitch` | `float` | `60` | 최대 상하 각도 |

동작 순서:

1. 추적 대상 기준 위치를 계산한다.
2. 우클릭 드래그 입력이 있으면 카메라 회전 값을 갱신한다.
3. 상하 회전 각도를 제한한다.
4. 목표 카메라 위치를 계산한다.
5. `SmoothDamp`로 카메라 위치를 부드럽게 보간한다.
6. 카메라가 캐릭터를 바라보도록 회전한다.

### 4.3 PlayerCombat

파일 위치: `Assets/Scripts/PlayerCombat.cs`

역할:

- 플레이어 공격 입력 처리
- 공격 범위 안의 몬스터 탐색
- 몬스터에게 피해 적용

주요 필드:

| 필드 | 타입 | 기본값 | 설명 |
| --- | --- | --- | --- |
| `attackRadius` | `float` | `2.2` | 공격 범위 |
| `attackDamage` | `int` | `1` | 공격 피해량 |
| `attackCooldown` | `float` | `0.35` | 공격 재사용 대기시간 |

입력:

- `Space`

### 4.4 Monster

파일 위치: `Assets/Scripts/Monster.cs`

역할:

- 몬스터 체력 관리
- 피해 처리
- 사망 시 오브젝트 제거
- 처치 수 증가

주요 필드:

| 필드 | 타입 | 기본값 | 설명 |
| --- | --- | --- | --- |
| `maxHealth` | `int` | `3` | 몬스터 최대 체력 |

### 4.5 SimpleMonsterAI

파일 위치: `Assets/Scripts/SimpleMonsterAI.cs`

역할:

- 플레이어 감지
- 일정 거리 안에서 플레이어 추적
- 가까워지면 정지

주요 필드:

| 필드 | 타입 | 기본값 | 설명 |
| --- | --- | --- | --- |
| `moveSpeed` | `float` | `2` | 몬스터 이동 속도 |
| `aggroRange` | `float` | `8` | 플레이어 감지 거리 |
| `stopDistance` | `float` | `1.6` | 플레이어 앞 정지 거리 |

### 4.6 GameManager

파일 위치: `Assets/Scripts/GameManager.cs`

역할:

- 처치 수 관리
- 경험치 및 골드 관리
- 레벨 성장 처리
- 구역별 필요 레벨 판정
- 목표 처치 수 관리
- `OnGUI` 기반 간단한 HUD 출력

주요 필드:

| 필드 | 타입 | 기본값 | 설명 |
| --- | --- | --- | --- |
| `targetKills` | `int` | `12` | MVP 목표 처치 수 |
| `levelRequiredExperience` | `int[]` | `0, 30, 75, 140, 230, 350` | 레벨별 필요 누적 경험치 |
| `zoneRequiredLevels` | `int[]` | `1, 2, 4, 6` | 구역별 필요 레벨 |

### 4.7 ZoneAccessController

파일 위치: `Assets/Scripts/ZoneAccessController.cs`

역할:

- 플레이어 위치 기준 현재 구역 판정
- 레벨이 부족한 구역 진입 차단
- 잠긴 구역 진입 시 안내 메시지 출력

구역 판정:

| 구역 | 좌표 조건 |
| --- | --- |
| 1구역 | 기본 시작 구역 |
| 2구역 | `x > 1`, `z < -1` |
| 3구역 | `x < -1`, `z > 1` |
| 4구역 | `x > 1`, `z > 1` |

## 5. 머티리얼 사양

### CapsuleMetal

파일 위치: `Assets/Materials/CapsuleMetal.mat`

| 속성 | 값 |
| --- | --- |
| 셰이더 | `Universal Render Pipeline/Lit` |
| 기본 색상 | 은색 계열 |
| 금속성 | `1.0` |
| 매끄러움 | `0.88` |

### MonsterZone Materials

파일 위치:

- `Assets/Materials/MonsterZone1.mat`
- `Assets/Materials/MonsterZone2.mat`
- `Assets/Materials/MonsterZone3.mat`
- `Assets/Materials/MonsterZone4.mat`

| 속성 | 값 |
| --- | --- |
| 셰이더 | `Universal Render Pipeline/Lit` |
| 기본 색상 | 구역별 붉은색/보라색 계열 |
| 금속성 | `0.0` |
| 매끄러움 | `0.35` |

## 6. 구역 및 난이도 사양

| 구역 | 위치 | 필요 레벨 | 몬스터 수 | 체력 | 경험치 | 골드 | 이동 속도 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1구역 | 좌측 아래 | 1 | 3 | 3 | 15 | 5 | 1.6 |
| 2구역 | 우측 아래 | 2 | 3 | 5 | 25 | 9 | 2.0 |
| 3구역 | 좌측 위 | 4 | 3 | 7 | 40 | 15 | 2.4 |
| 4구역 | 우측 위 | 6 | 3 | 10 | 65 | 25 | 2.9 |

## 7. 테스트 방법

1. Unity에서 `SampleScene`을 연다.
2. Play 버튼을 누른다.
3. Game 뷰에 포커스를 둔다.
4. `WASD` 또는 방향키로 캡슐을 이동한다.
5. 마우스 우클릭 드래그로 카메라를 회전한다.
6. 이동 방향이 카메라 기준으로 바뀌는지 확인한다.
7. 캡슐에 금속 재질이 적용되어 있는지 확인한다.
8. 필드의 붉은 몬스터 근처로 이동한다.
9. `Space` 키로 몬스터를 공격한다.
10. 몬스터가 3회 공격 후 사라지고 HUD 처치 수가 증가하는지 확인한다.
11. 1구역 몬스터를 처치해 레벨 2를 달성한다.
12. 2구역에 진입 가능한지 확인한다.
13. 레벨이 부족한 구역에 진입하려 할 때 이동이 차단되는지 확인한다.
14. 고난도 구역 몬스터의 체력과 보상이 더 높은지 확인한다.

## 8. 현재 제한 사항

- 이동은 `Transform` 직접 이동 방식이다.
- 물리 기반 충돌 이동은 적용되어 있지 않다.
- 카메라 벽 충돌 보정은 없다.
- 점프, 중력, 낙하 처리는 없다.
- 캐릭터 애니메이션은 없다.
- 몬스터 공격 및 플레이어 체력 시스템은 없다.
- 몬스터 스폰 시스템은 없고, 현재는 씬에 직접 배치되어 있다.
- 구역 진입 제한은 좌표 기반으로 처리한다.

## 9. 향후 개발 항목

- `CharacterController` 기반 이동으로 전환
- 점프 및 중력 적용
- 달리기 입력 추가
- 카메라 장애물 회피
- 애니메이션 캐릭터 적용
- 지형 및 장애물 배치
- 미션 또는 수집 요소 추가
- 몬스터 스폰 시스템 추가
- 플레이어 체력 및 피격 처리
- 공격 이펙트와 피격 피드백 추가
- 보상 상점 또는 장비 시스템 추가
