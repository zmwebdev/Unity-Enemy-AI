# 📚 Progressive Learning Guide - Ikasketa Progresiboa

## ⚠️ GARRANTZITSUA - Hasi Hemen / IMPORTANT - Start Here

**Lehenengo aldiz?** Scene setup-a behar duzu!

**First time?** You need scene setup!

👉 **HASI LEHENIK / START FIRST**: [`00_SCENE_SETUP.md`](00_SCENE_SETUP.md) ⭐⭐⭐

Guide honek azaltzen du nola sortu:
- ✅ Unity proiektua
- ✅ Scene-a (zorua, player, enemy)
- ✅ Tags eta Layers
- ✅ NavMesh

**Setup osoa izaten baduzula bakarrik jarraitu hemen behean!**

**Only continue below if you already have complete setup!**

---

## 🎯 Helburu Pedagogikoa / Pedagogical Goal

Ikasleek **urratsez urrats** ikastea:

1. **FASE 0**: **Scene Setup** → Oinarriak prestatu ⭐
2. **FASE 1**: Portaera bakoitza **BANAKA** → Zer egiten duen ulertu
3. **FASE 2**: Portaerak **KONBINATZEKO** arazoak → Zergatik FSM behar den ulertu
4. **FASE 3**: **FSM** inplementatu → Nola antolatu portaerak

Students learn **step by step**:

0. **PHASE 0**: **Scene Setup** → Prepare basics ⭐
1. **PHASE 1**: Each behavior **ISOLATED** → Understand what it does
2. **PHASE 2**: Problems **COMBINING** behaviors → Understand why FSM is needed
3. **PHASE 3**: **FSM** implementation → How to organize behaviors

---

## 📖 FASE 1: Portaera Bakanak / Individual Behaviors

### ⚠️ Aurretiko Baldintza / Prerequisite:
**Scene Setup osoa izatea** → [`00_SCENE_SETUP.md`](00_SCENE_SETUP.md) ✅

**Complete Scene Setup** → [`00_SCENE_SETUP.md`](00_SCENE_SETUP.md) ✅

### Helburua / Goal:
Ikasleek portaera bakoitza **independenteki** ulertzea, FSM-rik gabe.

Students understand each behavior **independently**, without FSM.

---

### 1️⃣ IDLE Portaera / Idle Behavior

**Zer egiten du? / What does it do?**
- Etsaia **geldirik** dago
- (Aukerakoa) Pixka bat **biratzen** da ingurura begiratzeko
- Denbora bat pasa ondoren, berriz hasten da

**Praktika / Practice:**

1. Sortu **Scene berria**: `01_Idle_Practice`
2. Sortu **Enemy GameObject**
3. Gehitu `SimpleIdleBehavior` script
4. **Play** → Ikusi nola geratzen den geldirik

**Parametroak probatzeko / Parameters to try:**
- `Idle Duration`: 1s, 3s, 5s
- `Rotate While Idle`: true/false
- `Rotation Speed`: 10, 30, 60

**Ikasleek erantzuteko galderak / Questions for students:**
- ✏️ Zer gertatzen da idle duration-a aldatzen badugu?
- ✏️ Zergatik da erabilgarria biraketa?
- ✏️ Munduko zer joko mota erabiltzen du idle portaera?

---

### 2️⃣ PATROL Portaera / Patrol Behavior

**Zer egiten du? / What does it do?**
- Etsaia **patrol puntuen artean** mugitzen da
- Waypoint bakoitzean **iristean**, pixka bat **itxarotzen** du
- Gero **hurrengo** waypoint-era joaten da
- Bukaeran, **lehenengo**-ra itzultzen da (loop)

**Praktika / Practice:**

1. Sortu **Scene berria**: `02_Patrol_Practice`
2. Sortu **Enemy GameObject** + `NavMeshAgent`
3. Sortu **4 Patrol Points** (Empty GameObjects)
   - PatrolPoint1: (0, 0, 0)
   - PatrolPoint2: (10, 0, 0)
   - PatrolPoint3: (10, 0, 10)
   - PatrolPoint4: (0, 0, 10)
4. Gehitu `SimplePatrolBehavior` script
5. **Bake NavMesh** (`Window → AI → Navigation → Bake`)
6. **Play** → Ikusi nola patruilatzen duen

**Parametroak probatzeko / Parameters to try:**
- `Patrol Speed`: 1, 2, 4
- `Wait Time At Waypoint`: 0s, 1s, 3s
- `Patrol Points`: 3 puntuak, 6 puntuak, 8 puntuak

**Ikasleek erantzuteko galderak / Questions for students:**
- ✏️ Zer gertatzen da patrol points array hutsa baldin badago?
- ✏️ Zergatik da erabilgarria itxaron waypoint-etan?
- ✏️ Nola sortuko zenuke random patrol sistema bat?

---

### 3️⃣ CHASE Portaera / Chase Behavior

**Zer egiten du? / What does it do?**
- Etsaia **target bat jarraitzen** du (jokalaria)
- Etengabe **path-a eguneratzen** du target mugitzen denean
- **Stop distance**-ra iristean, gelditzen da (attack-erako prest)

**Praktika / Practice:**

1. Sortu **Scene berria**: `03_Chase_Practice`
2. Sortu **Enemy GameObject** + `NavMeshAgent`
3. Sortu **Player GameObject** (Cube + Player tag)
4. Gehitu `SimpleChaseBehavior` script enemy-ri
5. **Inspector-ean**: Assign `Target To Chase` → Player
6. **Bake NavMesh**
7. **Play** → Mugitu Player (W/A/S/D) → Ikusi enemy jarraitzen duela

**Parametroak probatzeko / Parameters to try:**
- `Chase Speed`: 3, 4, 6 (player-a baino azkarragoa?)
- `Stop Distance`: 1, 2, 5
- `Update Path Interval`: 0.1s, 0.5s, 1s

**Ikasleek erantzuteko galderak / Questions for students:**
- ✏️ Zer gertatzen da chase speed player speed baino motelago baldin bada?
- ✏️ Zergatik path-a maiztasun jakin batekin eguneratu (ez frame bakoitzean)?
- ✏️ Nola gehituko zenuke "galdu target-a" logika?

---

### 4️⃣ ATTACK Portaera / Attack Behavior

**Zer egiten du? / What does it do?**
- Etsaia **target-a erasotzen** du
- Soilik erasotzen du target **range barruan** baldin badago
- **Cooldown** sistema dauka erasoen artean
- **Target-era begiratzen** du erasotzen duenean

**Praktika / Practice:**

1. Sortu **Scene berria**: `04_Attack_Practice`
2. Sortu **Enemy GameObject**
3. Sortu **Player GameObject** (Cube + Player tag)
4. Gehitu `SimpleAttackBehavior` script enemy-ri
5. **Inspector-ean**: Assign `Target To Attack` → Player
6. **Play** → Mugitu Player hurbil (attack range barruan) → Ikusi attacks console-an

**Parametroak probatzeko / Parameters to try:**
- `Attack Range`: 1, 2.5, 5
- `Attack Cooldown`: 0.5s, 1.5s, 3s
- `Attack Damage`: 5, 10, 20

**Ikasleek erantzuteko galderak / Questions for students:**
- ✏️ Zer gertatzen da attack cooldown oso txikia (0.1s) baldin bada?
- ✏️ Zergatik da cooldown garrantzitsua joko-n?
- ✏️ Nola gehituko zenuke animazio bat attack-ekin sinkronizatuta?

---

## 🤔 FASE 2: Arazoak - Zergatik FSM? / Problems - Why FSM?

### Arazoa / Problem:

Orain **4 script banaka** ditugu:
- `SimpleIdleBehavior.cs`
- `SimplePatrolBehavior.cs`
- `SimpleChaseBehavior.cs`
- `SimpleAttackBehavior.cs`

**Baina... / But...**

❌ **Ezin dituzu 4-ak aldi berean aktibo izan!**

Zergatik ez? / Why not?

1. **Konfliktoa**: Idle-k dio "geldi egon", Patrol-ek dio "mugitu patrol puntuen artean"
2. **Ez dago koordinaziorik**: Noiz aldatu portaera batetik bestera?
3. **Ez dago trantsiziorik**: Nola joan Idle-tik Patrol-era? Patrol-tik Chase-ra?

### Ariketak Ikasleentzat / Exercise for Students:

**Proba hau egin / Try this:**

1. Sortu Enemy bat
2. Gehitu `SimpleIdleBehavior` + `SimplePatrolBehavior` aldi berean
3. **Play** → **Zer gertatzen da?**

**Erantzuna / Answer:**
- ❌ Kaosa! Enemy-ak gelditu nahi du (Idle) eta mugitu nahi du (Patrol) aldi berean
- NavMeshAgent ez daki zer egin
- Portaerak ez daude koordinatuta

### Irtenbidea / Solution:

**🎯 FINITE STATE MACHINE (FSM)**

FSM-ak ematen dizkigu:
1. ✅ **Egoera bakarra** aldi berean aktibo
2. ✅ **Trantsizio arauak** egoeren artean
3. ✅ **Koordinazioa** portaera guztien artean

---

## 🔄 FASE 3: FSM Inplementazioa / FSM Implementation

### 3.1 - FSM Kontzeptua Ulertu / Understand FSM Concept

**FSM Diagrama / FSM Diagram:**

```
    ┌─────────┐
    │  IDLE   │ ◄─── Hasiera / Start
    └────┬────┘
         │ (after 3s)
         ▼
    ┌─────────┐
    │ PATROL  │
    └────┬────┘
         │ (player detected)
         ▼
    ┌─────────┐
    │  CHASE  │
    └────┬────┘
         │ (close enough)
         ▼
    ┌─────────┐
    │ ATTACK  │
    └────┬────┘
         │ (player escapes)
         ▼
    (back to IDLE or CHASE)
```

**Arauak / Rules:**
- Egoera **bakarra** aktibo aldi berean
- Egoerak **aldatzen** dira baldintza jakin batzuekin
- Egoera bakoitzak bere **portaera** du

### 3.2 - Simple Script-etatik FSM-ra / From Simple Scripts to FSM

**Nola egin? / How to do it?**

#### Lehenago / Before (Simple Scripts):

```csharp
// 4 script banaka, guztiak aktibo
SimpleIdleBehavior.cs      ← enabled
SimplePatrolBehavior.cs    ← enabled
SimpleChaseBehavior.cs     ← enabled
SimpleAttackBehavior.cs    ← enabled
```
❌ **Kaosa!**

#### Orain / Now (FSM):

```csharp
// FSM kudeatzailea erabakitzen du zein aktibo
if (currentState == State.Idle)
{
    // Execute idle logic
}
else if (currentState == State.Patrol)
{
    // Execute patrol logic
}
// ... etc
```
✅ **Koordinatua!**

### 3.3 - FSM Inplementatzea / Implementing FSM

**Orain joan / Now go to:**

📖 [`README_FSM_Tutorial.md`](README_FSM_Tutorial.md)

Bertan ikasten da:
- Nola sortu FSM sistema
- Nola antolatu portaerak egoera moduan
- Nola kudeatu trantsizioak

---

## 📊 Ikasketa Fluxu Osoa / Complete Learning Flow

```
┌─────────────────────────────────────────────────────┐
│  FASE 1: BANAKA IKASI / LEARN INDIVIDUALLY         │
├─────────────────────────────────────────────────────┤
│  01_Idle_Practice      → Idle ulertu               │
│  02_Patrol_Practice    → Patrol ulertu             │
│  03_Chase_Practice     → Chase ulertu              │
│  04_Attack_Practice    → Attack ulertu             │
└─────────────────────────────────────────────────────┘
                      │
                      ▼
┌─────────────────────────────────────────────────────┐
│  FASE 2: ARAZOAK / PROBLEMS                         │
├─────────────────────────────────────────────────────┤
│  ❌ 4 script aktibo aldi berean                    │
│  ❌ Konfliktoa eta kaosa                           │
│  ❌ Ez dago koordinaziorik                         │
│  ❓ Nola antolatu?                                 │
└─────────────────────────────────────────────────────┘
                      │
                      ▼
┌─────────────────────────────────────────────────────┐
│  FASE 3: FSM SOLUZIOA / FSM SOLUTION                │
├─────────────────────────────────────────────────────┤
│  ✅ Egoera bakarra aktibo                          │
│  ✅ Trantsizio arauak                              │
│  ✅ Portaeren koordinazioa                         │
│  📖 README_FSM_Tutorial.md                         │
└─────────────────────────────────────────────────────┘
```

---

## 🎓 Irakasleentzako Gida / Guide for Teachers

### Klase 1: Idle + Patrol
- Erakutsi `SimpleIdleBehavior`
- Erakutsi `SimplePatrolBehavior`
- Ikasleek praktikatu scene-etan
- Galderak erantzun

### Klase 2: Chase + Attack
- Erakutsi `SimpleChaseBehavior`
- Erakutsi `SimpleAttackBehavior`
- Ikasleek praktikatu
- Galderak erantzun

### Klase 3: Arazoak eta FSM Kontzeptua
- Erakutsi arazoa: 4 script aldi berean
- Azaldu FSM kontzeptua
- Marraztu diagrama arbelean
- Egoera vs Portaera bereizketa

### Klase 4-5: FSM Inplementazioa
- Erakutsi FSM code
- Live coding: EnemyState base class
- Live coding: EnemyStateMachine
- Live coding: State bat (adib. IdleState)

### Klase 6: FSM Osoa
- Bukatu FSM sistema osoa
- Test egin
- Debug teknikak erakutsi
- Ikasleek esperimentatu

---

## ✅ Checklist Ikasleentzat / Checklist for Students

### Fase 1: ✅ Portaera Bakanak
- [ ] `SimpleIdleBehavior` ulertu eta probatu
- [ ] `SimplePatrolBehavior` ulertu eta probatu
- [ ] `SimpleChaseBehavior` ulertu eta probatu
- [ ] `SimpleAttackBehavior` ulertu eta probatu
- [ ] Galdera guztiak erantzun

### Fase 2: ✅ Arazoak Identifikatu
- [ ] Probatu 2+ scripts aldi berean
- [ ] Ikusi arazoak
- [ ] Ulertu zergatik FSM behar den

### Fase 3: ✅ FSM Ikasi
- [ ] FSM kontzeptua ulertu
- [ ] FSM diagrama marraztu
- [ ] FSM code irakurri
- [ ] FSM implementatu
- [ ] Test eta debug

---

## 🚀 Hurrengo Pausuak / Next Steps

Fase 3 bukatu ondoren / After completing Phase 3:

1. **Animazioak** → `ASSET_SETUP_GUIDE.md`
2. **Health System** → Osasun sistema
3. **UI** → Health bars, score
4. **Polish** → Sounds, particles, juice

---

## 📚 Erreferentziak / References

- **Simple Behaviors**: `Assets/_Scripts/SimpleBehaviors/`
- **FSM System**: `Assets/_Scripts/FSM/`
- **FSM Tutorial**: `README_FSM_Tutorial.md`
- **Comparison**: `COMPARISON.md`

---

**Ikasketa Progresibo Ona! / Good Progressive Learning!** 🎓📚🚀

