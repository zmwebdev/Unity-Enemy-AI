# Enemy AI - Finite State Machine Tutorial

## Sarrera / Introduction

Tutorial honetan **Finite State Machine (FSM)** bat **kode hutsez** nola programatu ikasten dugu, Unity-ren Behavior Graph erabili gabe.

In this tutorial we learn how to program a **Finite State Machine (FSM)** with **pure code**, without using Unity's Behavior Graph.

---

## FSM Egitura / FSM Structure

### 1. **EnemyState.cs** - Oinarrizko Klasea / Base Class

Egoera guztientzako oinarrizko klase abstraktua. Klase hau heredatuko dute gainerako egoera guztiek.

Abstract base class for all states. All other states will inherit from this class.

**Metodoak / Methods:**
- `Enter()` - Egoera hau sartzen denean
- `Update()` - Frame bakoitzean (egoera aktibo dagoenean)
- `FixedUpdate()` - Fisika frame bakoitzean
- `Exit()` - Egoeratik irteten denean

---

### 2. **EnemyStateMachine.cs** - FSM Kudeatzailea / FSM Manager

Egoeren arteko trantsizioak kudeatzen ditu.

Manages transitions between states.

**Funtzio nagusiak / Main functions:**
```csharp
Initialize(EnemyState startingState)  // Hasierako egoera ezarri
ChangeState(EnemyState newState)      // Egoera aldatu
Update()                               // Egungo egoeraren Update deitu
```

---

## Egoerak / States

### 3. **IdleState** - Geldirik / Idle

Etsaia **geldirik** dago eta ingurura begiratzen du.

Enemy **stands still** and looks around.

**Trantsizioak / Transitions:**
- Jokalaria detektatu → **ChaseState**
- Denbora pasa → **PatrolState**

---

### 4. **PatrolState** - Patruilatzen / Patrolling

Etsaia **patrol puntuen artean** mugitzen da.

Enemy **moves between patrol points**.

**Trantsizioak / Transitions:**
- Jokalaria detektatu → **ChaseState**
- Ez dago patrol punturik → **IdleState**

---

### 5. **ChaseState** - Jarraitzen / Chasing

Etsaia **jokalaria jarraitzen** du.

Enemy **chases the player**.

**Trantsizioak / Transitions:**
- Jokalaria hurbil → **AttackState**
- Jokalaria galdu → **IdleState**
- Jokalaria ikusezina → Azken posiziora joan

---

### 6. **AttackState** - Erasotzen / Attacking

Etsaia **jokalaria erasotzen** du.

Enemy **attacks the player**.

**Trantsizioak / Transitions:**
- Jokalaria urrun → **ChaseState**
- Jokalaria galdu → **IdleState**

---

## EnemyAI.cs - Kontrol Nagusia / Main Controller

FSM sistema osoa kudeatzen duen script nagusia.

Main script that manages the entire FSM system.

**Komponente beharrezkoak / Required components:**
- `NavMeshAgent` - Mugimendurako
- `RangeDetector` - Distantzia detekzioa
- `LineOfSightDetector` - Ikusmen detekzioa

**Parametroak / Parameters:**
- `patrolPoints[]` - Patrol puntuak
- `patrolSpeed` - Patrol abiadura
- `chaseSpeed` - Chase abiadura
- `attackRange` - Eraso distantzia
- `attackDamage` - Eraso damage-a

---

## Setup Pausuak Unity-n / Setup Steps in Unity

### 1. Scene Prestatu / Prepare Scene

1. Sortu Empty GameObject → `Enemy`
2. Gehitu `NavMeshAgent` component
3. Gehitu `RangeDetector` component
4. Gehitu `LineOfSightDetector` component
5. Gehitu `EnemyAI` script

### 2. Patrol Puntuak / Patrol Points

1. Sortu Empty GameObjects → `PatrolPoint1`, `PatrolPoint2`, ...
2. Kokatu eszenan
3. `EnemyAI` scriptean patrol points array-an asignatu

### 3. Parametroak Konfiguratu / Configure Parameters

`EnemyAI` inspectorean:
- **Patrol Speed**: 2-3
- **Chase Speed**: 4-5
- **Attack Range**: 2-3
- **Attack Damage**: 10

`RangeDetector` inspectorean:
- **Detection Radius**: 10-15
- **Detection Mask**: Player layer

`LineOfSightDetector` inspectorean:
- **Detection Range**: 10-15
- **Detection Height**: 1-2
- **Player Layer Mask**: Player layer

### 4. NavMesh Bake

1. `Window → AI → Navigation`
2. `Bake` tab → `Bake` button

---

## FSM Diagramma / FSM Diagram

```
    ┌─────────┐
    │  IDLE   │ ◄──┐
    └────┬────┘    │
         │         │
         ▼         │
    ┌─────────┐   │
    │ PATROL  │   │ (lose player)
    └────┬────┘   │
         │         │
         ▼         │
    ┌─────────┐   │
    │  CHASE  ├───┘
    └────┬────┘
         │
         ▼
    ┌─────────┐
    │ ATTACK  │
    └─────────┘
```

---

## Abantailak / Advantages

✅ **Kode garbia** - Erraz irakurri eta ulertu  
✅ **Modular** - Egoera berriak erraz gehitu  
✅ **Debug erraza** - Console-n egoera aldaketak ikusten dira  
✅ **Hezkuntza** - Ikasleek FSM kontzeptua ulertzen dute  

---

## Hobetzeko Ideiak / Improvement Ideas

1. **Animazioak gehitu** - Animator Controller erabiliz
2. **Soinu efektuak** - AudioSource erabiliz
3. **Health System** - Enemy health kudeatu
4. **Multiple Enemies** - Hainbat etsai koordinatu
5. **Difficulty Levels** - Parametroak aldatu

---

## Konparazio Behavior Graph vs FSM Code / Comparison

| Aspektua | Behavior Graph | FSM Code |
|----------|----------------|----------|
| **Ikasteko zailtasuna** | Erraza (bisualki) | Ertaina (kod eskatzen du) |
| **Kontrola** | Mugatua | Osoa |
| **Debugging** | Bisual graph | Console logs |
| **Egokia** | Prototipoak | Produktzioa |
| **Flexibilitatea** | Ertaina | Altua |

---

## Ondorioak / Conclusions

FSM bat **kode hutsez** programatzea oso **hezkuntza tresna** ona da:

- Ikasleek **logika** ulertzen dute
- **Kontrola** osoa kodea programatzeko
- **Oinarri** sendoa AI konplexuagorako

Programming an FSM with **pure code** is an excellent **educational tool**:

- Students understand the **logic**
- **Full control** over code
- Strong **foundation** for more complex AI

---

## Erreferentziak / References

- Unity NavMeshAgent: https://docs.unity3d.com/Manual/nav-NavigationSystem.html
- State Pattern: https://refactoring.guru/design-patterns/state
- Game AI Pro: https://www.gameaipro.com/

