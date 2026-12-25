---
title: Refactor Ownership Map
type: research
domains:
  - architecture
  - project-structure
status: current
authority: evidence
updated: 2026-12-25
source_commit: 188c55f2
tags:
  - research/package
---

# Refactor Ownership Map

Owner module of every production type today, its file size, and which other modules use it. Work product W0-f of [[Work/Review/Clean Architecture Refactor Waves]].

- Source: `Logs/DependencyCheck/types.csv`, written by every `DependencyDirectionTests` run from compiled IL. IL replaces the planned Graphify and Serena pass because it sees every type reference; inlined constants, `nameof` and prefab or scene references are not in it.
- Rebuild from a fresh `types.csv` instead of editing by hand. "No code user" does not mean dead: Unity, prefabs or Editor code may use the type.

## Most Used Types

| Type | Module | Used by types |
|---|---|---:|
| `BaseUi` | Ui/Base | 37 |
| `ItemId` | Gameplay/Equipment | 34 |
| `IEntity` | Gameplay/Entities | 30 |
| `Entity` | Gameplay/Entities | 29 |
| `EntityType` | Gameplay/Entities | 28 |
| `IEntityLocator` | Gameplay/Entities | 23 |
| `IUiService` | Ui/Base | 22 |
| `HealthStats` | Gameplay/Combat | 22 |
| `InventoryEntryId` | Gameplay/Equipment | 21 |
| `IUiRoute` | Ui/Navigation | 19 |
| `SceneType` | Platform/Scenes | 18 |
| `UiController` | Ui/Base | 16 |
| `IInputService` | Platform/Input | 16 |
| `EquipmentSlotId` | Gameplay/Equipment | 16 |
| `Character` | Gameplay/Character | 16 |

## Composition

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `CoreScope` | `Services/VContainer/CoreScope.cs` | 67 | no code user |
| `EntityRegistrationExt` | `Entities/BaseEntity/EntityRegistrationExt.cs` | 18 | own module only |
| `CharacterFactory` | `Entities/Character/CharacterFactory.cs` | 60 | Flow 1 |
| `EnemyFactory` | `Entities/Enemy/EnemyFactory.cs` | 81 | Gameplay/Enemy 1 |
| `VContainerExt` | `Utilities/Extensions/VContainerExt.cs` | 49 | own module only |
| `BaseFactory` | `Services/Factory/BaseFactory.cs` | 23 | own module only |
| `LoadingScope` | `Services/VContainer/LoadingScope.cs` | 20 | no code user |
| `MainMenuScope` | `Services/VContainer/MainMenuScope.cs` | 18 | no code user |
| `ProjectScope` | `Services/VContainer/ProjectScope.cs` | 75 | no code user |
| `UiFactory` | `Services/Ui/UiFactory.cs` | 61 | Ui/Base 1 |
| `CharacterScopeInstaller` | `Services/VContainer/CharacterScopeInstaller.cs` | 124 | own module only |
| `EnemyDespawnHandler` | `Services/VContainer/EnemyDespawnHandler.cs` | 19 | own module only |
| `EnemyScopeInstaller` | `Services/VContainer/EnemyScopeInstaller.cs` | 78 | own module only |
| `EntityLifetimeScope` | `Services/VContainer/EntityLifetimeScope.cs` | 22 | own module only |
| `SharedSceneScope` | `Services/VContainer/SharedSceneScope.cs` | 49 | no code user |

## Core

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ITimer` | `Utilities/Timer/ITimer.cs` | 13 | Gameplay/Character 1, Gameplay/Combat 2, Gameplay/Movement 1 |
| `Timer` | `Utilities/Timer/Timer.cs` | 54 | own module only |
| `TimerFactory` | `Utilities/Timer/TimerFactory.cs` | 15 | Gameplay/Character 1, Gameplay/Combat 2, Gameplay/Movement 1 |
| `CanvasGroupExt` | `Utilities/Extensions/CanvasGroupExt.cs` | 14 | Ui/Base 1, Ui/Inventory 1, Ui/Settings 1 |
| `Vector2Ext` | `Utilities/Extensions/Vector2Ext.cs` | 14 | Gameplay/Character 1 |
| `IKeyValue<,>` | `Utilities/EditorSerialization/Dictionary/IKeyValue.cs` | 8 | own module only |
| `KeyValue<,>` | `Utilities/EditorSerialization/Dictionary/KeyValue.cs` | 23 | Gameplay/Enemy 1, Ui/Cheats 1 |
| `Data` | `Model/Data.cs` | 9 | Gameplay/Character 2, Gameplay/Combat 2, Gameplay/Equipment 5, Gameplay/Movement 1, Gameplay/World 1, Platform/Layer 1, Platform/Scenes 1 |
| `Model` | `Model/Model.cs` | 7 | Gameplay/Animation 1, Gameplay/Combat 2, Gameplay/Movement 1, Platform/Scenes 1 |
| `SerializedDictionary<,>` | `Utilities/EditorSerialization/Dictionary/SerializedDictionary.cs` | 18 | Gameplay/Enemy 1, Platform/Assets 1, Platform/Layer 1, Platform/Scenes 1 |
| `IObserver<>` | `Services/IObserver.cs` | 7 | Gameplay/Character 1, Platform/Audio 3 |
| `IUniqueIdGenerator` | `Services/IdGeneration/IUniqueIdGenerator.cs` | 7 | Composition 2, Gameplay/Equipment 1, Gameplay/World 3 |
| `UniqueIdGenerator` | `Services/IdGeneration/UniqueIdGenerator.cs` | 12 | Composition 1 |
| `UnityDictionaryFactory` | `Utilities/EditorSerialization/Dictionary/UnityDictionaryFactory.cs` | 20 | own module only |

## Flow

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IMainMenuOrchestrator` | `Orchestrators/MainMenu/IMainMenuOrchestrator.cs` | 9 | Ui/MainMenu 1 |
| `MainMenuOrchestrator` | `Orchestrators/MainMenu/MainMenuOrchestrator.cs` | 49 | Composition 1 |
| `CombatState` | `Orchestrators/Core/CombatState.cs` | 8 | Gameplay/Character 1, Platform/Audio 1 |
| `CombatStateNotifier` | `Orchestrators/Core/CombatStateNotifier.cs` | 66 | Composition 1 |
| `CoreGameOrchestrator` | `Orchestrators/Core/CoreGameOrchestrator.cs` | 220 | Composition 1 |
| `GameOrchestrator` | `Orchestrators/Game/GameOrchestrator.cs` | 40 | Composition 1 |
| `GameState` | `Orchestrators/Core/GameState.cs` | 13 | Gameplay/Character 2, Gameplay/Enemy 2, Ui/Cheats 1, Ui/Grace 1, Ui/PauseNavigation 1, Ui/PlayerHud 1 |
| `ICombatStateNotifier` | `Orchestrators/Core/ICombatStateNotifier.cs` | 11 | Composition 1, Gameplay/Character 1, Gameplay/Enemy 1, Platform/Audio 1 |
| `ICombatStateObserver` | `Orchestrators/Core/ICombatStateObserver.cs` | 7 | Platform/Audio 1 |
| `ICoreGameOrchestrator` | `Orchestrators/Core/CoreGameOrchestrator.cs` | 220 | Gameplay/Character 1, Gameplay/World 1, Ui/PauseNavigation 1, Ui/System 1 |
| `IGameOrchestrator` | `Orchestrators/Game/IGameOrchestrator.cs` | 15 | Gameplay/World 1 |
| `IGameStateNotifier` | `Orchestrators/Core/IGameStateNotifier.cs` | 12 | Gameplay/Character 2, Gameplay/Enemy 2, Ui/Cheats 1, Ui/Grace 1, Ui/PlayerHud 1 |
| `IGameStateObserver` | `Orchestrators/Core/IGameStateObserver.cs` | 7 | Gameplay/Character 1, Gameplay/Enemy 2, Ui/Cheats 1, Ui/Grace 1, Ui/PlayerHud 1 |

## Gameplay/Animation

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `AnimatorStateMachine` | `Components/Animations/AnimatorStateMachine.cs` | 84 | own module only |
| `AnimatorStateMachineDto` | `Components/Animations/AnimatorStateMachineDto.cs` | 13 | Gameplay/Character 1, Gameplay/Combat 1, Gameplay/Equipment 1 |
| `AnimatorStateMachineReceiver` | `Components/Animations/AnimatorStateMachineReceiver.cs` | 100 | own module only |
| `IAnimatorStateMachineReceiver` | `Components/Animations/IAnimatorStateMachineReceiver.cs` | 13 | own module only |
| `IObserver<>` | `Components/Animations/IObserver.cs` | 7 | own module only |
| `StateMachineName` | `Components/Animations/StateMachineName.cs` | 34 | Gameplay/Character 1, Gameplay/Combat 2, Gameplay/Equipment 1 |
| `StateMachineState` | `Components/Animations/StateMachineState.cs` | 11 | Gameplay/Character 1, Gameplay/Combat 1, Gameplay/Equipment 1 |
| `AnimatorComponent` | `Components/Animator/AnimatorComponent.cs` | 581 | Composition 1, Gameplay/Character 1, Gameplay/Combat 2, Gameplay/Equipment 1, Gameplay/World 1, Platform/PreviewRender 2 |
| `AnimatorModel` | `Components/Animator/AnimatorModel.cs` | 9 | Composition 1 |
| `AnimatorRootMotionRelay` | `Components/Animator/AnimatorRootMotionRelay.cs` | 111 | own module only |
| `CharacterAnimatorParameters` | `Components/Animator/CharacterAnimatorParameters.cs` | 97 | own module only |

## Gameplay/Character

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `Character` | `Entities/Character/Character.cs` | 1065 | Composition 2, Flow 1, Gameplay/Animation 2, Gameplay/Entities 1, Gameplay/World 2, Ui/Equipment 2, Ui/Inventory 2, Ui/LevelUp 1, Ui/Status 1 |
| `CharacterActorTick` | `Entities/Character/CharacterActorTick.cs` | 62 | Composition 1 |
| `CharacterArrival` | `Entities/Character/CharacterArrival.cs` | 8 | Flow 1 |
| `CharacterAttributeStats` | `Entities/Character/CharacterAttributeStats.cs` | 38 | Ui/Equipment 2, Ui/Inventory 4, Ui/LevelUp 1, Ui/Status 2 |
| `CharacterData` | `Entities/Character/CharacterData.cs` | 15 | Composition 1 |
| `CharacterHealthData` | `Entities/Character/CharacterHealthData.cs` | 35 | Composition 1 |
| `CharacterAudioComponent` | `Components/Audio/CharacterAudioComponent.cs` | 120 | Composition 1, Gameplay/Combat 1 |
| `CharacterAudioData` | `Components/Audio/CharacterAudioData.cs` | 20 | Composition 1 |
| `GracePhase` | `Entities/Character/GracePhase.cs` | 11 | own module only |
| `PlayerInputReader` | `Entities/Character/Input/PlayerInputReader.cs` | 95 | Composition 1 |
| `MovementLockReason` | `Entities/Character/MovementLockReason.cs` | 7 | own module only |
| `PlayerController` | `Entities/Character/PlayerController.cs` | 68 | Composition 1 |
| `CharacterAction` | `Entities/Character/Runtime/CharacterAction.cs` | 43 | Gameplay/Combat 1, Gameplay/Equipment 1, Gameplay/World 1 |
| `CharacterActionCoordinator` | `Entities/Character/Runtime/CharacterActionCoordinator.cs` | 162 | Composition 1 |
| `CharacterActionExecution` | `Entities/Character/Runtime/CharacterActionExecution.cs` | 17 | own module only |
| `CharacterActionStateMachine` | `Entities/Character/Runtime/CharacterActionStateMachine.cs` | 246 | Composition 1 |
| `CharacterInput` | `Entities/Character/Runtime/CharacterInput.cs` | 29 | Gameplay/World 1 |
| `CharacterInputFrame` | `Entities/Character/Runtime/CharacterInputFrame.cs` | 55 | own module only |
| `CharacterProgressionRules` | `Entities/Character/Runtime/CharacterProgressionRules.cs` | 44 | Ui/LevelUp 1 |
| `CharacterStaminaPolicy` | `Entities/Character/Runtime/CharacterStaminaPolicy.cs` | 38 | Gameplay/Combat 1 |
| `ICharacterActionExecutor` | `Entities/Character/Runtime/ICharacterActionExecutor.cs` | 8 | own module only |
| `SpeedMultiplierKey` | `Entities/Character/SpeedMultiplierKey.cs` | 11 | Gameplay/Movement 1 |
| `CharacterActionId` | `Entities/Character/Runtime/CharacterActionId.cs` | 14 | Gameplay/Combat 4, Gameplay/Enemy 3, Gameplay/Entities 1, Gameplay/World 1 |
| `IPlayerSession` | `Services/PlayerSession/IPlayerSession.cs` | 10 | own module only |
| `PlayerSessionCoordinator` | `Services/PlayerSession/PlayerSessionCoordinator.cs` | 186 | Composition 1 |
| `PlayerSessionInput` | `Services/PlayerSession/PlayerSessionInput.cs` | 54 | own module only |
| `PlayerSessionSnapshot` | `Services/PlayerSession/PlayerSessionSnapshot.cs` | 29 | own module only |

## Gameplay/Combat

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `AttackComponent` | `Components/Attack/AttackComponent.cs` | 230 | Composition 1, Gameplay/Character 1 |
| `AttackExecutionContext` | `Components/Attack/AttackComponent.cs` | 230 | own module only |
| `AttackResolution` | `Components/Attack/AttackComponent.cs` | 230 | Gameplay/Character 1 |
| `AttackType` | `Components/Attack/AttackType.cs` | 14 | Gameplay/Animation 2, Gameplay/Character 1 |
| `DamageRequest` | `Components/Health/DamageRequest.cs` | 14 | Gameplay/Entities 4, Gameplay/World 1, Ui/Cheats 1 |
| `DamageResult` | `Components/Health/DamageResult.cs` | 14 | Gameplay/Character 1, Gameplay/Enemy 1, Gameplay/Entities 3, Gameplay/World 1, Ui/Cheats 1 |
| `HealthComponent` | `Components/Health/HealthComponent.cs` | 302 | Composition 2, Gameplay/Character 3 |
| `HealthData` | `Components/Health/HealthData.cs` | 70 | Composition 2, Gameplay/Character 1, Gameplay/Enemy 1 |
| `HealthModel` | `Components/Health/HealthModel.cs` | 74 | Composition 2, Gameplay/Character 2, Gameplay/Enemy 2, Ui/LevelUp 1, Ui/PlayerHud 1, Ui/Status 1 |
| `HealthStatUpdate` | `Components/Health/HealthStatUpdate.cs` | 26 | own module only |
| `HealthStats` | `Components/Health/HealthStats.cs` | 24 | Gameplay/Character 3, Gameplay/Enemy 1, Gameplay/Entities 4, Gameplay/World 2, Ui/Cheats 1, Ui/LevelUp 1, Ui/PlayerHud 2, Ui/Status 2 |
| `IHealthComponent` | `Components/Health/IHealthComponent.cs` | 28 | Gameplay/Enemy 1, Gameplay/Entities 4, Gameplay/World 1 |
| `IHealthData` | `Components/Health/HealthData.cs` | 70 | Composition 1, Gameplay/Character 1 |
| `TargetLockAnchorType` | `Components/Targeting/TargetLockAnchorType.cs` | 10 | own module only |
| `TargetLockComponent` | `Components/Targeting/TargetLockComponent.cs` | 29 | Composition 2, Gameplay/Entities 1 |
| `CharacterActionDefinition` | `Entities/Combat/CharacterActionDefinition.cs` | 65 | Gameplay/Enemy 4 |
| `CharacterActionHitDefinition` | `Entities/Combat/CharacterActionHitDefinition.cs` | 43 | Gameplay/Enemy 1 |
| `CombatDefenseComponent` | `Entities/Combat/CombatDefenseComponent.cs` | 143 | Composition 2, Gameplay/Character 1, Gameplay/Enemy 2, Gameplay/Entities 2, Ui/LevelUp 1, Ui/Status 1 |
| `CombatDefenseData` | `Entities/Combat/CombatDefenseData.cs` | 35 | Composition 2 |
| `CombatDefenseModel` | `Entities/Combat/CombatDefenseModel.cs` | 211 | Composition 2 |
| `CriticalAttackController` | `Entities/Combat/CriticalAttackController.cs` | 248 | Composition 1, Gameplay/Character 1 |
| `CriticalDamageStateBehaviour` | `Entities/Combat/CriticalDamageStateBehaviour.cs` | 54 | no code user |
| `HitDirection` | `Entities/Combat/HitDirection.cs` | 10 | Gameplay/Animation 1, Gameplay/Enemy 1, Gameplay/Entities 1 |
| `ImpactLevel` | `Entities/Combat/ImpactLevel.cs` | 9 | Gameplay/Enemy 1, Gameplay/Entities 1, Gameplay/Equipment 1, Gameplay/World 1 |
| `MeleeAttackData` | `Entities/Combat/MeleeAttackData.cs` | 17 | Gameplay/Enemy 1, Gameplay/Entities 1, Gameplay/World 1 |
| `MeleeHitRequest` | `Entities/Combat/MeleeHitRequest.cs` | 34 | Gameplay/Entities 1, Gameplay/World 1 |
| `MeleeHitResult` | `Entities/Combat/MeleeHitResult.cs` | 33 | Gameplay/Animation 1, Gameplay/Character 1, Gameplay/Enemy 1, Gameplay/Entities 1, Gameplay/World 1 |
| `MeleeHitResultType` | `Entities/Combat/MeleeHitResultType.cs` | 16 | Gameplay/Animation 1, Gameplay/Character 1, Gameplay/Enemy 1, Gameplay/Entities 1, Gameplay/World 1 |
| `MeleeHitboxController` | `Entities/Combat/MeleeHitboxController.cs` | 130 | Composition 1, Gameplay/Enemy 2, Gameplay/Equipment 1 |
| `ParryWindowStateBehaviour` | `Entities/Combat/ParryWindowStateBehaviour.cs` | 50 | no code user |
| `PlayerMeleeAttackStateBehaviour` | `Entities/Combat/PlayerMeleeAttackStateBehaviour.cs` | 83 | no code user |
| `PlayerMeleeCombatRelay` | `Entities/Combat/PlayerMeleeCombatRelay.cs` | 161 | Composition 1, Gameplay/Character 1 |
| `ITargetingService` | `Services/Targeting/TargetingService.cs` | 140 | Composition 1, Gameplay/Character 1, Ui/LockOn 1 |
| `TargetingService` | `Services/Targeting/TargetingService.cs` | 140 | Composition 1 |

## Gameplay/Enemy

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `EnemyActionExecutor` | `Entities/Enemy/EnemyActionExecutor.cs` | 792 | Composition 1, Gameplay/Entities 1, Gameplay/World 1 |
| `EnemyActionPhase` | `Entities/Enemy/EnemyActionPhase.cs` | 10 | own module only |
| `EnemyActionSelector` | `Entities/Enemy/EnemyActionSelector.cs` | 156 | Composition 1 |
| `EnemyActionStateBehaviour` | `Entities/Enemy/EnemyActionStateBehaviour.cs` | 121 | no code user |
| `EnemyActivationMode` | `Entities/Enemy/EnemyActivationMode.cs` | 9 | own module only |
| `EnemyActivationTrigger` | `Entities/Enemy/EnemyActivationTrigger.cs` | 58 | Composition 1 |
| `EnemyActor` | `Entities/Enemy/EnemyActor.cs` | 74 | Composition 2, Gameplay/Entities 1, Gameplay/World 1, Ui/Cheats 1 |
| `EnemyBehaviourProfile` | `Entities/Enemy/EnemyBehaviourProfile.cs` | 114 | Composition 1, Gameplay/World 1 |
| `EnemyCatalog` | `Entities/Enemy/EnemyCatalog.cs` | 167 | Composition 2, Ui/Cheats 1 |
| `EnemyCombatMovement` | `Entities/Enemy/EnemyCombatMovement.cs` | 14 | own module only |
| `EnemyController` | `Entities/Enemy/EnemyController.cs` | 1270 | Composition 1 |
| `EnemyCriticalVictimStateBehaviour` | `Entities/Enemy/EnemyCriticalVictimStateBehaviour.cs` | 28 | no code user |
| `EnemyExecutionMode` | `Entities/Enemy/EnemyExecutionMode.cs` | 13 | own module only |
| `EnemyGetUpStateBehaviour` | `Entities/Enemy/EnemyGetUpStateBehaviour.cs` | 26 | no code user |
| `EnemyGoal` | `Entities/Enemy/EnemyGoal.cs` | 14 | own module only |
| `EnemyGroupCoordinator` | `Entities/Enemy/EnemyGroupCoordinator.cs` | 177 | Composition 2 |
| `EnemyHealthUiComponent` | `Entities/Enemy/EnemyHealthUiComponent.cs` | 69 | Composition 1 |
| `EnemyHitStateBehaviour` | `Entities/Enemy/EnemyHitStateBehaviour.cs` | 26 | no code user |
| `EnemyId` | `Entities/Enemy/EnemyId.cs` | 10 | Ui/Cheats 3 |
| `EnemyInterruptReason` | `Entities/Enemy/EnemyInterruptReason.cs` | 17 | Gameplay/World 1 |
| `EnemyMemory` | `Entities/Enemy/EnemyMemory.cs` | 34 | own module only |
| `EnemyMove` | `Entities/Enemy/EnemyMove.cs` | 37 | own module only |
| `EnemyMultiHitActionStateBehaviour` | `Entities/Enemy/EnemyMultiHitActionStateBehaviour.cs` | 182 | no code user |
| `EnemyNavigationMotor` | `Entities/Enemy/EnemyNavigationMotor.cs` | 259 | Composition 1, Gameplay/World 1 |
| `EnemyPerception` | `Entities/Enemy/EnemyPerception.cs` | 267 | Composition 1 |
| `EnemyRandomStreams` | `Entities/Enemy/EnemyRandomStreams.cs` | 47 | Composition 1 |
| `EnemyService` | `Entities/Enemy/EnemyService.cs` | 398 | Composition 1, Ui/Cheats 1 |
| `EnemySpawnData` | `Entities/Enemy/EnemySpawnData.cs` | 24 | Composition 1 |
| `EnemySpawnGroup` | `Entities/Enemy/EnemySpawnGroup.cs` | 32 | own module only |
| `EnemySpawner` | `Entities/Enemy/EnemySpawner.cs` | 31 | Composition 1 |
| `EnemyStimulus` | `Entities/Enemy/EnemyStimulus.cs` | 33 | own module only |
| `EnemyStimulusType` | `Entities/Enemy/EnemyStimulusType.cs` | 10 | own module only |
| `IEnemyDespawnHandler` | `Entities/Enemy/IEnemyDespawnHandler.cs` | 7 | Composition 2 |
| `IEnemyHealthUiService` | `Entities/Enemy/IEnemyHealthUiService.cs` | 13 | Ui/EnemyHealth 1 |
| `IEnemyHealthUiSource` | `Entities/Enemy/IEnemyHealthUiSource.cs` | 11 | Ui/EnemyHealth 2 |
| `TargetObservation` | `Entities/Enemy/TargetObservation.cs` | 27 | own module only |
| `WeaponMovesetDefinition` | `Entities/Enemy/WeaponMovesetDefinition.cs` | 21 | Composition 1 |

## Gameplay/Entities

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IVisibilityObserver` | `Components/Visibility/IVisibilityObserver.cs` | 7 | Gameplay/Enemy 1 |
| `RendererVisibilityReporter` | `Components/Visibility/RendererVisibilityReporter.cs` | 46 | own module only |
| `VisibilityComponent` | `Components/Visibility/VisibilityComponent.cs` | 96 | Composition 1, Gameplay/Enemy 1 |
| `Entity` | `Entities/BaseEntity/Entity.cs` | 67 | Composition 1, Gameplay/Combat 3, Gameplay/Enemy 4, Gameplay/Equipment 1, Gameplay/World 7 |
| `ApplyDamageCommand` | `Entities/BaseEntity/EntityCommands/ApplyDamageCommand.cs` | 46 | Composition 2, Gameplay/World 1, Ui/Cheats 1 |
| `ApplyDamageRequest` | `Entities/BaseEntity/EntityCommands/ApplyDamageRequest.cs` | 22 | own module only |
| `CriticalTargetCommand` | `Entities/BaseEntity/EntityCommands/CriticalTargetCommand.cs` | 66 | Composition 1, Gameplay/Combat 1 |
| `ElevatorInteractCommand` | `Entities/BaseEntity/EntityCommands/ElevatorInteractCommand.cs` | 36 | Gameplay/World 3 |
| `EntityCommand` | `Entities/BaseEntity/EntityCommands/EntityCommand.cs` | 26 | Gameplay/Equipment 1, Gameplay/World 3 |
| `GraceInteractCommand` | `Entities/BaseEntity/EntityCommands/GraceInteractCommand.cs` | 36 | Gameplay/World 1 |
| `GroundItemCollectionCommand` | `Entities/BaseEntity/EntityCommands/GroundItemCollectionCommand.cs` | 56 | Composition 1, Gameplay/Equipment 1 |
| `GroundItemInteractCommand` | `Entities/BaseEntity/EntityCommands/GroundItemInteractCommand.cs` | 53 | Gameplay/Equipment 1 |
| `IInteractableCommand` | `Entities/BaseEntity/EntityCommands/IInteractableCommand.cs` | 12 | Gameplay/World 1 |
| `InteractionCommand` | `Entities/BaseEntity/EntityCommands/InteractionCommand.cs` | 30 | Composition 1, Gameplay/World 1 |
| `LadderInteractCommand` | `Entities/BaseEntity/EntityCommands/LadderInteractCommand.cs` | 46 | Gameplay/World 1 |
| `PlatformRideCommand` | `Entities/BaseEntity/EntityCommands/PlatformRideCommand.cs` | 23 | Composition 2, Gameplay/World 1 |
| `ResolveMeleeHitCommand` | `Entities/BaseEntity/EntityCommands/ResolveMeleeHitCommand.cs` | 173 | Composition 2, Gameplay/Combat 1, Gameplay/World 1 |
| `TargetingCommand` | `Entities/BaseEntity/EntityCommands/TargetingCommand.cs` | 44 | Composition 2, Gameplay/Character 1, Gameplay/Combat 2, Gameplay/Enemy 2, Platform/Camera 1, Ui/Cheats 1 |
| `TargetingSnapshot` | `Entities/BaseEntity/EntityCommands/TargetingSnapshot.cs` | 33 | Gameplay/Character 1, Gameplay/Combat 3, Gameplay/Enemy 2, Platform/Camera 1, Ui/Cheats 1, Ui/LockOn 1 |
| `EntityLocator` | `Entities/BaseEntity/EntityLocator.cs` | 79 | Composition 1 |
| `EntityType` | `Entities/BaseEntity/EntityType.cs` | 14 | Composition 3, Gameplay/Combat 3, Gameplay/Enemy 2, Gameplay/Equipment 1, Gameplay/World 6, Platform/Camera 1, Ui/Cheats 1 |
| `IEntity` | `Entities/BaseEntity/IEntity.cs` | 9 | Gameplay/Character 1, Gameplay/Combat 3, Gameplay/Enemy 3, Gameplay/Equipment 1, Gameplay/World 9, Platform/Camera 1, Ui/Cheats 1 |
| `IEntityComponent` | `Entities/BaseEntity/IEntityComponent.cs` | 7 | Gameplay/Combat 1, Gameplay/World 2 |
| `IEntityLocator` | `Entities/BaseEntity/IEntityLocator.cs` | 17 | Composition 1, Gameplay/Character 1, Gameplay/Combat 4, Gameplay/Enemy 4, Gameplay/Equipment 1, Gameplay/World 6, Platform/Camera 1, Ui/Cheats 1 |
| `IViewEntity` | `Entities/BaseEntity/IViewEntity.cs` | 8 | own module only |
| `ViewEntity` | `Entities/BaseEntity/ViewEntity.cs` | 22 | Composition 2, Gameplay/Equipment 1, Gameplay/World 6 |
| `BaseComponent` | `Components/BaseComponent.cs` | 22 | Gameplay/Character 1, Gameplay/Combat 2 |
| `BaseComponent<>` | `Components/BaseComponent.cs` | 22 | Gameplay/Animation 1, Gameplay/Character 2, Gameplay/Combat 2, Gameplay/Equipment 2, Gameplay/Movement 1, Ui/Equipment 1, Ui/Inventory 1, Ui/PlayerHud 1, Ui/Status 1 |
| `IComponent` | `Components/BaseComponent.cs` | 22 | own module only |

## Gameplay/Equipment

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `EquipmentComponent` | `Components/Equipment/EquipmentComponent.cs` | 316 | Composition 1, Gameplay/Character 1, Ui/Equipment 1, Ui/Inventory 2, Ui/LevelUp 1, Ui/PlayerHud 1, Ui/Status 1 |
| `EquipmentLoadout` | `Components/Equipment/EquipmentLoadout.cs` | 62 | Gameplay/Character 1, Ui/Equipment 1, Ui/Inventory 1, Ui/PlayerHud 1, Ui/Status 1 |
| `EquipmentModel` | `Components/Equipment/EquipmentModel.cs` | 101 | Composition 1, Gameplay/Character 1 |
| `EquipmentPresentation` | `Components/Equipment/EquipmentPresentation.cs` | 159 | Composition 1, Gameplay/Character 1 |
| `EquipmentSlotCatalog` | `Components/Equipment/EquipmentSlots.cs` | 207 | Ui/Equipment 1, Ui/Inventory 1 |
| `EquipmentSlotChange` | `Components/Equipment/EquipmentLoadout.cs` | 62 | Ui/Equipment 1, Ui/Inventory 1, Ui/PlayerHud 1, Ui/Status 1 |
| `EquipmentSlotGroup` | `Components/Equipment/EquipmentSlots.cs` | 207 | Gameplay/Animation 1, Gameplay/Character 1 |
| `EquipmentSlotId` | `Components/Equipment/EquipmentSlots.cs` | 207 | Gameplay/Character 1, Ui/Equipment 5, Ui/Inventory 2, Ui/LevelUp 1, Ui/PauseNavigation 1, Ui/Status 1 |
| `EquippedItemContext` | `Components/Equipment/EquipmentLoadout.cs` | 62 | Gameplay/Character 1, Ui/Equipment 1, Ui/Inventory 1, Ui/PlayerHud 1 |
| `HandMode` | `Components/Equipment/HandMode.cs` | 8 | Gameplay/Animation 1, Gameplay/Character 1, Gameplay/Combat 2, Gameplay/Enemy 1, Gameplay/Entities 1, Ui/PlayerHud 1 |
| `SupportHandGrip` | `Components/Equipment/SupportHandGrip.cs` | 22 | own module only |
| `WeaponRuntime` | `Components/Equipment/WeaponRuntime.cs` | 67 | Gameplay/Character 1, Gameplay/Combat 2 |
| `InitialInventoryEntry` | `Components/Inventory/InventoryData.cs` | 23 | own module only |
| `InventoryChange` | `Components/Inventory/InventoryModel.cs` | 80 | Ui/Equipment 1, Ui/Inventory 1, Ui/PlayerHud 1, Ui/Status 1 |
| `InventoryChangeType` | `Components/Inventory/InventoryModel.cs` | 80 | own module only |
| `InventoryComponent` | `Components/Inventory/InventoryComponent.cs` | 152 | Composition 1, Gameplay/Character 1, Gameplay/Entities 1, Ui/Equipment 1, Ui/Inventory 1, Ui/LevelUp 1, Ui/PlayerHud 1, Ui/Status 1 |
| `InventoryData` | `Components/Inventory/InventoryData.cs` | 23 | Composition 1 |
| `InventoryEntry` | `Components/Inventory/InventoryEntry.cs` | 96 | Gameplay/Character 1, Gameplay/Entities 1, Ui/Equipment 1, Ui/Inventory 2, Ui/LevelUp 1, Ui/PlayerHud 1, Ui/Status 1 |
| `InventoryEntryId` | `Components/Inventory/InventoryEntry.cs` | 96 | Gameplay/Character 1, Ui/Equipment 4, Ui/Inventory 5, Ui/LevelUp 1, Ui/PauseNavigation 1, Ui/Status 1 |
| `InventoryInstanceState` | `Components/Inventory/InventoryEntry.cs` | 96 | own module only |
| `InventoryModel` | `Components/Inventory/InventoryModel.cs` | 80 | Composition 1, Ui/Equipment 1, Ui/Inventory 1, Ui/PlayerHud 1, Ui/Status 1 |
| `AnimationProfile` | `Items/AnimationProfile.cs` | 21 | Gameplay/Animation 1, Gameplay/Character 1 |
| `AttributeRequirements` | `Items/ItemTypes.cs` | 142 | Ui/Equipment 1, Ui/Inventory 2 |
| `AttributeScaling` | `Items/ItemTypes.cs` | 142 | Ui/Equipment 1, Ui/Inventory 1 |
| `CombatProfile` | `Items/CombatProfile.cs` | 46 | Gameplay/Character 1, Gameplay/Combat 2 |
| `ConsumableDatabase` | `Items/ConsumableDatabase.cs` | 46 | Composition 1 |
| `ConsumableDefinition` | `Items/ConsumableDefinition.cs` | 19 | Gameplay/Character 1 |
| `EquipmentGroup` | `Items/ItemTypes.cs` | 142 | Ui/Inventory 1 |
| `GroundItem` | `Items/GroundItem.cs` | 109 | Gameplay/Entities 2 |
| `GroundItemRewardType` | `Items/GroundItem.cs` | 109 | Gameplay/Entities 1 |
| `GroundItemState` | `Items/GroundItem.cs` | 109 | Gameplay/Entities 1 |
| `GroundItemSystem` | `Items/GroundItemSystem.cs` | 108 | Composition 1 |
| `GroundItemVfx` | `Items/GroundItemVfx.cs` | 49 | own module only |
| `ItemCatalog` | `Items/ItemCatalog.cs` | 61 | Composition 1, Gameplay/Character 1, Gameplay/Combat 1, Gameplay/Entities 1, Ui/Equipment 1, Ui/Inventory 2, Ui/LevelUp 1, Ui/PlayerHud 1, Ui/Status 1 |
| `ItemDatabase` | `Items/ItemDatabase.cs` | 46 | Composition 1 |
| `ItemDefinition` | `Items/ItemDefinition.cs` | 41 | Gameplay/Character 1, Gameplay/Entities 1, Ui/Equipment 1, Ui/Inventory 2, Ui/PlayerHud 1, Ui/Status 1 |
| `ItemId` | `Items/ItemTypes.cs` | 142 | Gameplay/Character 1, Gameplay/Combat 5, Gameplay/Enemy 2, Gameplay/Entities 2, Gameplay/World 1, Ui/Equipment 1, Ui/Inventory 2, Ui/LevelUp 1, Ui/PlayerHud 1, Ui/Status 1 |
| `ItemStatSnapshot` | `Items/ItemTypes.cs` | 142 | Gameplay/Combat 2, Gameplay/Enemy 1, Ui/Equipment 2, Ui/Inventory 3, Ui/LevelUp 1, Ui/Status 2 |
| `ItemType` | `Items/ItemTypes.cs` | 142 | Gameplay/Character 1, Ui/Equipment 1, Ui/Inventory 4, Ui/PauseNavigation 1 |
| `ItemUseType` | `Items/ItemTypes.cs` | 142 | Gameplay/Character 1 |
| `ScalingGrade` | `Items/ItemTypes.cs` | 142 | Ui/Equipment 1, Ui/Inventory 1 |
| `ShieldDatabase` | `Items/ShieldDatabase.cs` | 46 | Composition 1 |
| `ShieldDefinition` | `Items/ShieldDefinition.cs` | 35 | own module only |
| `WeaponDatabase` | `Items/WeaponDatabase.cs` | 46 | Composition 2, Gameplay/Combat 2, Gameplay/Enemy 1 |
| `WeaponDefinition` | `Items/WeaponDefinition.cs` | 71 | Gameplay/Character 1, Gameplay/Combat 3, Gameplay/Enemy 1 |

## Gameplay/Movement

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IMovementData` | `Components/Movement/MovementData.cs` | 193 | Composition 1 |
| `LandingType` | `Components/Movement/LocomotionState.cs` | 18 | Gameplay/Animation 1, Gameplay/Character 1 |
| `LocomotionState` | `Components/Movement/LocomotionState.cs` | 18 | own module only |
| `MovementComponent` | `Components/Movement/MovementComponent.cs` | 960 | Composition 1, Gameplay/Animation 2, Gameplay/Character 1, Gameplay/Combat 1 |
| `MovementData` | `Components/Movement/MovementData.cs` | 193 | Composition 1 |
| `MovementMode` | `Components/Movement/MovementMode.cs` | 8 | own module only |
| `MovementModel` | `Components/Movement/MovementModel.cs` | 87 | Composition 1, Gameplay/Character 1 |

## Gameplay/World

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ElevatorEndpoint` | `Entities/Elevator/ElevatorEndpoint.cs` | 248 | Gameplay/Entities 1 |
| `ElevatorEndpointType` | `Entities/Elevator/ElevatorEndpointType.cs` | 8 | own module only |
| `ElevatorFloor` | `Entities/Elevator/ElevatorFloor.cs` | 8 | own module only |
| `ElevatorModel` | `Entities/Elevator/ElevatorModel.cs` | 38 | own module only |
| `ElevatorMotion` | `Entities/Elevator/ElevatorMotion.cs` | 61 | own module only |
| `ElevatorShaftHazard` | `Entities/Elevator/ElevatorShaftHazard.cs` | 51 | own module only |
| `ElevatorSystem` | `Entities/Elevator/ElevatorSystem.cs` | 355 | Composition 1 |
| `ElevatorView` | `Entities/Elevator/ElevatorView.cs` | 147 | Composition 1 |
| `IElevatorPresenter` | `Entities/Elevator/IElevatorPresenter.cs` | 16 | Composition 1, Gameplay/Entities 1 |
| `IPlatformRiderMotor` | `Entities/Elevator/IPlatformRiderMotor.cs` | 11 | Gameplay/Character 1, Gameplay/Enemy 1, Gameplay/Entities 1 |
| `ILadderAnimator` | `Entities/Ladder/ILadderAnimator.cs` | 18 | Gameplay/Animation 1 |
| `LadderClimber` | `Entities/Ladder/LadderClimber.cs` | 542 | Composition 2, Gameplay/Character 1, Gameplay/Enemy 2 |
| `LadderDetachReason` | `Entities/Ladder/LadderDetachReason.cs` | 12 | Gameplay/Character 1, Gameplay/Enemy 2 |
| `LadderEnd` | `Entities/Ladder/LadderEnd.cs` | 8 | Gameplay/Enemy 1, Gameplay/Entities 1 |
| `LadderEndpoint` | `Entities/Ladder/LadderEndpoint.cs` | 46 | own module only |
| `LadderSystem` | `Entities/Ladder/LadderSystem.cs` | 201 | Composition 1, Gameplay/Enemy 1 |
| `LadderView` | `Entities/Ladder/LadderView.cs` | 296 | Gameplay/Enemy 1, Gameplay/Entities 1 |
| `GraceSystem` | `Interactions/GraceSystem.cs` | 145 | Composition 1, Ui/Cheats 1, Ui/Grace 1 |
| `GraceView` | `Interactions/GraceView.cs` | 53 | Gameplay/Entities 1 |
| `IGracePresenter` | `Interactions/IGracePresenter.cs` | 13 | Gameplay/Entities 1 |
| `IInteractable` | `Interactions/IInteractable.cs` | 16 | Gameplay/Entities 6, Gameplay/Equipment 1 |
| `InteractionController` | `Interactions/InteractionController.cs` | 248 | Composition 1, Gameplay/Character 1, Ui/Interaction 1, Ui/PlayerHud 1 |
| `InteractionPrompt` | `Interactions/InteractionPrompt.cs` | 22 | Gameplay/Entities 5, Gameplay/Equipment 1, Ui/Interaction 1, Ui/PlayerHud 1 |
| `CharacterSpawnData` | `Services/Spawn/CharacterSpawnData.cs` | 15 | own module only |
| `CharacterSpawnService` | `Services/Spawn/CharacterSpawnService.cs` | 177 | Composition 1, Flow 2 |
| `PlayerSpawnPositionProvider` | `Services/Spawn/PlayerSpawnPositionProvider.cs` | 17 | Composition 1, Flow 1 |
| `GraceData` | `Services/Travel/Data/GraceData.cs` | 17 | Ui/Travel 2 |
| `GraceId` | `Services/Travel/Data/GraceId.cs` | 9 | Flow 2, Ui/Travel 4 |
| `LocationData` | `Services/Travel/Data/LocationData.cs` | 24 | Composition 1, Ui/Travel 1 |
| `LocationEntry` | `Services/Travel/Data/LocationEntry.cs` | 22 | Ui/Travel 2 |
| `TravelService` | `Services/Travel/TravelService.cs` | 23 | Composition 1, Ui/Travel 1 |

## Platform/Assets

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `AssetMappingData` | `Services/AssetService/Data/AssetMappingData.cs` | 37 | Composition 2 |
| `AddressableAssetService` | `Services/AssetService/AddressableAssetService.cs` | 43 | Composition 2 |
| `IAssetService` | `Services/AssetService/AddressableAssetService.cs` | 43 | Composition 4 |

## Platform/Audio

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `AmbienceSystem` | `Services/Audio/AmbienceSystem.cs` | 480 | Composition 1 |
| `AudioService` | `Services/Audio/AudioService.cs` | 71 | Composition 1 |
| `AmbienceData` | `Services/Audio/Data/AmbienceData.cs` | 86 | Composition 1 |
| `AudioData` | `Services/Audio/Data/AudioData.cs` | 12 | Composition 1 |
| `AudioSettingsData` | `Services/Audio/Data/AudioSettingsData.cs` | 38 | Platform/Settings 3, Ui/Settings 2 |
| `IAudioSettingsData` | `Services/Audio/Data/IAudioSettingsData.cs` | 10 | Gameplay/Character 1 |
| `MusicType` | `Services/Audio/Data/MusicType.cs` | 12 | own module only |
| `SfxType` | `Services/Audio/Data/SfxType.cs` | 10 | own module only |
| `IAmbienceSystem` | `Services/Audio/IAmbienceSystem.cs` | 36 | own module only |
| `IAudioService` | `Services/Audio/IAudioService.cs` | 15 | Gameplay/Character 1, Platform/Settings 1 |

## Platform/Camera

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `CameraData` | `Services/CameraService/CameraData.cs` | 37 | Composition 1 |
| `CameraService` | `Services/CameraService/CameraService.cs` | 779 | Composition 1 |
| `ICameraService` | `Services/CameraService/ICameraService.cs` | 20 | Composition 1, Gameplay/Character 3, Gameplay/Combat 1, Gameplay/World 1, Platform/Settings 2, Ui/EnemyHealth 1, Ui/LockOn 1 |

## Platform/Coroutines

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `CoroutineService` | `Services/Coroutines/CoroutineService.cs` | 53 | no code user |
| `ICoroutineService` | `Services/Coroutines/CoroutineService.cs` | 53 | own module only |

## Platform/Input

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ProjectInputActions` | `Services/Input/ProjectInputActions.cs` | 1980 | Gameplay/Character 3, Gameplay/World 1, Platform/Camera 1, Ui/LevelUp 1, Ui/PauseNavigation 1, Ui/Travel 1 |
| `IInputService` | `Services/Input/InputService.cs` | 138 | Flow 1, Gameplay/Character 3, Gameplay/World 1, Platform/Camera 1, Platform/Settings 1, Ui/Cheats 1, Ui/Equipment 1, Ui/Grace 1, Ui/Inventory 1, Ui/LevelUp 1, Ui/PauseNavigation 1, Ui/Status 1, Ui/Travel 1 |
| `InputService` | `Services/Input/InputService.cs` | 138 | Composition 1 |

## Platform/Layer

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `LayerData` | `Services/Layer/Data/LayerData.cs` | 40 | Composition 1 |
| `ILayerService` | `Services/Layer/ILayerService.cs` | 12 | Composition 1, Gameplay/World 1, Platform/PreviewRender 1 |
| `LayerMaskName` | `Services/Layer/LayerMaskName.cs` | 9 | Gameplay/World 1, Platform/PreviewRender 1 |
| `LayerName` | `Services/Layer/LayerName.cs` | 15 | Platform/PreviewRender 1 |
| `LayerService` | `Services/Layer/LayerService.cs` | 63 | Composition 1 |

## Platform/Navigation

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `INavMeshService` | `Services/Navigation/INavMeshService.cs` | 24 | Composition 2, Gameplay/Enemy 1 |
| `NavMeshService` | `Services/Navigation/NavMeshService.cs` | 121 | Composition 1 |

## Platform/PreviewRender

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IPreviewRenderService` | `Services/PreviewRender/IPreviewRenderService.cs` | 15 | own module only |
| `PreviewRenderService` | `Services/PreviewRender/PreviewRenderService.cs` | 196 | Composition 1 |

## Platform/Rendering

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `QualityVolumeProfileSelector` | `Rendering/QualityVolumeProfileSelector.cs` | 71 | no code user |

## Platform/Save

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ColorConverter` | `Services/Save/ColorConverter.cs` | 29 | own module only |
| `FileService` | `Services/Save/FileService.cs` | 67 | no code user |
| `ISaveService` | `Services/Save/SaveService.cs` | 305 | Composition 1, Gameplay/World 1, Platform/Settings 1 |
| `SaveKeys` | `Services/Save/SaveKeys.cs` | 7 | no code user |
| `SaveService` | `Services/Save/SaveService.cs` | 305 | Composition 1 |
| `SaveStore<>` | `Services/Save/SaveStore.cs` | 30 | Gameplay/World 1 |
| `Vector3Converter` | `Services/Save/Vector3Converter.cs` | 27 | own module only |

## Platform/Scenes

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `SceneData` | `Services/Scenes/Data/SceneData.cs` | 63 | Composition 1 |
| `SceneDependency` | `Services/Scenes/Data/SceneDependency.cs` | 11 | own module only |
| `SceneModel` | `Services/Scenes/Data/SceneModel.cs` | 35 | Composition 1 |
| `SceneReference` | `Services/Scenes/Data/SceneReference.cs` | 266 | own module only |
| `SceneReferencePropertyDrawer` | `Services/Scenes/Data/SceneReference.cs` | 266 | no code user |
| `SceneType` | `Services/Scenes/Data/SceneType.cs` | 12 | Flow 3, Gameplay/World 5, Platform/Audio 2, Ui/Travel 4 |
| `ISceneService` | `Services/Scenes/ISceneService.cs` | 16 | Composition 1, Flow 1, Gameplay/World 1, Platform/Audio 1, Ui/Loading 1 |
| `SceneService` | `Services/Scenes/SceneService.cs` | 172 | Composition 1 |

## Platform/Settings

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `CameraSettingsData` | `Services/Settings/CameraSettingsData.cs` | 12 | Platform/Camera 2, Ui/Settings 2 |
| `ControlsSettingsData` | `Services/Settings/ControlsSettingsData.cs` | 10 | Ui/Settings 1 |
| `DisplayModeData` | `Services/Settings/DisplayModeData.cs` | 13 | Ui/Settings 2 |
| `GameSettingsData` | `Services/Settings/GameSettingsData.cs` | 15 | Ui/Settings 2 |
| `GraphicsSettingsApplier` | `Services/Settings/GraphicsSettingsApplier.cs` | 117 | Composition 1 |
| `GraphicsSettingsData` | `Services/Settings/GraphicsSettingsData.cs` | 13 | Ui/Settings 2 |
| `IGraphicsSettingsApplier` | `Services/Settings/IGraphicsSettingsApplier.cs` | 12 | Composition 1 |
| `ISettingsService` | `Services/Settings/ISettingsService.cs` | 25 | Composition 1, Platform/Camera 1, Ui/Settings 1 |
| `SettingsApplyResult` | `Services/Settings/SettingsApplyResult.cs` | 8 | Ui/Settings 1 |
| `SettingsCapabilities` | `Services/Settings/SettingsCapabilities.cs` | 16 | Ui/Settings 2 |
| `SettingsDataUtility` | `Services/Settings/SettingsDataUtility.cs` | 114 | Platform/Camera 1, Ui/Settings 2 |
| `SettingsDefaultsData` | `Services/Settings/SettingsDefaultsData.cs` | 15 | Composition 1 |
| `SettingsSchema` | `Services/Settings/SettingsSchema.cs` | 7 | no code user |
| `SettingsSection` | `Services/Settings/SettingsSection.cs` | 10 | Ui/Settings 1 |
| `SettingsService` | `Services/Settings/SettingsService.cs` | 356 | Composition 1 |

## Platform/Storage

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IStorageRegistry` | `Services/Storage/IStorageRegistry.cs` | 16 | Composition 1, Gameplay/World 3 |
| `StorageRegistry` | `Services/Storage/StorageRegistry.cs` | 90 | Composition 1 |

## Ui/Base

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IUiService` | `Services/Ui/UiService.cs` | 49 | Composition 2, Ui/Cheats 1, Ui/EnemyHealth 1, Ui/Equipment 1, Ui/Fade 1, Ui/Grace 1, Ui/Interaction 1, Ui/Inventory 1, Ui/LevelUp 1, Ui/Loading 1, Ui/LockOn 1, Ui/MainMenu 1, Ui/PauseNavigation 1, Ui/PlayerHud 1, Ui/Popups 1, Ui/Settings 1, Ui/Status 1, Ui/System 1, Ui/Travel 1 |
| `UiService` | `Services/Ui/UiService.cs` | 49 | Composition 2 |
| `BaseUi` | `Ui/Base/BaseUi.cs` | 55 | Ui/Cheats 2, Ui/EnemyHealth 2, Ui/Equipment 2, Ui/Fade 2, Ui/Grace 2, Ui/Interaction 1, Ui/Inventory 2, Ui/LevelUp 2, Ui/Loading 2, Ui/LockOn 2, Ui/MainMenu 2, Ui/PauseNavigation 2, Ui/PlayerHud 2, Ui/Popups 2, Ui/Settings 2, Ui/Status 2, Ui/System 2, Ui/Travel 2 |
| `IBaseUi` | `Ui/Base/BaseUi.cs` | 55 | Composition 1 |
| `UiController` | `Ui/Base/UiController.cs` | 20 | Ui/Cheats 1, Ui/EnemyHealth 1, Ui/Equipment 1, Ui/Grace 1, Ui/Interaction 1, Ui/Inventory 1, Ui/LevelUp 1, Ui/Loading 1, Ui/LockOn 1, Ui/MainMenu 1, Ui/PauseNavigation 1, Ui/PlayerHud 1, Ui/Settings 1, Ui/Status 1, Ui/System 1, Ui/Travel 1 |
| `CustomButton` | `Ui/Base/CustomButton.cs` | 121 | Ui/Grace 1, Ui/LevelUp 1, Ui/MainMenu 1, Ui/PauseNavigation 1, Ui/Settings 2, Ui/Status 1, Ui/System 1, Ui/Travel 1 |
| `ICustomButton` | `Ui/Base/ICustomButton.cs` | 22 | own module only |
| `InputTypes` | `Ui/Base/InputTypes.cs` | 12 | own module only |
| `ButtonTypeMap` | `Ui/Base/CustomButtonMapping.cs` | 38 | own module only |
| `CustomButtonMapping` | `Ui/Base/CustomButtonMapping.cs` | 38 | no code user |
| `CustomButtonToggle` | `Ui/Base/CustomButtonToggle.cs` | 136 | Ui/Inventory 1, Ui/Travel 1 |

## Ui/Cheats

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `CheatsUi` | `Ui/Cheats/CheatsUi.cs` | 162 | own module only |
| `CheatsUiController` | `Ui/Cheats/CheatsUiController.cs` | 346 | Composition 1 |
| `ICheatsPresenter` | `Ui/Cheats/ICheatsPresenter.cs` | 20 | own module only |

## Ui/EnemyHealth

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `EnemyHealthBarUi` | `Ui/EnemyHealth/EnemyHealthBarUi.cs` | 84 | own module only |
| `EnemyHealthUi` | `Ui/EnemyHealth/EnemyHealthUi.cs` | 81 | own module only |
| `EnemyHealthUiController` | `Ui/EnemyHealth/EnemyHealthUiController.cs` | 121 | Composition 1 |
| `TrackedEnemyData` | `Ui/EnemyHealth/TrackedEnemyData.cs` | 19 | own module only |

## Ui/Equipment

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `EquipmentSlotUI` | `Ui/Equipment/EquipmentSlotUI.cs` | 150 | own module only |
| `EquipmentUi` | `Ui/Equipment/EquipmentUi.cs` | 339 | own module only |
| `EquipmentUiController` | `Ui/Equipment/EquipmentUiController.cs` | 239 | Composition 1 |
| `IEquipmentPresenter` | `Ui/Equipment/IEquipmentPresenter.cs` | 16 | own module only |
| `IEquipmentRoute` | `Ui/Equipment/IEquipmentRoute.cs` | 14 | Ui/PauseNavigation 1 |

## Ui/Fade

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `FadeService` | `Services/Fade/FadeService.cs` | 49 | Composition 1 |
| `IFadeService` | `Services/Fade/FadeService.cs` | 49 | Composition 1, Flow 1, Ui/Grace 1 |
| `FadeUi` | `Ui/Fade/FadeUi.cs` | 72 | own module only |

## Ui/FpsCounter

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `OnGuiFpsCounter` | `Ui/FpsCounter/OnGuiFpsCounter.cs` | 231 | Composition 1 |

## Ui/Grace

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `GraceUi` | `Ui/Grace/GraceUi.cs` | 43 | own module only |
| `GraceUiController` | `Ui/Grace/GraceUiController.cs` | 165 | Composition 1 |
| `IGraceRoute` | `Ui/Grace/IGraceRoute.cs` | 10 | Ui/LevelUp 2, Ui/Travel 2 |
| `IGraceRouteNavigation` | `Ui/Grace/IGraceRouteNavigation.cs` | 8 | own module only |
| `IGraceUiPresenter` | `Ui/Grace/IGraceUiPresenter.cs` | 9 | own module only |

## Ui/Interaction

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IInteractionPresenter` | `Ui/Interaction/IInteractionPresenter.cs` | 8 | own module only |
| `InteractionUi` | `Ui/Interaction/InteractionUi.cs` | 34 | own module only |
| `InteractionUiController` | `Ui/Interaction/InteractionUiController.cs` | 42 | Composition 1 |

## Ui/Inventory

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `CharacterStatsUi` | `Ui/Inventory/CharacterStatsUi.cs` | 66 | Ui/Equipment 2 |
| `InventoryItemSO` | `Ui/Inventory/Data/InventoryItemSO.cs` | 72 | no code user |
| `InventoryItemViewData` | `Ui/Inventory/Data/InventoryItemViewData.cs` | 108 | Ui/Equipment 3 |
| `InventoryPrimaryCategory` | `Ui/Inventory/Data/InventoryCategory.cs` | 26 | own module only |
| `InventorySubCategory` | `Ui/Inventory/Data/InventoryCategory.cs` | 26 | own module only |
| `ScalingGrade` | `Ui/Inventory/Data/InventoryItemSO.cs` | 72 | own module only |
| `IInventoryPresenter` | `Ui/Inventory/IInventoryPresenter.cs` | 16 | own module only |
| `IInventoryRoute` | `Ui/Inventory/IInventoryRoute.cs` | 15 | Ui/PauseNavigation 1 |
| `InventorySlotUI` | `Ui/Inventory/InventorySlotUI.cs` | 138 | Ui/Equipment 1 |
| `InventoryUi` | `Ui/Inventory/InventoryUi.cs` | 465 | Ui/Equipment 1 |
| `InventoryUiController` | `Ui/Inventory/InventoryUiController.cs` | 296 | Composition 1 |
| `InventoryViewState` | `Ui/Inventory/InventoryViewStateController.cs` | 79 | own module only |
| `InventoryViewStateController` | `Ui/Inventory/InventoryViewStateController.cs` | 79 | own module only |
| `ItemDetailsUi` | `Ui/Inventory/ItemDetailsUi.cs` | 85 | own module only |
| `LoreCardUi` | `Ui/Inventory/LoreCardUi.cs` | 30 | Ui/Equipment 1 |

## Ui/LevelUp

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ILevelUpPresenter` | `Ui/LevelUp/ILevelUpPresenter.cs` | 11 | own module only |
| `ILevelUpRoute` | `Ui/LevelUp/ILevelUpRoute.cs` | 8 | Ui/Grace 1 |
| `LevelUpUi` | `Ui/LevelUp/LevelUpUi.cs` | 288 | own module only |
| `LevelUpUiController` | `Ui/LevelUp/LevelUpUiController.cs` | 451 | Composition 1 |
| `LevelUpUiFormatter` | `Ui/LevelUp/LevelUpUiFormatter.cs` | 61 | own module only |

## Ui/Loading

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ILoadingPresenter` | `Ui/Loading/ILoadingPresenter.cs` | 7 | own module only |
| `LoadingUi` | `Ui/Loading/LoadingUi.cs` | 25 | own module only |
| `LoadingUiController` | `Ui/Loading/LoadingUiController.cs` | 42 | Composition 1 |

## Ui/LockOn

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `LockOnUi` | `Ui/LockOn/LockOnUi.cs` | 39 | own module only |
| `LockOnUiController` | `Ui/LockOn/LockOnUiController.cs` | 68 | Composition 1 |

## Ui/MainMenu

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IMainMenuPresenter` | `Ui/MainMenu/IMainMenuPresenter.cs` | 11 | own module only |
| `MainMenuUi` | `Ui/MainMenu/MainMenuUi.cs` | 36 | own module only |
| `MainMenuUiController` | `Ui/MainMenu/MainMenuUiController.cs` | 40 | Composition 1 |

## Ui/Navigation

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IUiRoute` | `Ui/Navigation/IUiRoute.cs` | 8 | Ui/Equipment 2, Ui/Grace 2, Ui/Inventory 2, Ui/LevelUp 2, Ui/PauseNavigation 2, Ui/Settings 2, Ui/Status 2, Ui/System 2, Ui/Travel 2 |
| `UiRouteStack` | `Ui/Navigation/UiRouteStack.cs` | 67 | Ui/Grace 1, Ui/PauseNavigation 1 |

## Ui/PauseNavigation

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IPauseMenuRouter` | `Ui/PauseNavigation/IPauseMenuRouter.cs` | 10 | own module only |
| `IPauseNavigationPresenter` | `Ui/PauseNavigation/IPauseNavigationPresenter.cs` | 10 | own module only |
| `IPauseNavigationRoute` | `Ui/PauseNavigation/IPauseNavigationRoute.cs` | 10 | Ui/Equipment 2, Ui/Inventory 2, Ui/Settings 2, Ui/Status 2, Ui/System 2 |
| `PauseNavigationUi` | `Ui/PauseNavigation/PauseNavigationUi.cs` | 39 | own module only |
| `PauseNavigationUiController` | `Ui/PauseNavigation/PauseNavigationUiController.cs` | 261 | Composition 1 |

## Ui/PlayerHud

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `EquipmentSlotHud` | `Ui/PlayerHud/EquipmentSlotHud.cs` | 55 | own module only |
| `IPlayerHudPresenter` | `Ui/PlayerHud/IPlayerHudPresenter.cs` | 6 | own module only |
| `ItemAcquisitionPanel` | `Ui/PlayerHud/ItemAcquisitionPanel.cs` | 52 | own module only |
| `PlayerHudUi` | `Ui/PlayerHud/PlayerHudUi.cs` | 267 | own module only |
| `PlayerHudUiController` | `Ui/PlayerHud/PlayerHudUiController.cs` | 171 | Composition 1, Gameplay/Entities 1 |

## Ui/Popups

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `GenericPopupService` | `Services/GenericPopupService/GenericPopupService.cs` | 45 | Composition 1 |
| `IGenericPopupService` | `Services/GenericPopupService/GenericPopupService.cs` | 45 | Composition 1, Ui/Travel 1 |
| `AcceptPopup` | `Ui/Popups/AcceptPopup.cs` | 6 | own module only |
| `AlertPopup` | `Ui/Popups/AlertPopup.cs` | 22 | own module only |
| `BasePopup` | `Ui/Popups/BasePopup.cs` | 64 | own module only |

## Ui/Settings

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ISettingsPresenter` | `Ui/Settings/ISettingsPresenter.cs` | 19 | own module only |
| `ISettingsRoute` | `Ui/Settings/ISettingsRoute.cs` | 8 | Ui/PauseNavigation 1 |
| `SettingsOptionId` | `Ui/Settings/SettingsOptionId.cs` | 17 | own module only |
| `SettingsOptionUi` | `Ui/Settings/SettingsOptionUi.cs` | 161 | own module only |
| `SettingsTab` | `Ui/Settings/SettingsTab.cs` | 10 | own module only |
| `SettingsUi` | `Ui/Settings/SettingsUi.cs` | 349 | own module only |
| `SettingsUiController` | `Ui/Settings/SettingsUiController.cs` | 356 | Composition 2, Flow 1 |

## Ui/Status

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `IStatusPresenter` | `Ui/Status/IStatusPresenter.cs` | 9 | own module only |
| `IStatusRoute` | `Ui/Status/IStatusRoute.cs` | 9 | Ui/PauseNavigation 1 |
| `StatusUi` | `Ui/Status/StatusUi.cs` | 234 | own module only |
| `StatusUiController` | `Ui/Status/StatusUiController.cs` | 258 | Composition 1 |
| `StatusUiFormatter` | `Ui/Status/StatusUiFormatter.cs` | 40 | Ui/LevelUp 1 |

## Ui/System

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ISystemPresenter` | `Ui/System/ISystemPresenter.cs` | 9 | own module only |
| `ISystemRoute` | `Ui/System/ISystemRoute.cs` | 11 | Ui/PauseNavigation 1 |
| `SystemUi` | `Ui/System/SystemUi.cs` | 30 | own module only |
| `SystemUiController` | `Ui/System/SystemUiController.cs` | 55 | Composition 1 |

## Ui/Travel

| Type | File | Lines | Used by other modules |
|---|---|---:|---|
| `ITravelRoute` | `Ui/Travel/ITravelRoute.cs` | 8 | Ui/Grace 1 |
| `ITravelUiPresenter` | `Ui/Travel/ITravelUiPresenter.cs` | 11 | own module only |
| `TravelGraceView` | `Ui/Travel/TravelGraceView.cs` | 31 | own module only |
| `TravelLocationView` | `Ui/Travel/TravelLocationView.cs` | 42 | own module only |
| `TravelUi` | `Ui/Travel/TravelUi.cs` | 107 | own module only |
| `TravelUiController` | `Ui/Travel/TravelUiController.cs` | 111 | Composition 1 |
