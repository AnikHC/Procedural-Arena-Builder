# Procedural-Arena-Builder
# Procedural Dungeon Generator

A configurable procedural dungeon generation tool built with **Unity and C#**, implementing multiple algorithms to generate varied dungeon layouts.

The project explores two different approaches to procedural dungeon generation: **Simple Random Walk (SRW)** and **Binary Space Partitioning (BSP)**. It also supports combining both techniques to create hybrid dungeon layouts.

## Features

- **Simple Random Walk (SRW):** Generate organically shaped rooms using random walks.
- **Corridor-Based Generation:** Generate winding corridors and create rooms at their endpoints.
- **Binary Space Partitioning (BSP):** Recursively subdivide the dungeon space, generate rooms within partitions, and connect them using corridors.
- **Hybrid Generation:** Replace conventional BSP rooms with organically generated SRW rooms through a configurable option.
- **Configurable Parameters:** Adjust dungeon dimensions, room sizes, corridor length, corridor count, generation iterations, and other parameters.
- **Dead-End Detection:** Identify dead ends and generate additional rooms at suitable locations.
- **Connectivity Handling:** Ensure generated dungeon layouts remain traversable.
- **Interactive Configuration:** Experiment with generation algorithms and parameters through an in-game configuration interface.
- **Camera Controls:** Navigate and zoom around generated dungeon layouts.

## Generation Algorithms

### 1. Simple Random Walk (SRW)

Uses a randomly moving agent to carve out floor positions on a grid.

Two generation approaches are implemented:

- **Organic Room Generation:** Creates irregularly shaped rooms using random walks.
- **Corridor-Based Generation:** Generates corridors through random walks and places rooms at their endpoints.

### 2. Binary Space Partitioning (BSP)

Uses recursive spatial subdivision to divide the dungeon area into smaller regions.

The resulting partitions are used to:

1. Subdivide the dungeon space.
2. Generate rooms within individual partitions.
3. Connect rooms using corridors.

BSP also supports an optional SRW room generation mode, allowing organically shaped rooms to replace conventional rectangular rooms while retaining the BSP-based dungeon layout.

## Getting Started

1. Clone or download this repository.
2. Open Unity Hub.
3. Add the downloaded project to Unity Hub.
4. Open the project using a compatible Unity Editor version.
5. Open the dungeon generator scene.
6. Experiment with the available generation algorithms and configuration parameters.

## Built With

- **Unity** – Game engine and development environment.
- **C#** – Generation algorithms and system implementation.

## Project Status

**Early Access**

The core generation systems are functional. The project is still under active development, and additional features, improvements, and optimizations may be introduced in future updates.

## Future Improvements

- Additional procedural generation techniques.
- More room generation strategies.
- Advanced room classification and placement.
- Procedural enemy and object placement.
- Performance optimizations.
- Reusable Unity Package Manager (UPM) distribution.

## Feedback

Suggestions, bug reports, and feedback are welcome. Feel free to open an issue in the repository.
