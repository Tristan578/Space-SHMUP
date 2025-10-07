# Space SHMUP

A vertical-scrolling space shooter built in Unity featuring dynamic enemy waves, multi-phase boss battles, and a strategic weapon progression system. Players defend against increasingly difficult enemy formations while managing shields, collecting power-ups, and mastering advanced combat mechanics like barrel rolls and shield sacrifices.

## Overview

Space SHMUP is a classic shoot-em-up with modern design sensibilities. The game challenges players through six progressively difficult levels, culminating in a multi-phase boss encounter. Each level introduces new enemy types and tactical challenges, requiring players to balance offense and defense while managing a persistent weapon inventory system.

## Game Objectives

The primary goal is to survive and complete all six levels by destroying enemy spacecraft. Each level has specific victory conditions:

- **Standard Levels (1-5)**: Eliminate a target number of enemies while surviving incoming threats
- **Boss Level (6)**: Defeat the boss enemy and clear all remaining hostile forces

Secondary objectives provide bonus rewards for skilled play, such as completing levels without taking damage, achieving high scores, or performing a certain number of barrel roll kills.

## Core Systems

### Level Progression System
Manages level flow, enemy spawning patterns, and victory conditions. Each level is configured through ScriptableObject assets that define enemy composition percentages, spawn rates, difficulty multipliers, and power-up drop chances. The system tracks kills, handles level transitions, and awards time-based completion bonuses.

### Weapon Inventory System
A persistent weapon management system that allows players to collect, store, and switch between five weapon types. Weapons persist between levels and can be leveled up by collecting duplicates. The system uses a visual UI to show locked/unlocked states and current weapon selection.

### Shield System
The player ship has a four-level shield that provides protection against collisions and enemy fire. Shields rotate continuously around the ship and change color based on remaining strength. When depleted, the player is destroyed. The shield system integrates with the barrel roll mechanic for temporary invulnerability.

### Enemy AI and Movement
Five distinct enemy types, each with unique movement patterns:
- **Enemy_0**: Straight vertical descent
- **Enemy_1**: Sine wave horizontal oscillation
- **Enemy_2**: Side-entry with curved trajectory
- **Enemy_3**: Bezier curve swooping attacks
- **Enemy_4**: Boss with multi-phase behavior, orbital shields, and special attacks

### Boss Combat System
The final boss features a three-phase combat system that adapts based on remaining health and shield status. Boss mechanics include:
- Phase-based speed increases and attack pattern changes
- Orbital Enemy_0 shields that rotate around the boss
- Sweeping laser attacks with charge warnings
- Mine dropping hazards with expanding blast radius
- Shield release attack that converts orbital shields into homing projectiles

### Power-Up System
Enemies drop power-ups at configurable rates. Available power-ups include:
- Weapon upgrades (Blaster, Spread, Phaser, Missile, Laser)
- Shield restoration
- Special abilities (Screen Clear, Rapid Fire, Double Score)

Each power-up type has distinct visual indicators and strategic value.

### Formation Spawning
Enemies can spawn in coordinated formations starting from level 3, creating tactical challenges that require positioning and timing. Formation types include V-shapes, horizontal lines, diagonal waves, and box patterns.

### Score and Combo System
Players earn points for destroying enemies, with bonus multipliers for barrel roll kills and consecutive destructions. The scoring system integrates with level objectives and side challenges.

## Features and Functionality

### Barrel Roll Mechanic
Players can perform defensive barrel roll maneuvers by double-tapping a movement direction within a two-second window. During the roll:
- Player is invincible (if enabled in settings)
- Movement speed increases threefold
- Time slows to 30% speed if enemies are nearby
- Regular enemies are destroyed on contact
- Boss enemies cannot be damaged but also don't harm the player

The mechanic has a 1.5-second cooldown to prevent exploitation.

### Shield Sacrifice
Players can sacrifice one shield level (minimum two required) to fire a ring of 16 projectiles in all directions. This creates a powerful defensive/offensive tool for clearing surrounding enemies or dealing burst damage to bosses. The mechanic is balanced by its shield cost, making it a strategic decision rather than a spam ability.

### Weapon Diversity
Five weapon types offer distinct tactical advantages:

**Blaster**: Reliable single-shot weapon with balanced damage and fire rate. Always available as the default weapon.

**Spread**: Fires three projectiles in a cone pattern, effective against clustered enemies but lower single-target damage.

**Phaser**: Rapid-fire weapon that cycles between 1, 3, 5, and 7 shot patterns as fire is held, creating a rhythm-based gameplay element.

**Missile**: Homing projectiles that track the nearest enemy for two targeting attempts before flying straight. Excellent for difficult-to-hit enemies.

**Laser**: Continuous beam weapon that passes through enemies, dealing damage over time to all targets in its path. Limited by a heat management system requiring cooldown periods.

### Visual Feedback Systems
- Shield color changes (gray to green) indicate remaining protection
- Weapon icons show active selection and availability
- Enemy spawn indicators warn players of incoming threats
- Explosion effects scale based on enemy size
- Hit reactions provide clear damage feedback
- UI elements pulse and animate to draw attention to important information

### Audio Design
Complete audio system with:
- Distinct weapon firing sounds for each type
- Shield activation, hit, and destruction audio
- Enemy explosion effects
- Boss-specific attack sounds (laser charge, mine placement)
- Dynamic music that changes per level
- Game over and victory themes

### Difficulty Scaling
Levels progressively increase difficulty through:
- Enemy health and speed multipliers
- Decreased power-up drop rates
- More complex enemy compositions
- Introduction of advanced enemy types
- Tighter time limits and score requirements

## Player Controls

**Movement**: WASD or Arrow Keys
**Fire Weapon**: Spacebar (hold for continuous fire)
**Weapon Selection**: Number Keys 1-5
**Shield Sacrifice**: Number Key 6
**Barrel Roll**: Double-tap Left/Right movement key
**Pause**: Escape

Controls are responsive and designed for precision, with physics-based projectile movement and smooth ship rotation based on input direction.

## Technology Stack

**Engine**: Unity 6.1
**Language**: C# 12
**Render Pipeline**: Universal Render Pipeline (URP)
**Physics**: Unity Physics with custom collision detection
**Architecture Patterns**:
- Singleton pattern for manager classes
- Component-based design for modular behavior
- ScriptableObject pattern for data-driven configuration
- Event system for UI updates
- Object pooling for projectiles (via anchor system)

**Key Technical Features**:
- Bounds checking system for screen-relative positioning
- Custom Bezier curve implementation for enemy movement
- Coroutine-based timing for attacks and level flow
- Reflection-based barrel roll invulnerability checks
- Material instancing for efficient color changes
- Time.unscaledTime for barrel roll timing independent of slow-motion
- FindObjectsByType for Unity 6 compatibility

**Performance Optimizations**:
- Pre-allocated Bezier calculation buffers
- Non-bouncing physics materials
- Efficient enemy cleanup on level completion
- Minimal garbage allocation in update loops

## Project Structure

The codebase is organized with clear separation of concerns:

**Core Gameplay**: Enemy, Hero, Main, Weapon, Projectile scripts
**Boss Systems**: Enemy_4, BossLaser, BossMine, BossOrbitalShields
**UI Systems**: LevelCompleteUI, GameOverUI, WeaponInventoryUI
**Managers**: LevelManager, ScoreManager, BuffManager, MusicManager
**Utilities**: Utils, BoundsCheck, Explosion, SpawnIndicator
**Data**: LevelData ScriptableObjects for configuration

All scripts include tooltips for Inspector fields and XML documentation for public methods, making the codebase accessible for learning and modification.

## Development Notes

This project was developed as part of the UNO MS - IT Innovation program, building upon foundational Unity coursework. The implementation demonstrates practical application of game design patterns, physics systems, and user interface development within a complete game loop.

Original art and model assets provided by Peter Burroughs. Enhanced with custom systems for level progression, weapon management, boss encounters, and advanced player mechanics.
