
# Custom Equipment Model (CEM)

## What is CEM?

CEM (Custom Equipment Model) is a framework that allows mod developers to add custom 3D models to equipment introduced by their mods.

Previously, equipment added by mods could not change the player's appearance when equipped.

CEM solves this limitation by providing a system for attaching custom models to equipment.

## Features

By using CEM, mod developers can:

- Assign custom 3D models to modded equipment.
- Manage equipment models individually.
- Display models according to the player's equipped items.
- Synchronize equipment models in multiplayer.
- Manage models for individual players.

CEM handles complex model management and multiplayer synchronization, so developers do not need to implement these systems themselves.

This allows mod developers to focus on creating their own equipment and content.

## Installation

### Requirements

- BepInEx
- Custom Equipment Model (CEM)

### Installation Instructions

1. Download CEM.
2. Place the CEM DLL file into the game's `BepInEx/plugins` folder.
3. Launch the game.

CEM is now ready to use.

## Developer Documentation

### How to Use CEM

Open your mod project in Visual Studio and add the CEM DLL as a project reference.

Then add the following using directive to your source code:

```csharp
using CEM;
```

When registering your equipment, add the following code:

```csharp
CEM.Plugin.Attach(
    new EquipmentData(
        equipmentId,
        modelId,
        associatedGameObject,
        bodyType,
        playerModelType,
        position,
        rotation,
        size
    )
);
```

### EquipmentData Parameters

| Parameter | Description |
|---|---|
| equipmentId | The ID of the equipment to associate with the model. |
| modelId | The unique ID used to identify the model in CEM. |
| associatedGameObject | The GameObject containing the 3D model to display. |
| bodyType | The body part where the model will be attached (BodyType). |
| playerModelType | Specifies whether the model is displayed in first-person or third-person view (PlayerModelType). |
| position | The local position of the model. |
| rotation | The local rotation of the model. |
| size | The scale of the model. |

`associatedGameObject` specifies the GameObject containing the 3D model that will be displayed.

### Example Mod

For a practical example of how to use CEM, see the ExampleMod source code:

[ExampleMod - Class1.cs](https://github.com/Rokomoatomodati/Custom-Equipment-Model/blob/main/ExampleMod/Class1.cs)

## Permissions and Usage

The use, incorporation, and integration of CEM into other mods are fully permitted, provided that proper credit is given.

However, all assets included in this mod, other than CEM itself, are protected from unauthorized use.

The following actions are prohibited without explicit permission from the author:

- Unauthorized reproduction or redistribution.
- Unauthorized use or repurposing.
- Unauthorized incorporation into other mods.
- Redistribution of modified assets.
- Any other unauthorized use.

Exceptions may be granted through explicit, individual permission from the author.

## Source Code

GitHub Repository:

https://github.com/Rokomoatomodati/Custom-Equipment-Model
