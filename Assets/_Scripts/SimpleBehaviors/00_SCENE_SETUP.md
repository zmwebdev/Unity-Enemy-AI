# 🎬 Scene Setup Oinarrizkoa / Basic Scene Setup

## 🎯 Helburua / Goal

Tutorial-ak hasteko behar den **guztia prestatzea** hutsetik.

Prepare **everything needed** to start the tutorials from scratch.

---

## ⚙️ 0. Unity Proiektua Sortu / Create Unity Project

### Lehenengo Aldiz / First Time:

1. Ireki **Unity Hub**
2. Klikatu **New Project**
3. Aukeratu **3D (URP)** template
   - Universal Render Pipeline gomendatua
4. Ezarri:
   - Project Name: `Enemy-AI-Tutorial`
   - Location: Aukeratu non gorde
5. Klikatu **Create Project**
6. ⏳ Itxaron Unity kargatu arte

### Proiektua Dagoeneko Badago / If Project Already Exists:

1. Unity Hub → **Projects**
2. Aukeratu `Enemy-AI-Tutorial`
3. Klikatu **Open**

---

## 🗺️ 1. Scene Berria Sortu / Create New Scene

1. Unity Editor-ean: `File → New Scene`
2. Aukeratu **Basic (Built-in)** edo **Basic (URP)**
3. Klikatu **Create**
4. Gorde: `Ctrl+S` (Windows) edo `Cmd+S` (Mac)
   - Izena: `00_Practice_Scene`
   - Kokalekua: `Assets/Scenes/`
5. Klikatu **Save**

**Emaitza / Result:**
- Scene berria kargatu da
- Hierarchy-n: Main Camera + Directional Light

---

## 🟩 2. Zorua Sortu / Create Ground

### Aukera A: Plane (Erraza)

1. **Hierarchy**: Eskuineko klik → `3D Object → Plane`
2. **Izena aldatu**: `Ground`
3. **Inspector** (Transform):
   - Position: `(0, 0, 0)`
   - Rotation: `(0, 0, 0)`
   - Scale: `(2, 1, 2)` ← Zorua handiagoa
4. **Material bat gehitu** (optional):
   - `Assets/` karpetan: Eskuineko klik → `Create → Material`
   - Izena: `GroundMaterial`
   - Kolore bat aukeratu (adibidez: gris)
   - Arrastu `Ground` GameObject-era

### Aukera B: Cube (Plataforma)

1. **Hierarchy**: Eskuineko klik → `3D Object → Cube`
2. **Izena**: `Ground`
3. **Inspector** (Transform):
   - Position: `(0, -0.5, 0)`
   - Rotation: `(0, 0, 0)`
   - Scale: `(20, 1, 20)` ← Plataforma handia

**Emaitza / Result:**
✅ Zoruak ditugu karaktereak mugitzeko

---

## 🧑 3. Player Sortu / Create Player

### Player Oinarrizkoa (Fase 1-entzat)

1. **Hierarchy**: Eskuineko klik → `3D Object → Capsule`
2. **Izena**: `Player`
3. **Inspector** (Transform):
   - Position: `(0, 1, 0)` ← Zoruaren gainean
   - Rotation: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

4. **Tag eta Layer ezarri**:
   - **Tag**: `Player`
     - Inspector goian: Tag → **Add Tag...**
     - `+` → Idatzi: `Player` → Save
     - Itzuli Player GameObject-era
     - Tag → Aukeratu `Player`
   
   - **Layer**: `Player`
     - Inspector goian: Layer → **Add Layer...**
     - User Layer 6: Idatzi `Player`
     - Itzuli Player GameObject-era
     - Layer → Aukeratu `Player`

5. **Kolorea aldatu** (optional):
   - `Assets/` → `Create → Material`
   - Izena: `PlayerMaterial`
   - Kolore bat aukeratu (adibidez: berdea)
   - Arrastu `Player` Capsule-ra

6. **Rigidbody gehitu** (mugimendurako):
   - Player selected → Inspector → **Add Component**
   - Bilatu: `Rigidbody`
   - **Constraints**: Freeze Rotation X, Y, Z ✅
     - (Ekidin pilatua bira dezala)

### Player Mugimendua Gehitu (Optional - Fase 3+)

#### A. Input System Package Instalatu / Install Input System Package

1. **Package Manager** ireki:
   - Menu: `Window → Package Manager`

2. **Input System** bilatu eta instalatu:
   - Goian: Dropdown → `Unity Registry`
   - Bilatu: `Input System`
   - Aukeratu `Input System` package
   - Klikatu **Install** button
   - ⏳ Itxaron instalatu arte

3. **Unity restart** eskatuko du:
   - Klikatu **Yes** (Unity berrabiaraziko da)
   - Proiektua berriro kargatu

4. **Input System ezarri Active** moduan:
   - `Edit → Project Settings → Player`
   - **Other Settings** sekzioan
   - **Active Input Handling**: Aukeratu `Input System Package (New)` edo `Both`

<details>
<summary>📖 Klikatu Script eta Setup ikusteko / Click to see Script and Setup</summary>

#### B. Input Actions Asset Sortu / Create Input Actions Asset

1. **Assets/** karpetan: Eskuineko klik
2. `Create → Input Actions`
3. Izena: `PlayerInputActions`
4. Bi klik asset-ean (editatzeko)

5. **Action Maps** sortu:
   - Default "Player" action map dagoeneko dago
   - Klikatu `+` (Actions sekzioan)
   - Izena: `Move`
   - Action Type: `Value`
   - Control Type: `Vector2`

6. **Binding** gehitu Move action-ean:
   - `Move` action selected
   - Klikatu `+` → `Add 2D Vector Composite`
   - Zabaldu composite:
     - **Up**: W key (Keyboard → W)
     - **Down**: S key (Keyboard → S)
     - **Left**: A key (Keyboard → A)
     - **Right**: D key (Keyboard → D)

7. **Gorde**: Klikatu `Save Asset` (goian)

8. **Generate C# Class**:
   - Inspector-ean (PlayerInputActions selected)
   - ✅ `Generate C# Class` checkbox
   - Klikatu **Apply**
   - C# script sortuko da automatikoki

---

#### C. PlayerMovement Script (New Input System)

Sortu script berria: `Assets/_Scripts/SimpleBehaviors/SimplePlayerMovement.cs`

**Edo erabili dagoeneko sortuta dagoena:**
👉 [`SimplePlayerMovement.cs`](SimplePlayerMovement.cs) ✅ (Prest dago!)

Or use the already created one:
👉 [`SimplePlayerMovement.cs`](SimplePlayerMovement.cs) ✅ (Ready to use!)

<details>
<summary>📖 Klikatu kodea ikusteko (optional, dagoeneko sortuta) / Click to see code (optional, already created)</summary>

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SimplePlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    private Rigidbody rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Input System-ek automatikoki deitzen du
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        if (moveInput.magnitude >= 0.1f)
        {
            Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
            Vector3 newPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(newPosition);

            if (movement != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(movement);
                rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            }
        }
    }
}
```

</details>

---

#### D. Player Input Component Gehitu / Add Player Input Component

**⚠️ GARRANTZITSUA / IMPORTANT:** Pauso hau BEHARREZKOA da!

**This step is REQUIRED!**

1. **Player** GameObject selected
2. **Inspector**: `Add Component`
3. Bilatu: `Player Input`
4. **Konfiguratu / Configure**:
   ```
   Player Input Component:
   ├─ Actions: [Drag PlayerInputActions asset]
   ├─ Default Map: Player
   └─ Behavior: Invoke Unity Events
   ```

**Nola asignatu Actions / How to assign Actions:**
- Project window-an → Bilatu `PlayerInputActions` asset (edo `InputSystem_Actions`)
- **Drag** asset-a → Inspector → Player Input → **Actions** field-era

**Emaitza / Result:**
✅ Player Input component konfiguratuta!

---

#### E. SimplePlayerMovement Script Gehitu / Add SimplePlayerMovement Script

1. **Player** GameObject selected (oraindik)
2. **Inspector**: `Add Component` → Bilatu `Simple Player Movement`
3. Script gehitu da
4. Parametroak:
   - Move Speed: `5`
   - Rotation Speed: `10`

**Emaitza / Result:**
✅ SimplePlayerMovement script konfiguratuta!

4. **Aldatu PlayerMovement.cs** (sinplifikatua):

**Ez da beharrezkoa! Dagoeneko `SimplePlayerMovement.cs` prest dago!**

Not necessary! `SimplePlayerMovement.cs` is already ready!

👉 Erabili [`SimplePlayerMovement.cs`](SimplePlayerMovement.cs) (Sinplifikatua eta prest)

**Aukera gomendatua ikasleentzat!**

**This option is recommended for students!**

</details>

---

#### 🎮 Test Input System / Test Input System

1. Sakatu **Play** ▶️
2. **Game View**-an
3. Sakatu **W/A/S/D** (edo arrow keys)
4. Player mugitzen da! ✅

---

#### ⚠️ Ohiko Arazoak / Common Issues

**"PlayerInputActions does not exist"**

**Soluzioa / Solution:**
- PlayerInputActions asset selected → Inspector
- ✅ `Generate C# Class` checkbox
- Klikatu **Apply**
- Itxaron script sortu arte
- Unity-k berriro compile egingo du

**"Input Actions not responding"**

**Soluzioa / Solution:**
1. **Egiaztatu Player Input component daukala!** ← Ohikoena / Most common!
   - Player GameObject → Inspector
   - Player Input component ikusten da? Ez bada, gehitu!
2. PlayerInputActions asset ireki (bi klik)
3. Egiaztatu bindings zuzenak direla (W/A/S/D)
4. Klikatu **Save Asset**
5. Player Input component → Actions field → Assign asset

**"Old Input Manager conflicts"**

**Soluzioa / Solution:**
- `Edit → Project Settings → Player`
- Active Input Handling → `Input System Package (New)`
- (edo `Both` bi sistemak probatu nahi badituzu)

**Emaitza / Result:**
✅ Player GameObject dugu (berdea, mugitzen daiteke)

---

## 🤖 4. Enemy Sortu / Create Enemy

### Enemy Oinarrizkoa

1. **Hierarchy**: Eskuineko klik → `3D Object → Capsule`
2. **Izena**: `Enemy`
3. **Inspector** (Transform):
   - Position: `(5, 1, 5)` ← Zoruaren gainean, Player-etik urrun
   - Rotation: `(0, 0, 0)`
   - Scale: `(1, 1, 1)`

4. **Tag eta Layer ezarri**:
   - **Tag**: `Enemy`
     - Inspector → Tag → **Add Tag...**
     - `+` → Idatzi: `Enemy` → Save
     - Itzuli Enemy GameObject-era
     - Tag → `Enemy`
   
   - **Layer**: `Enemy`
     - Inspector → Layer → **Add Layer...**
     - User Layer 7: Idatzi `Enemy`
     - Itzuli Enemy GameObject-era
     - Layer → `Enemy`

5. **Kolorea aldatu**:
   - `Assets/` → `Create → Material`
   - Izena: `EnemyMaterial`
   - Kolore bat aukeratu (adibidez: gorria)
   - Arrastu `Enemy` Capsule-ra

6. **Capsule Collider** (dagoeneko dago):
   - Ez dago ezer gehitu beharrik

**Emaitza / Result:**
✅ Enemy GameObject dugu (gorria)

---

## 🗺️ 5. NavMesh Bake (Patrol/Chase/Attack-rako)

### NavMesh Prestatu

1. **Ground GameObject selected**
2. **Inspector** goian: Klikatu **Static** ✅
   - Agertuko da menua: **Yes, change children**
3. Orain Ground "Static" da (NavMesh-erako)

### NavMesh Bake

1. Menu: `Window → AI → Navigation` (Legacy)
2. **Bake** tab
3. Parametroak (default-ak ondo):
   - Agent Radius: `0.5`
   - Agent Height: `2`
   - Max Slope: `45`
   - Step Height: `0.4`
4. Klikatu **Bake** button (behean)
5. ⏳ Itxaron (segundu gutxi)

**Emaitza / Result:**
✅ NavMesh bakatua dago (urdina zoruaren gainean Scene View-n)

**Egiaztatu / Verify:**
- Scene View-n ikusi behar duzu zoru urdina (NavMesh area)
- Ez baduzu ikusten: Scene View goian → Click Gizmos → Navigation Gizmos enabled

---

## 📹 6. Kamera Posizionatu / Position Camera

### Kamera hobeto ikusteko / Better camera view

1. **Main Camera** selected (Hierarchy-n)
2. **Inspector** (Transform):
   - Position: `(0, 10, -10)`
   - Rotation: `(45, 0, 0)`

**Edo / Or:**

Scene View-n kamera manual posizionatu:
1. Scene View-n mugitu kamera (eskuineko mouse + drag)
2. Main Camera selected
3. Menu: `GameObject → Align With View` (Ctrl+Shift+F)

**Emaitza / Result:**
✅ Kamera ondo posizionatuta Player eta Enemy ikusteko

---

## 💡 7. Lighting (Optional)

### Directional Light

1. **Directional Light** selected (Hierarchy-n)
2. **Inspector** (Transform):
   - Rotation: `(50, -30, 0)` (angle hobea)

### Ambient Light (Optional)

1. `Window → Rendering → Lighting`
2. **Environment** tab
3. **Skybox Material**: Default edo aukeratu beste bat
4. **Environment Lighting**: Intensity apur bat igo (adibidez: 1.2)

**Emaitza / Result:**
✅ Iluminazio ona

---

## ✅ 8. Scene Setup Osoa / Complete Scene Setup

### Egiaztatu Hierarchy / Verify Hierarchy:

```
Hierarchy
├── Main Camera
├── Directional Light
├── Ground (Plane edo Cube)
├── Player (Capsule, berdea, Rigidbody, Player Input, SimplePlayerMovement)
└── Enemy (Capsule, gorria)
```

### Egiaztatu Player Components / Verify Player Components:

**Player GameObject → Inspector:**

```
Player
├─ Transform
├─ Capsule Collider          ✅
├─ Mesh Renderer              ✅
├─ Rigidbody                  ✅
│  ├─ Is Kinematic: ❌ (NO!)
│  └─ Freeze Rotation: X✅ Y✅ Z✅
├─ Player Input               ✅ ← BEHARREZKOA / REQUIRED!
│  ├─ Actions: [PlayerInputActions assigned]
│  └─ Default Map: Player
└─ Simple Player Movement     ✅
   ├─ Move Speed: 5
   └─ Rotation Speed: 10
```

### Egiaztatu Layers / Verify Layers:

1. `Edit → Project Settings → Tags and Layers`
2. **Tags**:
   - Player ✅
   - Enemy ✅
3. **Layers**:
   - User Layer 6: Player ✅
   - User Layer 7: Enemy ✅

### Egiaztatu NavMesh / Verify NavMesh:

1. Scene View-n Ground urdina ikusten da ✅
2. `Window → AI → Navigation → Bake` tab → NavMesh bakatua ✅

---

## 🎮 9. Test Play

### Lehenengo Testa / First Test

1. Sakatu **Play** ▶️ button (goian)
2. **Game View**-ra aldatu
3. Ikusi Player eta Enemy scene-an
4. (Player mugitzen baduzu: W/A/S/D)
5. Sakatu **Play** berriro gelditzeko

**Emaitza / Result:**
✅ Scene funtzionatzen du!

---

## 📦 10. Scene Template Gorde / Save Scene Template

### Scene hau template moduan gorde

1. `Ctrl+S` (edo `Cmd+S`) → Gorde
2. Kopia bat sortu hurrengorako:
   - `Assets/Scenes/00_Practice_Scene`
   - Eskuineko klik → **Duplicate**
   - Izena: `01_Idle_Practice`

Orain kopia hau erabiliko duzu tutorial bakoitzerako!

---

## 📋 Checklist Bukaerarako / Final Checklist

Egiaztatu dena prest dagoela / Verify everything is ready:

- [ ] ✅ Unity proiektua sortuta
- [ ] ✅ Scene berria sortuta eta gordeta
- [ ] ✅ Ground (zorua) sortuta
- [ ] ✅ Player sortuta (berdea, Player tag/layer)
- [ ] ✅ Player → Rigidbody (Is Kinematic = ❌)
- [ ] ✅ Player → **Player Input component** (Actions assigned) ⭐
- [ ] ✅ Player → SimplePlayerMovement script
- [ ] ✅ Input System package instalatuta
- [ ] ✅ PlayerInputActions asset sortuta eta konfiguratuta
- [ ] ✅ Enemy sortuta (gorria, Enemy tag/layer)
- [ ] ✅ NavMesh bakatua
- [ ] ✅ Kamera ondo posizionatuta
- [ ] ✅ Play ▶️ → W/A/S/D funtzionatzen du ⭐
- [ ] ✅ Scene template gorde (01_Idle_Practice)

---

## 🚀 Prest! Jarraitu Tutorial-ekin / Ready! Continue with Tutorial

Orain **prest** zaude tutorial-ak hasteko:

Now you are **ready** to start the tutorials:

👉 **Hurrengoa / Next**: [`PROGRESSIVE_LEARNING_GUIDE.md`](PROGRESSIVE_LEARNING_GUIDE.md)

---

## 🆘 Ohiko Arazoak / Common Issues

### Player edo Enemy ez dira ikusten / Player or Enemy not visible

**Soluzioa / Solution:**
- Egiaztatu Transform Position zuzena dela
- Egiaztatu Camera-k begiratzen diela
- Scene View-n ere ikusi behar dituzu

### NavMesh ez da ageri / NavMesh not showing

**Soluzioa / Solution:**
1. Ground GameObject → Inspector → **Static** ✅
2. `Window → AI → Navigation → Bake` → **Bake** button
3. Scene View → Gizmos enabled

### "Player" Tag ez dago aukeran / "Player" Tag not available

**Soluzioa / Solution:**
1. Inspector → Tag dropdown → **Add Tag...**
2. Klikatu `+` → Idatzi `Player` → **Save**
3. Itzuli GameObject-era → Tag dropdown → Aukeratu `Player`

### Rigidbody-ak pilatua biratzen du / Rigidbody rotates capsule

**Soluzioa / Solution:**
- Rigidbody component → **Constraints**
- Freeze Rotation: X ✅ Y ✅ Z ✅

---

## 📸 Argazki Erreferentzia / Visual Reference

### Scene-ren itxura izango luke / Scene should look like:

```
     [Camera]
        ↓
    ╔═══════════════════╗
    ║                   ║
    ║   🟢 Player       ║
    ║                   ║
    ║         🔴 Enemy  ║
    ║                   ║
    ╚═══════════════════╝
        (Ground - Urdina NavMesh-rekin)
```

---

**Setup Osoa Prest! / Complete Setup Ready!** 🎬✅

**Orain joan → PROGRESSIVE_LEARNING_GUIDE.md** 📚

