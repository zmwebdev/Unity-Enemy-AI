# 🐛 Player Movement Troubleshooting Guide

## ⚠️ Player ez da mugitzen / Player doesn't move

Hau egiaztatu pausoz pauso / Check this step by step:

---

## ✅ 1. Input System Package

### Egiaztatu instalatuta dagoela / Check it's installed:

1. `Window → Package Manager`
2. Bilatu: `Input System`
3. **Installed** agertzen da? ✅

### Active Input Handling egiaztatu / Check Active Input Handling:

1. `Edit → Project Settings → Player`
2. **Other Settings** sekzioa
3. **Active Input Handling**: 
   - ✅ `Input System Package (New)` edo
   - ✅ `Both`

**Ez bada zuzena:** Aldatu eta Unity berrabiarazi.

---

## ✅ 2. Input Actions Asset

### Egiaztatu asset-a existitzen dela / Check asset exists:

`Assets/` → Bilatu `*.inputactions` fitxategia

#### Ez badago, sortu / If it doesn't exist, create it:

1. **Assets/** karpetan: Eskuineko klik
2. `Create → Input Actions`
3. Izena: `PlayerInputActions`
4. **Bi klik** asset-ean (editatzeko)

#### Konfiguratu / Configure:

1. **Action Maps**: `Player` (default)
2. **Actions** → Klikatu `+`
   - Name: `Move`
   - Action Type: `Value`
   - Control Type: `Vector2`
3. **Bindings** → `Move` selected → `+` → `Add 2D Vector Composite`
   - Up: `W` (Keyboard)
   - Down: `S` (Keyboard)
   - Left: `A` (Keyboard)
   - Right: `D` (Keyboard)
4. **Save Asset** (goian)
5. **Generate C# Class**:
   - Inspector-ean → ✅ `Generate C# Class`
   - Klikatu **Apply**
   - ⏳ Itxaron script sortu arte

---

## ✅ 3. Player GameObject Setup

### Hierarchy-n Player GameObject aukeratu / Select Player GameObject in Hierarchy

### A. Rigidbody Component

**Inspector** → Egiaztatu / Check:

```
Rigidbody
├─ Mass: 1
├─ Drag: 0
├─ Angular Drag: 0.05
├─ ✅ Use Gravity
├─ ❌ Is Kinematic (EZ aktibatu!)
└─ Constraints:
   └─ Freeze Rotation: X✅ Y✅ Z✅
```

**⚠️ GARRANTZITSUA:** `Is Kinematic` = ❌ **DESAKTIBATU** behar da!

**Kinematic enabled baldin badago, ez da mugituko!**

---

### B. Player Input Component

**Inspector** → Egiaztatu / Check:

```
Player Input
├─ Actions: [PlayerInputActions asset assigned] ✅
├─ Default Map: Player
├─ Behavior: Invoke Unity Events
└─ (Beste guztiak default)
```

**Ez badago Player Input component-a:**

1. `Add Component` → Bilatu: `Player Input`
2. **Actions** field → Drag `PlayerInputActions` asset
3. **Default Map**: Aukeratu `Player`

---

### C. SimplePlayerMovement Script

**Inspector** → Egiaztatu / Check:

```
Simple Player Movement (Script)
├─ Move Speed: 5
├─ Rotation Speed: 10
└─ Show Debug Info: ❌ (edo ✅ debug-erako)
```

**Ez badago script-a:**

1. `Add Component` → Bilatu: `Simple Player Movement`
2. Parametroak ezarri

---

## ✅ 4. Console Errors

### Kontsola ireki / Open Console:

`Window → General → Console`

### Erroreak badaude? / Are there errors?

#### ❌ "PlayerInputActions does not exist in the current context"

**Soluzioa / Solution:**
1. PlayerInputActions asset → Inspector
2. ✅ `Generate C# Class` checkbox
3. Klikatu **Apply**
4. Itxaron Unity compile egin arte

#### ❌ "Rigidbody component not found"

**Soluzioa / Solution:**
1. Player GameObject → Inspector
2. `Add Component` → `Rigidbody`

#### ❌ "The current input handling mode is set to 'Input Manager (Old)'"

**Soluzioa / Solution:**
1. `Edit → Project Settings → Player`
2. Active Input Handling → `Input System Package (New)`
3. Unity berrabiarazi

---

## ✅ 5. Play Mode Test

### Test pausoak / Test steps:

1. **Gorde** Scene (`Ctrl+S`)
2. **Play** ▶️ button sakatu
3. **Game View** tab selected
4. **Sakatu W/A/S/D** tekla
5. **Console** egiaztatu log-ak ikusteko

### Debug Mode aktibatu / Activate Debug Mode:

1. **Player GameObject** selected
2. **Inspector** → `Simple Player Movement`
3. ✅ `Show Debug Info` checkbox
4. **Play** ▶️
5. Sakatu **W** → **Console**-an agertuko da:
   ```
   SimplePlayerMovement initialized. Use W/A/S/D to move.
   Move Input: X=0.00, Y=1.00
   ```

### Scene View-an ikusi / See in Scene View:

1. **Play mode**-an
2. **Scene** tab selected
3. Sakatu **W/A/S/D**
4. **Gizmos lerro berdea** agertuko da (mugimendua erakusten)

---

## ✅ 6. Common Issues / Arazo Ohikoak

### Issue 1: Player "sinkatu" egiten da lurrera / Player "sinks" into ground

**Arrazoia / Reason:** Ground-ean collider falta edo posizio okerra

**Soluzioa / Solution:**
1. **Ground** GameObject → Inspector
2. Egiaztatu `Collider` (Mesh Collider edo Box Collider)
3. Player position: Y >= 1 (zorua Y=0 baldin bada)

---

### Issue 2: Player mugitzen da baina ez da biratzen / Player moves but doesn't rotate

**Arrazoia / Reason:** Rigidbody Freeze Rotation

**Soluzioa / Solution:**
1. Egiaztatu Freeze Rotation X, Y, Z ✅
2. Hau NORMAL da! Biraketa script-ak kudeatzen du

---

### Issue 3: Player oso azkar mugitzen da kontrolik gabe / Player moves too fast uncontrollably

**Arrazoia / Reason:** Rigidbody Is Kinematic = ❌ falta edo speed altuegia

**Soluzioa / Solution:**
1. Egiaztatu `Is Kinematic` = ❌ (desaktibatu)
2. `Move Speed` = 5 (ez 50!)
3. `Drag` = 0 (ez negatibo)

---

### Issue 4: Input-ak ez dira detektatzen / Inputs not detected

**Arrazoia / Reason:** Player Input component falta edo Input Actions ez assigned

**Soluzioa / Solution:**
1. Player GameObject → Inspector
2. `Add Component` → `Player Input`
3. **Actions** field → Drag `PlayerInputActions` asset
4. Egiaztatu **Default Map** = `Player`

---

### Issue 5: "OnMove" ez da deitzen / "OnMove" not called

**Arrazoia / Reason:** Method izena ez dator bat action izenarekin

**Soluzioa / Solution:**
1. Input Actions asset ireki
2. Action izena **"Move"** dela egiaztatu (M maiuskulaz!)
3. Script-ean: `public void OnMove(InputValue value)` (M maiuskulaz!)

**⚠️ Method name-ak bat etorri behar du action name-arekin!**

---

## 🎯 Quick Fix Checklist

Egiaztatu lerro bakoitza / Check each line:

- [ ] ✅ Input System package installed
- [ ] ✅ Active Input Handling = Input System Package (New)
- [ ] ✅ PlayerInputActions asset exists
- [ ] ✅ PlayerInputActions → Move action configured (WASD)
- [ ] ✅ PlayerInputActions → Generate C# Class ✅ + Applied
- [ ] ✅ Player GameObject → Rigidbody component
- [ ] ✅ Rigidbody → Is Kinematic = ❌ (DEACTIVATED!)
- [ ] ✅ Rigidbody → Freeze Rotation X, Y, Z ✅
- [ ] ✅ Player GameObject → Player Input component
- [ ] ✅ Player Input → Actions = PlayerInputActions assigned
- [ ] ✅ Player GameObject → SimplePlayerMovement script
- [ ] ✅ No errors in Console
- [ ] ✅ Play → Press W/A/S/D → Player moves ✅

---

## 🆘 Oraindik ez da funtzionatzen? / Still not working?

### Test honetan / Try this test:

1. **Sortu Player GameObject berria / Create new Player GameObject:**
   - Hierarchy → Create → 3D Object → Capsule
   - Izena: `TestPlayer`
   - Position: (0, 1, 0)

2. **Gehitu components / Add components:**
   - `Add Component` → `Rigidbody`
     - Is Kinematic = ❌
     - Freeze Rotation X, Y, Z = ✅
   - `Add Component` → `Player Input`
     - Actions = PlayerInputActions
   - `Add Component` → `Simple Player Movement`

3. **Play** ▶️ → Test W/A/S/D

**Funtzionatzen badu:** Jatorrizko Player-ean konfigurazio bat gaizki dago.

**Ez badu funtzionatzen:** Input System arazoa edo script arazoa.

---

## 📧 Laguntza Eskatu / Ask for Help

Arazoa konpondu ezin baduzu / If you can't fix the issue:

1. **Console screenshot** bidali (erroreekin)
2. **Player Inspector screenshot** bidali
3. **Player Input component screenshot** bidali
4. Esan zein Unity bertsioa erabiltzen duzu

---

**Zorte on! / Good luck!** 🎮🐛🔧

