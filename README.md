# Adventure Game

## Overview

Adventure Game is a console-based dungeon exploration game developed incrementally using Object-Oriented Programming principles in C# and .NET.

The player explores a dungeon, collects items, uses tools, avoids hazards, defeats enemies, unlocks passages, opens containers, and ultimately recovers the Treasure to achieve victory.

## Features

- Room-to-room navigation
- Inventory management
- Item pickup and drop
- Lamps and lighting system
- Grue encounters in darkness
- Locked doors and keys
- Interactive levers
- Goblin guards
- Weapons and combat
- Healing potions
- Treasure chest mechanics
- Victory condition
- Automated unit tests

## Object-Oriented Concepts Demonstrated

### Encapsulation
Game state is protected within classes such as:

- Player
- Room
- Door
- Lamp
- Goblin
- TreasureChest

### Inheritance

The Item class serves as a base class for specialized items:

- Lamp
- Weapon
- Potion

### Interfaces

The project uses interfaces to generalize behavior:

- ICommand
- IInteractable
- IOpenable

### Polymorphism

Commands, items, interactables, and openable objects share common interfaces while providing specialized behavior through overridden methods.

## Project Structure

```
AdventureGame/
│
├── src/
│   └── AdventureGame/
│
├── tests/
│   └── AdventureGame.Tests/
│
├── RTM.md
└── README.md
```

## Requirements

- .NET 10 SDK
- Git

## Clone Repository

```bash
git clone https://github.com/Roddiel/AdventureGame.git
cd AdventureGame
```

## Restore Dependencies

```bash
dotnet restore
```

## Build

```bash
dotnet build
```

## Run Unit Tests

```bash
dotnet test
```

## Run the Game

```bash
dotnet run --project src/AdventureGame
```

## Example Commands

```text
LOOK
GO EAST
TAKE LAMP
USE LAMP
OPEN IRON DOOR
INTERACT LEVER
INVENTORY
QUIT
```

## Development Process

This project was developed incrementally by following lessons 1–10 of the Adventure Game capstone. New features were added in small steps while maintaining passing unit tests to ensure software quality and prevent regressions.

## Author
- Roddiel M. De Jesus,
- Interamerican Univeristy of Puerto Rico, Bayamon
- COMP2400 OBJECT ORIENTED PROGRAMMING
- Prof. Henry F. Bruckman Vargas
