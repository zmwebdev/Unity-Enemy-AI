# KayKit Adventurers Asset Setup Guide

## 🎨 Asset Pack Deskargatu eta Inportatu / Download and Import

### 1️⃣ Deskargatu / Download

1. Joan → https://kaylousberg.itch.io/kaykit-adventurers
2. **Download Now** klikatu (Free edo donate)
3. ZIP fitxategia deskargatu

### 2️⃣ Deskonprimitu / Extract

1. ZIP fitxategia deskonprimitu
2. Aurkituko dituzu:
   ```
   KayKit_Adventurers/
   ├── Characters/
   │   ├── gltf/
   │   ├── fbx/
   │   └── source/
   └── ...
   ```

### 3️⃣ Unity-ra Inportatu / Import to Unity

#### Aukera A: Drag & Drop (Gomendatua / Recommended)

1. Unity Editor-ean ireki proiektua
2. `Assets/` karpetan sortu `KayKit` karpeta berria:
   - `Assets/KayKit/`
3. Windows Explorer-etik **FBX** fitxategiak arrastu Unity-ra:
   - `Assets/KayKit/` karpetara

#### Aukera B: Import Package

1. Unity-n: `Assets → Import New Asset...`
2. Aukeratu FBX fitxategiak
3. `Import` klikatu

---

## 🏃 Player Setup - Animazioekin / Player Setup with Animations

### 1️⃣ Player Character Sortu / Create Player Character

1. **Hierarchy**: Eskuineko klik → `3D Object → Cube` (PROVISIONAL)
2. Izena: `Player`
3. **Inspector**: Gehitu `Player` tag
4. **Inspector**: Layer → `Player`

### 2️⃣ KayKit Character-a Erabili / Use KayKit Character

1. `Assets/KayKit/Characters/` → Aukeratu `character_*.fbx` 
   - Adibidez: `character_knight.fbx` edo `character_rogue.fbx`
2. Arrastu **Hierarchy**-ra `Player` GameObject-aren barnera (child moduan)
3. Posizionatu:
   - Position: `(0, 0, 0)`
   - Rotation: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

### 3️⃣ Player Components Konfiguratu / Configure Player Components

`Player` GameObject-ean (parent):

1. **Capsule Collider** gehitu:
   - `Add Component → Capsule Collider`
   - Radius: `0.5`
   - Height: `2`
   - Center: `(0, 1, 0)`

2. **Rigidbody** gehitu:
   - `Add Component → Rigidbody`
   - Mass: `1`
   - Drag: `0`
   - Angular Drag: `0.05`
   - ✅ Use Gravity
   - ❌ Is Kinematic
   - **Constraints**:
     - Freeze Rotation: X, Y, Z ✅

3. **PlayerMovement** script gehitu (lehendik baduzu)
   - Edo sortu script berria player mugimendurako

---

## 🎭 Player Animator Setup

### 1️⃣ Animator Controller Sortu / Create Animator Controller

1. `Assets/Animations/` karpeta sortu (ez badago)
2. Eskuineko klik → `Create → Animator Controller`
3. Izena: `PlayerAnimator`

### 2️⃣ Animazioak Aurkitu / Find Animations

KayKit pack-ean animazioak:
```
Assets/KayKit/Characters/gltf/
├── character_*.gltf
└── animations/
    ├── idle.gltf
    ├── walking.gltf
    ├── running.gltf
    ├── jumping.gltf
    └── ...
```

### 3️⃣ Animator Controller Konfiguratu / Configure Animator Controller

1. Bi klik `PlayerAnimator` → Animator window irekitzen da

2. **States** sortu:
   ```
   Entry → Idle (default)
   ├─→ Walk
   ├─→ Run
   └─→ Jump
   ```

3. **Parametroak** gehitu (Parameters tab):
   - `Speed` (Float)
   - `IsJumping` (Bool)

4. **Transitions** sortu:

   **Idle → Walk**:
   - Condition: `Speed > 0.1`
   - Has Exit Time: ❌
   - Transition Duration: `0.1`

   **Walk → Idle**:
   - Condition: `Speed < 0.1`
   - Has Exit Time: ❌
   - Transition Duration: `0.1`

   **Walk → Run**:
   - Condition: `Speed > 5`
   - Has Exit Time: ❌

   **Run → Walk**:
   - Condition: `Speed < 5`
   - Has Exit Time: ❌

   **Any State → Jump**:
   - Condition: `IsJumping == true`
   - Has Exit Time: ❌

   **Jump → Idle**:
   - Has Exit Time: ✅
   - Exit Time: `0.8`

### 4️⃣ Animator Component Gehitu / Add Animator Component

`Player` GameObject-ean (edo character child-ean):

1. **Add Component** → `Animator`
2. **Controller**: Aukeratu `PlayerAnimator`
3. **Avatar**: Auto-generated avatar (Unity-k automatikoki sortuko du FBX-tik)

---

## 👾 Enemy Setup - Animazioekin / Enemy Setup with Animations

### 1️⃣ Enemy Character Sortu / Create Enemy Character

1. **Hierarchy**: Eskuineko klik → `Create Empty`
2. Izena: `Enemy`
3. **Inspector**: Tag → `Enemy` (sortu behar baduzu)
4. **Inspector**: Layer → `Enemy` (sortu behar baduzu)

### 2️⃣ KayKit Enemy Character-a Erabili / Use KayKit Enemy Character

1. `Assets/KayKit/Characters/` → Aukeratu enemy-rako karaktere bat:
   - `character_skeleton.fbx`
   - `character_orc.fbx`
   - edo beste edozein
2. Arrastu **Hierarchy**-ra `Enemy` GameObject-aren barnera (child moduan)
3. Posizionatu:
   - Position: `(0, 0, 0)`
   - Rotation: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

### 3️⃣ Enemy Components Konfiguratu / Configure Enemy Components

`Enemy` GameObject-ean (parent):

1. **Capsule Collider** gehitu:
   - `Add Component → Capsule Collider`
   - Radius: `0.5`
   - Height: `2`
   - Center: `(0, 1, 0)`

2. **NavMeshAgent** gehitu:
   - `Add Component → NavMeshAgent`
   - Speed: `3.5`
   - Angular Speed: `120`
   - Acceleration: `8`
   - Stopping Distance: `0`
   - Auto Braking: ✅
   - Radius: `0.5`
   - Height: `2`
   - Base Offset: `0`

3. **RangeDetector** gehitu
4. **LineOfSightDetector** gehitu
5. **EnemyAI** gehitu (FSM script)

---

## 🎬 Enemy Animator Setup

### 1️⃣ Enemy Animator Controller Sortu / Create Enemy Animator Controller

1. `Assets/Animations/` → Eskuineko klik
2. `Create → Animator Controller`
3. Izena: `EnemyAnimator`

### 2️⃣ Animator Controller Konfiguratu / Configure Animator Controller

1. Bi klik `EnemyAnimator` → Animator window irekitzen da

2. **States** sortu (FSM egoeretara mapeatuta):
   ```
   Entry → Idle
   ├─→ Patrol (walking animation)
   ├─→ Chase (running animation)
   └─→ Attack (attack animation)
   ```

3. **Parametroak** gehitu (Parameters tab):
   - `CurrentState` (Int)
     - 0 = Idle
     - 1 = Patrol
     - 2 = Chase
     - 3 = Attack

4. **Transitions** sortu:

   **Idle → Patrol**:
   - Condition: `CurrentState == 1`
   - Has Exit Time: ❌
   - Transition Duration: `0.2`

   **Idle → Chase**:
   - Condition: `CurrentState == 2`
   - Has Exit Time: ❌
   - Transition Duration: `0.1`

   **Patrol → Chase**:
   - Condition: `CurrentState == 2`
   - Has Exit Time: ❌
   - Transition Duration: `0.1`

   **Chase → Attack**:
   - Condition: `CurrentState == 3`
   - Has Exit Time: ❌
   - Transition Duration: `0.1`

   **Attack → Idle**:
   - Condition: `CurrentState == 0`
   - Has Exit Time: ❌
   - Transition Duration: `0.2`

   **Attack → Chase**:
   - Condition: `CurrentState == 2`
   - Has Exit Time: ❌
   - Transition Duration: `0.1`

   **(Any State → Idle, Patrol, Chase, Attack)**:
   - Sortu transition guztiak egoeretara

### 3️⃣ Animator Component Gehitu / Add Animator Component

`Enemy` GameObject-ean (edo character child-ean):

1. **Add Component** → `Animator`
2. **Controller**: Aukeratu `EnemyAnimator`
3. **Avatar**: Auto-generated avatar

---

## 🔗 FSM eta Animazioak Lotu / Connect FSM with Animations

### EnemyAI.cs Eguneratu / Update EnemyAI.cs

Gehitu Animator erreferentzia:

```csharp
[Header("Animation")]
private Animator animator;

private void Awake()
{
    // ... (existing code)
    
    // Get Animator (child-ean egon daiteke)
    animator = GetComponentInChildren<Animator>();
}
```

### Egoera bakoitzean animazio parametroa aldatu / Change animation parameter in each state

#### **IdleState.cs** - Enter metodoan:

```csharp
public override void Enter()
{
    Debug.Log("Entering IDLE state");
    idleTimer = 0f;

    // Stop movement
    if (enemy.Agent != null)
    {
        enemy.Agent.isStopped = true;
        enemy.Agent.velocity = Vector3.zero;
    }

    // SET ANIMATION
    enemy.SetAnimationState(0); // Idle = 0
}
```

#### **PatrolState.cs** - Enter metodoan:

```csharp
public override void Enter()
{
    Debug.Log("Entering PATROL state");

    if (enemy.Agent != null)
    {
        enemy.Agent.isStopped = false;
        enemy.Agent.speed = enemy.PatrolSpeed;
    }

    // SET ANIMATION
    enemy.SetAnimationState(1); // Patrol = 1

    MoveToNextPatrolPoint();
}
```

#### **ChaseState.cs** - Enter metodoan:

```csharp
public override void Enter()
{
    Debug.Log("Entering CHASE state");
    timeSinceLastSeen = 0f;

    if (enemy.Agent != null)
    {
        enemy.Agent.isStopped = false;
        enemy.Agent.speed = enemy.ChaseSpeed;
    }

    // SET ANIMATION
    enemy.SetAnimationState(2); // Chase = 2
}
```

#### **AttackState.cs** - Enter metodoan:

```csharp
public override void Enter()
{
    Debug.Log("Entering ATTACK state");

    if (enemy.Agent != null)
    {
        enemy.Agent.isStopped = true;
        enemy.Agent.velocity = Vector3.zero;
    }

    // SET ANIMATION
    enemy.SetAnimationState(3); // Attack = 3

    lastAttackTime = -attackCooldown;
}
```

### EnemyAI.cs - Metodo berria gehitu / Add new method to EnemyAI.cs

```csharp
/// <summary>
/// Set animation state parameter
/// </summary>
public void SetAnimationState(int stateIndex)
{
    if (animator != null)
    {
        animator.SetInteger("CurrentState", stateIndex);
    }
}
```

---

## 🎯 Attack Animation Event

Attack animazioan **Animation Event** gehitu damage-a emateko:

### 1️⃣ Animation Event Sortu / Create Animation Event

1. `Assets/KayKit/Characters/animations/` → Aukeratu `attack.gltf`
2. **Inspector** → **Animation** tab
3. Aukeratu attack animation clip-a
4. Timeline-n klik (attack momentuan, adibidez frame 15)
5. **Add Event** button
6. Function: `OnAttackHit`

### 2️⃣ EnemyAI.cs - OnAttackHit metodoa gehitu / Add OnAttackHit method

```csharp
/// <summary>
/// Called by animation event when attack hits
/// </summary>
public void OnAttackHit()
{
    if (PlayerTarget != null)
    {
        float distanceToPlayer = Vector3.Distance(transform.position, PlayerTarget.transform.position);
        
        if (distanceToPlayer <= AttackRange)
        {
            Debug.Log($"HIT! Dealing {AttackDamage} damage!");
            
            // Apply damage to player
            // PlayerHealth playerHealth = PlayerTarget.GetComponent<PlayerHealth>();
            // if (playerHealth != null)
            // {
            //     playerHealth.TakeDamage(AttackDamage);
            // }
        }
    }
}
```

---

## 📋 Checklist - Setup Osoa / Complete Setup

### Player:
- ✅ KayKit character imported
- ✅ Capsule Collider
- ✅ Rigidbody (constraints frozen)
- ✅ Animator + PlayerAnimator Controller
- ✅ Animations configured (Idle, Walk, Run, Jump)
- ✅ PlayerMovement script

### Enemy:
- ✅ KayKit character imported
- ✅ Capsule Collider
- ✅ NavMeshAgent
- ✅ RangeDetector + LineOfSightDetector
- ✅ EnemyAI script (FSM)
- ✅ Animator + EnemyAnimator Controller
- ✅ Animations configured (Idle, Patrol, Chase, Attack)
- ✅ SetAnimationState() integrated
- ✅ OnAttackHit() animation event

### Scene:
- ✅ NavMesh baked
- ✅ Patrol points created
- ✅ Player layer configured
- ✅ Enemy layer configured
- ✅ Camera positioned

---

## 🎮 Test eta Debug / Test and Debug

### Play moduan egiaztatu / Verify in Play mode:

1. ▶️ **Play** sakatu
2. **Console**: Egoera aldaketak ikusten dira?
   - "Entering IDLE state"
   - "State changed to: PatrolState"
3. **Scene View**: Animazioak aldatzen dira?
4. **Game View**: Karaktereak behar bezala mugitzen dira?

### Debugging Tips:

- **Animator window** ireki Play moduan → Ikusiko duzu transitions real-time-an
- **Console** → State logs
- **Scene View** → Gizmos (detection ranges)
- **Inspector** → Animator parameters (CurrentState aldatzen da?)

---

## ⚠️ Ohiko Arazoak / Common Issues

### Animazioak ez dira agertzen / Animations don't show

**Soluzioa / Solution:**
1. Ziurtatu Animator component-a aktibo dagoela
2. Animator Controller-a asignatuta dago?
3. Avatar konfiguratu da? (Unity-k auto-generate egin behar du FBX-tik)

### Karakterea lurrean "hondoratzen" da / Character sinks into ground

**Soluzioa / Solution:**
1. Base Offset aldatu NavMeshAgent-ean: `0` → `0.1`
2. Capsule Collider Center: `(0, 1, 0)`

### Animazio bat ez da behar bezala itzultzen / Animation doesn't transition properly

**Soluzioa / Solution:**
1. Has Exit Time: ❌ (desgaitu transizioen)
2. Transition Duration txikia: `0.1` - `0.2`
3. Interrupt Source: `Current State`

### Attack animazioa errepikatzen da etengabe / Attack animation loops forever

**Soluzioa / Solution:**
1. Attack animation clip-ean:
   - **Inspector** → Loop Time: ❌ (desgaitu)

---

## 🎨 Estilo Pertsonalizatu / Customize Style

### Karaktere ezberdina erabili / Use different character:

KayKit pack-ean hainbat karakter daude:
- `character_knight.fbx` - Knight
- `character_rogue.fbx` - Rogue
- `character_mage.fbx` - Mage
- `character_skeleton.fbx` - Skeleton (enemy-rako)
- `character_orc.fbx` - Orc (enemy-rako)

### Material-ak aldatu / Change materials:

1. Character model-ean → Inspector → Materials
2. Material berriak sortu `Assets/Materials/`
3. Koloreak aldatu

---

## 🚀 Proiektuaren Egoera Orain / Project Status Now

Orain duzu:
1. ✅ **FSM Code** sistema osoa
2. ✅ **KayKit Adventurers** integratuta
3. ✅ **Animazioak** FSM-rekin lotuta
4. ✅ **Player** eta **Enemy** funtzional
5. ✅ **Tutorial dokumentazio** osoa

**Prest dago erakusteko ikasleei!** 🎓🎮

---

## 📚 Hurrengo Tutorialak / Next Tutorials

1. **Health System** - Osasun sistema player eta enemy-rentzat
2. **UI System** - Health bar, score, etc.
3. **Sound Effects** - Soinu efektuak
4. **Particle Effects** - Hit effects, dust, etc.
5. **Multiple Enemies** - Hainbat etsai kudeatu

