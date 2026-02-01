# Cardgeon Scene Setup Guide

## Quick Setup Steps

### 1. Main Camera
1. Select the **Main Camera** in hierarchy
2. Add Component: **PixelPerfectScaler**
3. Set: `Target PPU = 64`, `Scale Factor = 3`
4. Ensure camera is **Orthographic**

### 2. Game Manager Object
1. Create Empty: **GameManager**
2. Add Components:
   - `GameManager`
   - `InputHandler`

### 3. Grid Manager Object
1. Create Empty: **GridManager** at position (0, 0, 0)
2. Add Components:
   - `GridManager`
   - `SlideController`
   - `TestSpawner`
3. Assign **Card prefab** to GridManager's `cardPrefab` field

### 4. Card Prefab Setup
1. Open `Assets/Prefabs/Card.prefab`
2. Add Component: **Card**
3. Assign **CardPlaceholder.png** to SpriteRenderer
4. Set Sprite import settings:
   - Pixels Per Unit: **64**
   - Filter Mode: **Point (no filter)**
   - Compression: **None**

### 5. UI Canvas (Optional for now)
1. Create: **Canvas** (Screen Space - Overlay)
2. Add Component: **GameUI**
3. Create 3 panel layout (Left/Center/Right)

## Testing
1. Enter **Play Mode**
2. Press **WASD** or **Arrow Keys** to slide cards
3. Check Console for debug logs
