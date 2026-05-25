# 🎮 Tower Defense - Complete Game

A complete 2D Tower Defense game built with Unity. Defend against waves of enemies by strategically placing towers!

## 🎯 Game Features

### Core Gameplay
- **5 Progressive Waves** - Increasingly difficult enemy combinations
- **3 Tower Types** - Each with unique stats and abilities
- **3 Enemy Types** - Normal, Tank (strong), and Fast (weak but speedy)
- **Economy System** - Earn money by defeating enemies, spend on towers
- **Health/Damage System** - Manage resources to survive

### Tower Types
| Tower | Cost | Damage | Range | Cooldown | Special |
|-------|------|--------|-------|----------|----------|
| Basic | $100 | 10 | 5 | 1.0s | Balanced |
| Rapid Fire | $150 | 5 | 4 | 0.3s | High attack speed |
| Slow | $200 | 3 | 6 | 1.5s | Slows enemies 50% |

### Enemy Types
| Enemy | HP | Speed | Reward | Special |
|-------|-----|-------|--------|----------|
| Normal | 30 | 3 | $50 | Balanced |
| Tank | 60 | 1.5 | $150 | Tanky |
| Fast | 15 | 5 | $75 | Quick |

### Wave Progression
- **Wave 1:** 5 normal enemies
- **Wave 2:** 8 normal enemies
- **Wave 3:** 12 mixed (70% normal, 30% fast)
- **Wave 4:** 15 mixed (50% normal, 25% fast, 25% tank)
- **Wave 5:** 20 mixed (40% normal, 30% fast, 30% tank)

## 🎮 Controls

### Gameplay
- **Click tower button** to select tower type
- **Click on map** to place tower (green = valid, red = invalid)
- **ESC** to cancel placement

### Camera
- **WASD / Arrow Keys** to pan camera
- **Mouse Scroll** to zoom in/out

### Game Speed
- **1 key** - 0.5x speed (slow)
- **2 key** - 1x speed (normal)
- **3 key** - 2x speed (fast)

## 🏆 Objectives

1. **Win Condition** - Survive and complete all 5 waves
2. **Lose Condition** - Health reaches 0
3. **Goal** - Defeat all enemies while managing resources

## 📁 Project Structure

```
Assets/Scripts/
├── Core/                 # Game state and management
│   └── GameManager.cs
├── Towers/              # Tower systems and types
│   ├── Tower.cs
│   ├── BasicTower.cs
│   ├── RapidFireTower.cs
│   ├── SlowTower.cs
│   └── TowerPlacement.cs
├── Combat/              # Projectile and damage
│   ├── Projectile.cs
│   └── SlowProjectile.cs
├── Enemies/             # Enemy types and AI
│   ├── Enemy.cs
│   ├── TankEnemy.cs
│   └── FastEnemy.cs
├── Waves/               # Wave progression
│   └── WaveManager.cs
├── UI/                  # User interface
│   ├── GameUIManager.cs
│   └── TowerUIManager.cs
└── Utilities/           # Helper systems
    ├── Waypoint.cs
    ├── SpawnPoint.cs
    └── CameraController.cs
```

## 🚀 Getting Started

1. **Open the project** in Unity 6000.3 or later
2. **Open the Game scene**
3. **Create prefabs** for towers, enemies, projectiles
4. **Set up the map** with 6 waypoints
5. **Configure UI Canvas** with buttons and displays
6. **Press Play** to test the game

## 📋 Setup Instructions

See `SETUP_GUIDE.md` for detailed configuration steps.

## 📖 Architecture

### Event-Driven Design
- GameManager handles all state changes
- Systems subscribe to events
- Decoupled and scalable

### Object-Oriented Approach
- Tower base class with specialized subclasses
- Enemy base class with variant types
- Projectile system with extensions

## 🔧 Extensibility

Easy to add:
- **New tower types** - Extend Tower class
- **New enemy types** - Extend Enemy class
- **New projectile effects** - Extend Projectile class
- **Status effects** - Add methods to Enemy class

See `DEVELOPMENT_GUIDE.md` for detailed examples.

## 📝 Documentation

- **README.md** - Game overview (this file)
- **SETUP_GUIDE.md** - Step-by-step setup instructions
- **DEVELOPMENT_GUIDE.md** - Architecture and extension points
- **CHANGELOG.md** - Complete feature history

## 📜 License

MIT License - Free to use and modify for educational purposes.

## 🎓 Learning Resources

This project demonstrates:
- Unity 2D gameplay
- Event-driven architecture
- Object pooling
- State management
- UI implementation
- Wave/progression systems

---

**Status:** ✅ Complete and Ready to Submit  
**Version:** 1.1  
**Last Updated:** May 2026
