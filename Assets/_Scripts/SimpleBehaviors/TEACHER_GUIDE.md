# 👨‍🏫 Teacher's Guide - Irakaslearen Gida

## 🎯 Proiektu Pedagogiko Osoa / Complete Pedagogical Project

Proiektu honek **ikasketa progresibo** metodologia bat erabiltzen du Enemy AI bat Unity-n ikasteko.

This project uses a **progressive learning** methodology to teach Enemy AI in Unity.

---

## 📚 Egitura Pedagogikoa / Pedagogical Structure

### 🟢 FASE 1: Portaera Bakanak (Erraza) / Individual Behaviors (Easy)

**Helburua / Goal:**
Ikasleek portaera bakoitza **isolatuta** ulertzea, FSM konplexutasunik gabe.

Students understand each behavior **in isolation**, without FSM complexity.

**Scripts:**
1. `SimpleIdleBehavior.cs` (73 lerro)
   - Geldirik egotea
   - Aukerazko biraketa
   - Timer sistema

2. `SimplePatrolBehavior.cs` (115 lerro)
   - Patrol puntuen artean mugimendua
   - NavMeshAgent erabilera
   - Waypoint sistema

3. `SimpleChaseBehavior.cs` (85 lerro)
   - Target jarraitzea
   - Path update optimizazioa
   - Stop distance

4. `SimpleAttackBehavior.cs` (98 lerro)
   - Attack range
   - Cooldown sistema
   - Look-at target

**Guztira / Total:** ~371 lerro kode

**Abantailak / Advantages:**
- ✅ Erraza ulertzeko (bakoitza banaka)
- ✅ Test independentea
- ✅ Debug erraza
- ✅ Emaitzak berehalakoak
- ✅ Ikasleek konfiantza hartzen dute

---

### 🟡 FASE 2: Arazoen Aurkikuntza / Problem Discovery

**Helburua / Goal:**
Ikasleek **beraiek aurkitzea** zergatik FSM bat behar den.

Students **discover themselves** why an FSM is needed.

**Metodologia / Methodology:**

1. **Proba egin / Try this:**
   - Gehitu 2+ behavior script aldi berean enemy-ean
   - Play → Ikusi kaosa

2. **Arazoak identifikatu / Identify problems:**
   - ❌ Konfliktoa (geldi egon vs. mugitu)
   - ❌ Ez dago koordinaziorik
   - ❌ Ez dago trantsiziorik
   - ❌ NavMeshAgent ez daki zer egin

3. **Eztabaida / Discussion:**
   - Nola konpondu?
   - Zer den egoera bat?
   - Nola aldatu egoera batetik bestera?

**Abantailak / Advantages:**
- ✅ Ikasleek problem-solving gaitasuna garatzen
- ✅ FSM-aren balioa naturalki ulertzen
- ✅ "Aha!" momentua
- ✅ Motibazioa FSM ikasteko

---

### 🔴 FASE 3: FSM Soluzioa (Aurreratua) / FSM Solution (Advanced)

**Helburua / Goal:**
FSM bat **kode hutsez** inplementatzea, portaera guztiak antolatzeko.

Implement FSM with **pure code**, to organize all behaviors.

**Scripts:**
1. `EnemyState.cs` (64 lerro) - Base class
2. `EnemyStateMachine.cs` (38 lerro) - FSM manager
3. `IdleState.cs` (62 lerro) - Idle logic + animations
4. `PatrolState.cs` (78 lerro) - Patrol logic + animations
5. `ChaseState.cs` (86 lerro) - Chase logic + animations
6. `AttackState.cs` (88 lerro) - Attack logic + animations
7. `EnemyAI.cs` (182 lerro) - Main controller + animator

**Guztira / Total:** ~598 lerro kode

**Abantailak / Advantages:**
- ✅ Egoera bakarra aktibo
- ✅ Trantsizio arauak garbi
- ✅ Koordinazioa osoa
- ✅ Modular eta hedagarria
- ✅ Production-ready

---

## 📊 Konparaketa / Comparison

| Aspektua | Fase 1: Simple | Fase 3: FSM |
|----------|----------------|-------------|
| **Zailtasuna** | 🟢 Erraza | 🔴 Aurreratua |
| **Lerro Kode** | ~371 | ~598 |
| **Fitxategi Kopurua** | 4 | 7 |
| **Koordinazioa** | ❌ Ez | ✅ Bai |
| **Produktziorako** | ❌ Ez | ✅ Bai |
| **Ikasketarako** | ✅✅ Oso ona | ✅ Ona |

---

## 🗓️ Klase Planifikazioa / Class Planning

### Iraupena: 7-9 klase / Duration: 7-9 classes

#### **Klase 0: Scene Setup** (Oinarriak)

**Helburuak / Objectives:**
- Unity proiektua sortu
- Scene oinarrizkoa prestatu
- Tags, Layers, NavMesh konfiguratu

**Jarduerak / Activities:**
1. Jarraitu [`00_SCENE_SETUP.md`](00_SCENE_SETUP.md) ⭐
2. Unity Hub eta proiektu berria
3. Scene sortu: Ground, Player, Enemy
4. Tags eta Layers konfiguratu
5. NavMesh bake
6. Test play

**Etxerako lanak / Homework:**
- Ziurtatu scene setup osoa funtzionatzen duela
- Praktikatu player mugimendua (W/A/S/D)
- Irakurri hurrengo klaserako materiala

---

#### **Klase 1-2: Idle + Patrol** (Fase 1)

**Helburuak / Objectives:**
- Ulertu Idle portaera
- Ulertu Patrol portaera
- NavMeshAgent erabilera

**Jarduerak / Activities:**
1. Erakutsi `SimpleIdleBehavior` (live coding edo pre-built)
2. Ikasleek scene bat sortu eta probatu
3. Parametroak aldatu eta esperimentatu
4. Erakutsi `SimplePatrolBehavior`
5. Patrol puntuak sortu
6. NavMesh bake-atu
7. Ikasleek probatu

**Etxerako lanak / Homework:**
- Sortu 6 patrol point dituen enemy bat
- Idle duration eta patrol speed-a doitu
- Galderak erantzun (guide-an)

---

#### **Klase 3-4: Chase + Attack** (Fase 1)

**Helburuak / Objectives:**
- Ulertu Chase portaera
- Ulertu Attack portaera
- Cooldown sistema

**Jarduerak / Activities:**
1. Erakutsi `SimpleChaseBehavior`
2. Player sortu target moduan
3. Ikasleek mugitu player-a eta ikusi chase
4. Erakutsi `SimpleAttackBehavior`
5. Attack range eta cooldown azaldu
6. Ikasleek probatu

**Etxerako lanak / Homework:**
- Sortu 2 enemy mota ezberdin (speed aldatuz)
- Esperimentatu attack range eta cooldown-ekin
- Galderak erantzun

---

#### **Klase 5: Arazoak eta FSM Kontzeptua** (Fase 2)

**Helburuak / Objectives:**
- Aurkitu arazoak behaviors konbinatzerakoan
- Ulertu FSM kontzeptua
- FSM diagrama marraztu

**Jarduerak / Activities:**
1. **Ariketaz / Exercise:**
   - Gehitu 2+ behavior script aldi berean
   - Ikusi kaosa
   - Eztabaidatu: Zergatik gertatzen da hau?

2. **FSM Kontzeptua sartu / Introduce FSM:**
   - Arbelean FSM diagrama marraztu
   - Azaldu "egoera" kontzeptua
   - Azaldu "trantsizio" kontzeptua
   - Erakutsi FSM adibide errealak (jokoak, aplikazioak)

3. **Design Patterns:**
   - State Pattern azaldu
   - Beste pattern batzuk aipatu (Strategy, Observer)

**Etxerako lanak / Homework:**
- FSM diagrama bat marraztu (paper-ean)
- Irakurri `README_FSM_Tutorial.md` (1. zatia)
- Pentsatu: Zein joko ezagutzen duzu FSM erabiltzen duenik?

---

#### **Klase 6-7: FSM Inplementazioa** (Fase 3)

**Helburuak / Objectives:**
- FSM sistema bat sortu
- State pattern aplikatu
- Trantsizio logika inplementatu

**Jarduerak / Activities:**

**Klase 6:**
1. **Live Coding: EnemyState.cs**
   - Abstract base class
   - Enter, Update, Exit metodoak
   - Azaldu polymorphism

2. **Live Coding: EnemyStateMachine.cs**
   - CurrentState variable
   - Initialize() metodoa
   - ChangeState() metodoa

3. **Live Coding: IdleState.cs**
   - Lehenengo state konkretua
   - Heredatu EnemyState-tik
   - Inplementatu Enter, Update, Exit

**Klase 7:**
4. **Live Coding: PatrolState.cs, ChaseState.cs**
   - Ikasleek gehiago parte hartu
   - Pair programming teknika

5. **Live Coding: AttackState.cs**
   - Ikasleek soilik lagunduz

6. **Live Coding: EnemyAI.cs**
   - Main controller
   - States sortu Awake()-an
   - StateMachine initialize Start()-ean

**Etxerako lanak / Homework:**
- FSM sistema osoa konpilatu eta test egin
- Debug log-ak irakurri eta ulertu
- Parametroak aldatu eta efektua ikusi

---

#### **Klase 8: Animazioak eta Polish** (Bonusa)

**Helburuak / Objectives:**
- Animazioak FSM-rekin integratu
- KayKit Assets erabili
- Proiektua bukatu

**Jarduerak / Activities:**
1. `ASSET_SETUP_GUIDE.md` jarraitu
2. KayKit characters inportatu
3. Animator Controllers konfiguratu
4. Animation Events gehitu
5. Test eta polish

---

## 📋 Ebaluazio Irizpideak / Evaluation Criteria

### Fase 1: Portaera Bakanak (30%)
- [ ] Idle behavior inplementatu eta funtzionatzen du (5%)
- [ ] Patrol behavior inplementatu eta funtzionatzen du (10%)
- [ ] Chase behavior inplementatu eta funtzionatzen du (10%)
- [ ] Attack behavior inplementatu eta funtzionatzen du (5%)

### Fase 2: Analisia (20%)
- [ ] Identifikatu arazoak behaviors konbinatzerakoan (10%)
- [ ] FSM diagrama zuzena marraztu (10%)

### Fase 3: FSM Inplementazioa (50%)
- [ ] EnemyState base class zuzena (5%)
- [ ] EnemyStateMachine funtzionatzen du (10%)
- [ ] 4 state guztiak inplementatuta (20%)
- [ ] EnemyAI controller osoa (10%)
- [ ] Trantsizio guztiak funtzionatzen dute (5%)

**Bonusa (10%):**
- [ ] Animazioak integratuta (+5%)
- [ ] Egoera berri bat gehitu (adib. Flee) (+5%)

---

## 🎯 Ikasketa Helburuak / Learning Objectives

### Teknikoak / Technical:

Ikasleek ikasi behar dute / Students should learn:

1. **Unity Basics:**
   - ✅ NavMeshAgent erabilera
   - ✅ Component system
   - ✅ Transform manipulazioa
   - ✅ Gizmos eta Debug tools

2. **C# Programming:**
   - ✅ Classes eta Inheritance
   - ✅ Abstract classes
   - ✅ Polymorphism
   - ✅ Interface (optional)

3. **Design Patterns:**
   - ✅ State Pattern
   - ✅ Component Pattern (Unity)
   - ✅ Update Pattern

4. **Game AI:**
   - ✅ Finite State Machines
   - ✅ Pathfinding (NavMesh)
   - ✅ Detection systems
   - ✅ Behavior coordination

### Transbertsalak / Soft Skills:

1. **Problem Solving:**
   - Arazoak identifikatu
   - Soluzioak proposatu
   - Inplementatu eta test egin

2. **Critical Thinking:**
   - Zergatik FSM bat behar den ulertu
   - Design decisions ebaluatu
   - Trade-offs konparatu

3. **Debugging:**
   - Console logs irakurri
   - Gizmos erabili
   - Arazoak isolatu

---

## 📚 Baliabide Gehigarriak / Additional Resources

### Proiektu honetakoak / From this project:

1. **SimpleBehaviors/**
   - `SimpleIdleBehavior.cs`
   - `SimplePatrolBehavior.cs`
   - `SimpleChaseBehavior.cs`
   - `SimpleAttackBehavior.cs`
   - `PROGRESSIVE_LEARNING_GUIDE.md` ⭐

2. **FSM/**
   - `EnemyState.cs`
   - `EnemyStateMachine.cs`
   - State implementations (4)
   - `EnemyAI.cs`
   - `README_FSM_Tutorial.md`
   - `QUICK_START.md`
   - `COMPARISON.md`
   - `ASSET_SETUP_GUIDE.md`
   - `PROJECT_SUMMARY.md`

### Kanpokoak / External:

- **Unity Learn:** https://learn.unity.com/
- **State Pattern:** https://refactoring.guru/design-patterns/state
- **Game Programming Patterns:** https://gameprogrammingpatterns.com/
- **AI and Games (YouTube):** https://www.youtube.com/@AIandGames

---

## 💡 Aholkuak Irakasleentzat / Tips for Teachers

### 1. **Live Coding vs Pre-Built**

**Gomendatua / Recommended:**
- Fase 1: **Pre-built** scripts erabili (erraza azkar probatzeko)
- Fase 3: **Live coding** (ikasleek ikusten dute nola sortzen den)

**Arrazoiak / Reasons:**
- Fase 1-ean garrantzitsuena "zer egiten duen" ulertzea da, ez "nola programatu"
- Fase 3-an garrantzitsua da ikustea nola eraikitzen den FSM bat hutsetik

### 2. **Pair Programming**

Klase 6-7-an, pair programming erabili:
- Ikasle bat driver (idazten du)
- Bestea navigator (zuzentzen/gidatzen du)
- Aldatu rolak 15 minuturo

### 3. **Debug Sessions**

Dedikatuta denbora debugging-ari:
- Console logs interpretatu
- Gizmos erabili Scene View-an
- Breakpoints (optional, aurreratuak)

### 4. **Q&A Sessions**

Klase bakoitzaren amaieran 10-15 minutu Q&A:
- Ikasleek galderak egin
- Kontzeptuak argitu
- Zalantzak ebatzi

### 5. **Esperimentazioa Sustatu**

Animatu ikasleek parametroak aldatzera:
- "Zer gertatuko da speed = 10 jartzen badugu?"
- "Probatu attack cooldown = 0.1"
- "Sortu 10 patrol point"

### 6. **Real-World Connections**

Konektatu joko errealeetara:
- "Zelda-n guardiek hau egiten dute..."
- "GTA-n poliziak FSM bat erabiltzen dute..."
- "Minecraft-eko mobs-ek..."

---

## 🏆 Arrakasta Adierazleak / Success Indicators

### Fase 1 (Astea 1-2):
- ✅ Ikasle guztiek 4 behavior probatu dituzte
- ✅ % 80+ parametroak erabiltzeko gai dira
- ✅ Galderak erantzun dituzte

### Fase 2 (Astea 3):
- ✅ Ikasleek arazoak identifikatu dituzte
- ✅ FSM kontzeptua ulertu dute
- ✅ Diagrama bat marraztu dezakete

### Fase 3 (Astea 4-5):
- ✅ Ikasle guztiek FSM bat funtzionatzen dute
- ✅ % 70+ trantsizio guztiak inplementatuta
- ✅ Debug tools erabiltzen dakite

---

## 🎓 Amaiera / Conclusion

Metodologia honek ematen ditu:

This methodology provides:

✅ **Ikasketa progresibo** erraza → zaila  
✅ **Kontzeptu solidoak** praktika + teoria  
✅ **Motibazioa** emaitza azkarrak  
✅ **Problem-solving** gaitasuna  
✅ **Production-ready** skills  

**Arrakasta klaseetan! / Success in class!** 🎓👨‍🏫🚀

