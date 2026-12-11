# Adventure Game

A text-based dungeon game written in C# (.NET 10) for the COMP2400 capstone. The player explores rooms, uses a lamp, keys, a lever, a potion and a weapon, and tries to get the treasure.

## Requirements

- .NET SDK 10.0 or later
- Git

## Clone, build, test and run

```cmd
git clone "https://github.com/<your-username>/AdventureGame.git"
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

No extra deployment step is needed. `dotnet run` starts the game in the console.

## Commands

`GO <direction>`, `LOOK`, `TAKE <item>`, `DROP <item>`, `USE <item> [ON <target>]`, `OPEN <object>`, `INTERACT <object>`, `INVENTORY`, `MAP`, `QUIT`.
Commands are not case sensitive. Directions are `NORTH`, `SOUTH`, `EAST` and `WEST`.

## Dungeon layout

```
[Archive] (dark)
    |
[Entrance]--[Gallery]==Iron Door==[Storage]--Wooden Door--[Pantry]
                                      |  (lever)
                                  [Workshop]--(Goblin)--[Inner Hall]
```

## Winning route (copy and paste, one command per line)

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
TAKE TREASURE
```

You can run it in one go with:

```cmd
dotnet run --project src/AdventureGame < route.txt
```

## Other runs for the demo

- Grue defeat: `GO EAST`, `GO NORTH`, `GO WEST`
- Goblin defeat: follow the winning route up to `GO NORTH` (Workshop), then `GO EAST` twice
- Unlocked closed door: after `OPEN IRON DOOR` and `GO EAST`, use `OPEN WOODEN DOOR` then `GO EAST`
- Map (bonus): `MAP` at any time in a lit room

## Project structure

- `src/AdventureGame`: game source code
- `tests/AdventureGame.Tests`: xUnit tests
- `RTM.MD`: GDD requirement traceability matrix

## Git history

Each lesson has one commit named `Lesson NN: Implemented and Verified`. The last commits add the Wooden Door, the `MAP` command and the documentation.
