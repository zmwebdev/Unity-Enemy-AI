# Unity-Enemy-AI

How to create Enemy AI in Unity 6 https://www.youtube.com/watch?v=VWxgTeCtDAs 

Sunny Valley Studio: https://www.youtube.com/@SunnyValleyStudio

---

## 🎓 Pedagogical Approach - Ikasketa Metodoa

This project uses a **progressive learning** approach:

### 📚 Three Learning Phases / Hiru Ikasketa Fase:

#### **PHASE 0**: Scene Setup (Prerequisites) ⚪
Set up the basic Unity scene with player, enemy, and NavMesh.

👉 **🎬 START HERE FIRST**: [`00_SCENE_SETUP.md`](Assets/_Scripts/SimpleBehaviors/00_SCENE_SETUP.md) ⭐⭐⭐

#### **PHASE 1**: Individual Behaviors (Simple) 🟢
Learn each behavior **separately** to understand what each one does.

- [`SimpleIdleBehavior.cs`](Assets/_Scripts/SimpleBehaviors/SimpleIdleBehavior.cs)
- [`SimplePatrolBehavior.cs`](Assets/_Scripts/SimpleBehaviors/SimplePatrolBehavior.cs)
- [`SimpleChaseBehavior.cs`](Assets/_Scripts/SimpleBehaviors/SimpleChaseBehavior.cs)
- [`SimpleAttackBehavior.cs`](Assets/_Scripts/SimpleBehaviors/SimpleAttackBehavior.cs)

👉 **Then continue**: [`PROGRESSIVE_LEARNING_GUIDE.md`](Assets/_Scripts/SimpleBehaviors/PROGRESSIVE_LEARNING_GUIDE.md)

#### **PHASE 2**: Understanding Problems 🟡
Discover why combining behaviors is problematic without organization.

#### **PHASE 3**: Finite State Machine (Advanced) 🔴
Learn how FSM organizes and coordinates all behaviors.

- Full FSM implementation in [`Assets/_Scripts/FSM/`](Assets/_Scripts/FSM/)

---

## 📚 Two Approaches to Enemy AI

This project contains **two implementations** of the same Enemy AI system:

### 1. **Behavior Graph** (Visual Scripting)
Unity's visual scripting system for creating AI behaviors without code.

### 2. **Finite State Machine** (Pure Code)
Traditional code-based FSM implementation for educational purposes.

**📖 Documentation:**
- **🟢 START HERE (Students)**: [`PROGRESSIVE_LEARNING_GUIDE.md`](Assets/_Scripts/SimpleBehaviors/PROGRESSIVE_LEARNING_GUIDE.md)
- **Tutorial**: [`Assets/_Scripts/FSM/README_FSM_Tutorial.md`](Assets/_Scripts/FSM/README_FSM_Tutorial.md)
- **Quick Start**: [`Assets/_Scripts/FSM/QUICK_START.md`](Assets/_Scripts/FSM/QUICK_START.md)
- **Asset Setup (KayKit)**: [`Assets/_Scripts/FSM/ASSET_SETUP_GUIDE.md`](Assets/_Scripts/FSM/ASSET_SETUP_GUIDE.md) 🎨
- **Comparison**: [`Assets/_Scripts/FSM/COMPARISON.md`](Assets/_Scripts/FSM/COMPARISON.md)
- **Project Summary**: [`Assets/_Scripts/FSM/PROJECT_SUMMARY.md`](Assets/_Scripts/FSM/PROJECT_SUMMARY.md)

---

## 🎨 KayKit Adventurers Integration

This project supports **KayKit Adventurers** asset pack for characters with animations:

🔗 Download: https://kaylousberg.itch.io/kaykit-adventurers

📖 Setup Guide: [`ASSET_SETUP_GUIDE.md`](Assets/_Scripts/FSM/ASSET_SETUP_GUIDE.md)

---

## Behavior Graph

![Behavior Graph](Documentation/behavior-graph.png)

Finite State Machine:

![Finite State Machine](Documentation/behavio-graph-Finite_State_Machine.png)
<img src="Documentation/behavior-graph-1.png" alt="OnStart Hasieratzea" width="35%" />
<img src="Documentation/state-selection.png" alt="Enumeration" width="25%" /></td>
