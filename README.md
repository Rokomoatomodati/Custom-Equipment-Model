# CEM - Custom Equipment Model

**A framework for mod developers to add custom 3D equipment models to
The Planet Crafter.**

CEM (Custom Equipment Model) is a modding framework designed to allow
developers to add custom visual equipment models to player characters in
*The Planet Crafter*.

It provides the foundation for displaying custom equipment models
attached to player character rigs, extending the game's equipment
customization capabilities beyond its built-in systems.

CEM also provides multiplayer synchronization support, allowing players
with compatible mods installed to see each other's custom equipment
models.

> **Note:** CEM is a framework for mod developers. It does not add any
> equipment or visual content by itself. Compatible mods are required to
> make use of its functionality.

------------------------------------------------------------------------

## Features

-   **Custom Equipment Models**\
    Enables compatible mods to display custom 3D equipment models on
    player characters.

-   **Player Model Attachment**\
    Attaches custom equipment models to player character rigs so that
    they follow the player's movements.

-   **First-Person and Third-Person Support**\
    Supports custom equipment model display on both player perspectives.

-   **Multiplayer Synchronization**\
    Synchronizes equipment visibility between players using compatible
    mods.

-   **Mod Integration**\
    Designed as a reusable framework that other mods can integrate with.

------------------------------------------------------------------------

## Installation

### Requirements

-   [BepInEx](https://github.com/BepInEx/BepInEx)
-   A compatible mod that uses CEM.

### Steps

1.  Install BepInEx.
2.  Download the latest release of CEM.
3.  Extract the downloaded archive.
4.  Place `CEM.dll` into your `BepInEx/plugins` folder.
5.  Launch *The Planet Crafter*.

------------------------------------------------------------------------

## For Mod Developers

CEM is intended to be used as a framework by other mod developers.

Compatible mods can use CEM to add custom equipment models to player
characters without having to implement the entire equipment model
display system themselves.

For integration details and implementation examples, refer to the source
code and documentation in this repository.

------------------------------------------------------------------------

## Multiplayer

CEM supports multiplayer synchronization.

To display custom equipment models correctly, all participating players
must have CEM and the corresponding compatible equipment mod installed.

------------------------------------------------------------------------

## Compatibility

-   **Game:** The Planet Crafter
-   **Mod Loader:** BepInEx
-   **Framework:** CEM (Custom Equipment Model)

------------------------------------------------------------------------

## Credits

Developed by Rokomoa.

------------------------------------------------------------------------

## License and Usage

CEM is intended to be reusable by other mod developers.

Please provide appropriate credit when using or integrating CEM into
your projects.

The usage of CEM does not grant permission to redistribute or reuse
other assets from projects created by the author, including models,
textures, and other original assets.
