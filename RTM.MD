# GDD Requirement Traceability Matrix

Evidence points to the source file that implements each requirement and to the test that checks it.
All tests are in `tests/AdventureGame.Tests`. Status "Done" means the code exists and an automated test passes.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | Done | `Room.cs`, `Program.cs` (dungeon built in `Main`); `RoomTests.cs` | 8 rooms: Entrance, Gallery, Archive, Storage, Pantry, Workshop, Inner Hall. |
| AGB-FR-002 | Done | `Program.ShowRoom`, `LookCommand.cs`; `GrueCommandTests.cs` | Shows description, exits, items, doors, mechanisms, creatures and container. |
| AGB-FR-003 | Done | `Player.TryMove`, `GoCommand.cs`, `Door.cs`; `PlayerTests.cs`, `DoorTests.cs` | A closed door blocks movement until opened. |
| AGB-FR-004 | Done | `Player.TryMove`; `PlayerTests.cs` (`TryMove_MissingExitPreservesLocation`, `TryMove_UnsupportedDirectionPreservesLocation`) | Player stays in the room and gets a message. |
| AGB-FR-005 | Done | `Room.IsLit`, `Program.HasLight`, `Program.ShowRoom`; `LampTests.cs` | Dark room prints "It is dark..." unless a lamp is on in the room or carried. |
| AGB-FR-006 | Done | `Program.Main` (Grue check), `ICommand.DescribeInterruptedAttempt`; `GrueCommandTests.cs` | Safe exceptions: lamp reactivation and the entry exit. QUIT is handled before the check. |
| AGB-FR-007 | Done | `Lamp.cs`; `LampTests.cs`, `ItemUseTests.cs` | Toggle keeps its state through TAKE and DROP. |
| AGB-FR-008 | Done | `Room.PlaceItem`, `Room.Items`; `ItemTests.cs` | |
| AGB-FR-009 | Done | `Player.TryTake`, `TakeCommand.cs`; `TakeTests.cs` | |
| AGB-FR-010 | Done | `Player.Inventory`, `InventoryCommand.cs`; `TakeTests.cs` | |
| AGB-FR-011 | Done | `Player.TryDrop`, `DropCommand.cs`; `TakeTests.cs` | |
| AGB-FR-012 | Done | `UseCommand.cs`, `Item.TryUse`; `ItemUseTests.cs` | |
| AGB-FR-013 | Done | `Item.TryUse` (virtual), `Lamp.cs`, `Potion.cs`, `Weapon.cs`, `UseCommand.TryParseArguments`; `ItemUseTests.cs` | Each item overrides `TryUse`. Lamp and Potion reject a target. |
| AGB-FR-014 | Done | `Door.cs`, `TreasureChest.cs`, `Program.cs`; `DoorTests.cs`, `GrueCommandTests.WoodenDoor_...` | Iron Door starts locked, Wooden Door starts closed and unlocked, chest starts locked. |
| AGB-FR-015 | Done | `Door.TryOpen`, `TreasureChest.TryOpen`; `DoorTests.cs`, `TreasureChestTests.cs` | The key is checked by object reference and is not consumed. |
| AGB-FR-016 | Done | `IOpenable.cs`, `OpenCommand.cs`; `DoorTests.cs`, `TreasureChestTests.cs` | Opening an open object only reports "already open". |
| AGB-FR-017 | Done | `Lever.cs`, `IInteractable.cs`, `InteractCommand.cs`; `LeverTests.cs`, `InteractableTests.cs` | Repeating the pull does nothing. |
| AGB-FR-018 | Done | `Room.Goblins`, `Room.PlaceGoblin`; `GoblinTests.cs` | |
| AGB-FR-019 | Done | Grue in `Program.Main`, `Goblin.cs`; `GoblinTests.cs`, `GrueCommandTests.cs` | |
| AGB-FR-020 | Done | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`, `Room.RemoveGoblin`; `GoblinTests.cs`, `ItemUseTests.cs` | First attempt wounds, second defeats. A defeated Goblin is removed. |
| AGB-FR-021 | Done | `TreasureChest.cs`, `Program.cs`; `TreasureChestTests.cs` | |
| AGB-FR-022 | Done | `TreasureChest.TryOpen`; `TreasureChestTests.cs`, `GrueCommandTests.Treasure_...` | The treasure is not in the room until the chest is opened. |
| AGB-FR-023 | Done | `Program.Main` (`player.Carries(treasure)`); `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory` | |
| AGB-FR-024 | Done | `Player.Defeat`, `Player.IsDefeated`, `Program.Main`; `GoblinTests.cs`, `GrueCommandTests.cs` | Grue and Goblin both end the game through `IsDefeated`. |
| AGB-FR-025 | Done | `Program.Main` (QUIT before the Grue check); `GrueCommandTests.cs` | |
| AGB-RULE-001 | Done | `Room.PlaceItem` rejects duplicates; `Player` moves items between lists; `TakeTests.cs` | Unique placement is done by the world setup in `Main`. |
| AGB-RULE-002 | Done | `Player.TryTake`, `Player.TryDrop`; `TakeTests.cs` | |
| AGB-RULE-003 | Done | Objects keep their own state (`Door`, `Lever`, `Goblin` list, `Lamp`); `GrueCommandTests.cs` | |
| AGB-RULE-004 | Done | `Item.TryUse` default, `Room.FindOpenable`, `Room.FindInteractable`; `ItemUseTests.cs`, `TreasureChestTests.cs` | |
| AGB-RULE-005 | Done | `IOpenable` (Door, TreasureChest), `IInteractable` (Lever), `Item.TryUse` overrides; `InteractableTests.cs`, `TreasureChestTests.cs` | |
| AGB-NFR-001 | Done | `Program.Main` loop | |
| AGB-NFR-002 | Done | Every command prints a result in `Execute` or `Program.Main` | |
| AGB-NFR-003 | Done | `Program.NormalizeInput`, `ICommand.HasValidArguments`; `InputTests.cs`, `GrueCommandTests.cs` | |
| AGB-NFR-004 | Done | `README.MD` (demo scripts) | Runs in `dotnet run` with the command lists in the README. |
| AGB-NFR-005 | Done | `README.MD` | |
| AGB-NFR-006 | Done | `ICommand.DescribeInterruptedAttempt` in each command class; `GrueCommandTests.cs` | One message per verb. |
| BONUS (MAP) | Done | `MapCommand.cs`; `MapCommandTests.cs`, `GrueCommandTests.Map_...` | Draws visited rooms. A dark room shows as "Dark Room". |
