# FSM Enemy AI - Quick Start Guide

## 🎨 Animazioekin / With Animations

**KayKit Adventurers** asset pack-a erabili nahi baduzu animazioekin:

If you want to use **KayKit Adventurers** asset pack with animations:

👉 **[ASSET_SETUP_GUIDE.md](ASSET_SETUP_GUIDE.md)** ← Pausoz pausoko gida / Step-by-step guide

---

## 🚀 Pausu Azkarrak / Quick Steps (Basic Setup)

### 1️⃣ Scene Prestatu / Prepare Scene

```
Hierarchy-n eskuineko klik → Create Empty
  └─ Izena: "Enemy"
```

### 2️⃣ Componenteak Gehitu / Add Components

`Enemy` GameObject-ean Inspector-ean:

1. **Add Component** → `NavMeshAgent`
2. **Add Component** → `RangeDetector` (script)
3. **Add Component** → `LineOfSightDetector` (script)
4. **Add Component** → `EnemyAI` (script)

### 3️⃣ Patrol Puntuak Sortu / Create Patrol Points

```
Hierarchy-n eskuineko klik → Create Empty
  ├─ PatrolPoint1 (Transform: X=0, Y=0, Z=0)
  ├─ PatrolPoint2 (Transform: X=10, Y=0, Z=0)
  ├─ PatrolPoint3 (Transform: X=10, Y=0, Z=10)
  └─ PatrolPoint4 (Transform: X=0, Y=0, Z=10)
```

### 4️⃣ EnemyAI Konfiguratu / Configure EnemyAI

Inspector-en `EnemyAI` script-ean:

**References:**
- `Player Transform`: Drag & drop Player GameObject

**Patrol Settings:**
- `Patrol Points`: Array → Size = 4
  - Element 0: PatrolPoint1
  - Element 1: PatrolPoint2
  - Element 2: PatrolPoint3
  - Element 3: PatrolPoint4
- `Patrol Speed`: **2**

**Chase Settings:**
- `Chase Speed`: **4**

**Attack Settings:**
- `Attack Range`: **2.5**
- `Attack Damage`: **10**

### 5️⃣ RangeDetector Konfiguratu / Configure RangeDetector

Inspector-en `RangeDetector` script-ean:

- `Detection Radius`: **10**
- `Detection Mask`: Select **Player** layer

### 6️⃣ LineOfSightDetector Konfiguratu / Configure LineOfSightDetector

Inspector-en `LineOfSightDetector` script-ean:

- `M_playerLayerMask`: Select **Player** layer
- `M_detectionRange`: **10**
- `M_detectionHeight`: **1.5**

### 7️⃣ NavMesh Bake

1. `Window → AI → Navigation`
2. Select **Bake** tab
3. Click **Bake** button

### 8️⃣ Play!

Press **Play** button eta etsaia funtzionatzen ikusiko duzu!

---

## 🔍 Debugging

### Console-n egoera aldaketak ikusi:

```
Entering IDLE state
State changed to: IdleState
Entering PATROL state
State changed to: PatrolState
Entering CHASE state
State changed to: ChaseState
```

### Scene View-n visualizatu:

- **Gorria** (Red): Attack range
- **Ziana** (Cyan): Patrol points
- **Horia** (Yellow): Last known player position
- **Berdea/Horia** (Green/Yellow): Detection range

---

## ⚠️ Common Errors

### Error: "Agent not on NavMesh"

**Soluzioa / Solution:**
1. Ziurtatu `Window → AI → Navigation → Bake` egin duzula
2. Enemy GameObject-a **NavMesh gainean** dago

### Error: "RangeDetector detects nothing"

**Soluzioa / Solution:**
1. Player-ak **collider** dauka?
2. Player-en layer **Player** da?
3. `RangeDetector → Detection Mask` **Player** layer aukeratu duzu?

### Error: "LineOfSight not working"

**Soluzioa / Solution:**
1. `LineOfSightDetector → M_playerLayerMask` **Player** layer aukeratu duzu?
2. Ez dago **pareturik** etsaia eta jokalariaren artean?

---

## 📝 Code Understanding

### FSM Fluxua / FSM Flow:

```csharp
// 1. Awake() - Componenteak lortu
Agent = GetComponent<NavMeshAgent>();

// 2. Awake() - States sortu
IdleState = new IdleState(this, stateMachine);

// 3. Start() - Hasierako egoera
stateMachine.Initialize(IdleState);

// 4. Update() - Egoeraren Update deitu
stateMachine.Update();
```

### Egoera bat aldatzea / Changing a state:

```csharp
// ChaseState.cs-n:
if (distanceToPlayer <= enemy.AttackRange)
{
    stateMachine.ChangeState(enemy.AttackState);
}
```

---

## 🎯 Next Steps

1. ✅ FSM oinarria funtzionatzen
2. 🎨 **Animazioak gehitu**
3. 🔊 **Soinu efektuak gehitu**
4. 💚 **Health System implementatu**
5. 🤖 **Etsai gehiago gehitu**

---

## 📚 Learning Resources

- **State Pattern**: https://refactoring.guru/design-patterns/state
- **Unity NavMesh**: https://docs.unity3d.com/Manual/nav-NavigationSystem.html
- **FSM in Game Dev**: https://gamedevelopment.tutsplus.com/finite-state-machines-theory-and-implementation--gamedev-11867t

