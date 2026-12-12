Custom Equipment Model (CEM)

Custom Equipment Model (CEM) is a framework for adding custom visual models to equipment items in The Planet Crafter.

What is CEM?

Normally, equipment items added by mods cannot change their appearance when equipped.

CEM solves this limitation by allowing mod developers to assign custom 3D models to their equipment items.

Instead of implementing complicated equipment appearance systems themselves, developers can let CEM handle:

Custom equipment model attachment and management.
Multiplayer synchronization.
Individual player model management.

This allows mod developers to focus on creating their own equipment and content without having to implement these systems from scratch.

Features
Add custom 3D models to modded equipment.
Customize equipment model position, rotation, and scale.
Choose the body part where the model is attached.
Support for first-person and third-person models.
Multiplayer synchronization.
Automatic equipment model management through CEM.
How to Use CEM
1. Add CEM as a Reference

Add the CEM DLL as a reference in your Visual Studio project.

2. Import the CEM Namespace

Add the following line to your C# source file:

csharp
using CEM;

3. Attach a Custom Equipment Model

When registering your equipment item, call CEM.Plugin.Attach() with an EquipmentData instance.

csharp
CEM.Plugin.Attach(new EquipmentData(
    equipmentId,
    modelId,
    associatedGameObject,
    bodyType,
    playerModelType,
    position,
    rotation,
    size
));

EquipmentData Parameters
Parameter	Description
equipmentId	ID of the equipment item.
modelId	ID of the custom model.
associatedGameObject	GameObject (Prefab) representing the custom equipment model.
bodyType	Body part where the model will be attached. (BodyType)
playerModelType	Specifies whether the model is used in first-person or third-person view. (PlayerModelType)
position	Local position of the model.
rotation	Rotation of the model.
size	Scale of the model.
Example Mod

For a complete implementation example, see the ExampleMod source code:

ExampleMod/Class1.cs

Installation
Download CEM.
Place the CEM DLL into your BepInEx/plugins folder.
Launch The Planet Crafter.

If you are developing a mod that uses CEM, you must also add the CEM DLL as a reference to your Visual Studio project.

Requirements
BepInEx
Custom Equipment Model (CEM)
Permissions and Usage

Integration and incorporation of CEM into other mods are fully permitted, provided that proper credit is given to the original author.

However, the following actions are prohibited without explicit permission:

Unauthorized reproduction or redistribution of CEM assets.
Unauthorized commercial sale.
Unauthorized modification and redistribution.
Any other unauthorized use outside the permitted integration and incorporation.

For permissions beyond the scope described above, please contact the author.

Source Code

GitHub Repository:

https://github.com/Rokomoatomodati/Custom-Equipment-Model

Credits

Created by Rokomoa.
