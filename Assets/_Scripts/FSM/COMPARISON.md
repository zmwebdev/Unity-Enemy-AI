# Behavior Graph vs FSM Code - Konparazioa / Comparison

## 📊 Ikuspegi Orokorra / Overview

Proiektu honek **bi metodologia** erakusten ditu etsai AI bat sortzeko Unity-n:

This project demonstrates **two methodologies** to create enemy AI in Unity:

---

## 🎯 Bi Metodoak / Two Methods

### 1. **Behavior Graph** (Visual Scripting)

Unity 6-n sartutako **ikuskizko programazio sistema**.

Visual programming system introduced in Unity 6.

**✅ Abantailak / Advantages:**
- ⚡ Azkar prototipatzea / Fast prototyping
- 👁️ Bisualki erraz ulertzea / Visually easy to understand
- 🎨 Ez da kode ezagutza behar / No coding knowledge needed
- 🔄 Runtime-n editatu daiteke / Can edit at runtime

**❌ Desabantailak / Disadvantages:**
- 🔒 Kontrola mugatua / Limited control
- 🐛 Debug zaila izan daiteke / Debugging can be difficult
- 📦 Unity Behavior package behar / Requires Unity Behavior package
- 🏗️ Kod konplexua zaila da / Complex logic is hard

---

### 2. **Finite State Machine** (Pure Code)

**Kode hutsez** egindako FSM tradizionala.

Traditional FSM made with **pure code**.

**✅ Abantailak / Advantages:**
- 🎮 Kontrol osoa / Full control
- 🔧 Malgutasun handia / High flexibility
- 📚 Hezkuntza balioa / Educational value
- 🐛 Debug erraza (logs) / Easy debugging (logs)
- 💪 Produktziorako egokia / Suitable for production

**❌ Desabantailak / Disadvantages:**
- ⏱️ Denbora gehiago behar / Takes more time
- 💻 Kode ezagutza behar / Coding knowledge needed
- 📝 Kod gehiago idatzi / More code to write

---

## 🗂️ Fitxategi Egitura / File Structure

### Behavior Graph Implementation
```
Assets/
├── _Behaviors/
│   ├── Enemy Behavior Graph.behavior
│   ├── RangeDetectorAction.cs
│   ├── LineOfSightCheckCondition.cs
│   └── State.cs (enum)
└── _Scripts/
    └── HelperScripts/
        └── EnemyController.cs
```

### FSM Code Implementation
```
Assets/
└── _Scripts/
    └── FSM/
        ├── EnemyState.cs (base)
        ├── EnemyStateMachine.cs
        ├── IdleState.cs
        ├── PatrolState.cs
        ├── ChaseState.cs
        ├── AttackState.cs
        ├── EnemyAI.cs (main)
        ├── README_FSM_Tutorial.md
        └── QUICK_START.md
```

---

## 📖 Ikasleentzako Gomendio / Recommendation for Students

### Ikasketa Bidea / Learning Path:

1. **Lehenik** → **FSM Code** ikasi
   - FSM kontzeptua ulertu
   - State Pattern ikasi
   - Debugging teknikak

2. **Gero** → **Behavior Graph** ikasi
   - Bisual scripting-a erabiltzea
   - Workflow azkarragoa
   - Prototipo erraztasuna

### Zergatik horrela? / Why this way?

FSM kode bidez programatzea ematen dizu:
- 💡 **Oinarri teoriko** sendoa
- 🧠 **Ulertu** nola funtzionatzen duen azpian
- 🛠️ **Tools** behar dituzunean adaptatzen jakitea

Learning FSM through code gives you:
- 💡 Strong **theoretical foundation**
- 🧠 **Understand** how it works under the hood
- 🛠️ Know how to adapt when you need **custom tools**

---

## 🎓 Zer Ikasten Duzu / What You Learn

### FSM Code-rekin / With FSM Code:

1. **Design Patterns**
   - State Pattern
   - Inheritance
   - Polymorphism

2. **Clean Code**
   - SOLID principles
   - Code organization
   - Modular design

3. **Unity Components**
   - NavMeshAgent
   - Component interaction
   - Unity lifecycle (Awake, Start, Update)

4. **AI Concepts**
   - State machines
   - State transitions
   - Decision making

5. **Debugging Skills**
   - Console logging
   - Gizmos visualization
   - Scene debugging

---

### Behavior Graph-rekin / With Behavior Graph:

1. **Visual Scripting**
   - Node-based programming
   - Flow control
   - Visual debugging

2. **Unity Behavior System**
   - Blackboard variables
   - Actions & Conditions
   - Behavior trees

3. **Rapid Prototyping**
   - Quick iterations
   - Designer-friendly
   - Non-programmer collaboration

---

## 🏆 Noiz Erabili Bakoitza? / When to Use Each?

### Erabili **Behavior Graph** hau kasuan:

- 🎨 **Prototipoak** azkar egin behar dituzu
- 👥 **Taldean** lan egiten programazio ezagutza gutxirekin
- 🔄 **Erraz aldatzeko** portaerak
- 🎮 **Joko txikiak** edo game jams

### Erabili **FSM Code** hau kasuan:

- 🏢 **Produktzio** proiektu handiak
- 🎯 **Kontrol zehatza** behar duzu
- 🔧 **Custom** portaerak konplexuak
- 📚 **Ikasteko** AI kontzeptuak
- 💼 **Professional** garapenean

---

## 📈 Zailtasuna / Difficulty

```
Erraz ◄────────────────────────► Zaila
Easy                              Hard

[Behavior Graph]───────┐
                        │
         [FSM Code]─────┴──────────┐
                                    │
                  [Advanced AI]────┘
```

---

## 🚀 Hurrengo Pausuak / Next Steps

Bi metodoak ikasi ondoren:

After learning both methods:

1. **Konbinatu** → Use best of both worlds
2. **Behavior Trees** → More complex AI
3. **Utility AI** → Decision-making systems
4. **Machine Learning** → ML-Agents in Unity
5. **GOAP** → Goal-Oriented Action Planning

---

## 📚 Erreferentziak / References

### Books:
- "Programming Game AI by Example" - Mat Buckland
- "Game AI Pro" - Steve Rabin

### Online:
- Unity Learn: https://learn.unity.com/
- Game AI Pro: https://www.gameaipro.com/
- AI and Games (YouTube): https://www.youtube.com/@AIandGames

### Tutorials:
- Sunny Valley Studio: https://www.youtube.com/@SunnyValleyStudio
- Sebastian Lague: https://www.youtube.com/@SebastianLague

---

## 💬 Ondorioak / Conclusions

Bi metodoak baliotsak dira eta biek dute lekua joko garapenean.

Both methods are valuable and have their place in game development.

**Ikasleentzat** / **For students**:
- Hasi FSM Code-rekin oinarriak ikasteko
- Jarraitu Behavior Graph-rekin workflow azkarra ikasteko

**Profesionalentzat** / **For professionals**:
- Erabili egokiena proiektuaren beharren arabera
- Konbinatu bi metodoak behar izanez gero

---

**Gora Unity! Gora AI! 🎮🤖**

