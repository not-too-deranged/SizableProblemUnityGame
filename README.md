# Sizable Problem

A 3D Unity game in which you control a character who can walk, run, jump, crawl, push and pull objects, collect items, and open doors. Opening the final door shows a win screen.

## Features

- Character controller with walking, running, jumping and crawling
- Push/pull grabbing for Rigidbody objects, with forward/back and sideways movement
- Interactable objects (such as doors) that share a single `IInteractable` interface
- Configurable doors with a choice of hinge axis, open angle, speed and lock state
- Collectible items
- Props that freeze when settled (for example books on shelves) and unfreeze when disturbed
- Win screen that appears after a delay once the final door is opened

## Requirements

- Unity 6.6
- Unity **Input System** package (the project uses `UnityEngine.InputSystem`)

## Getting Started

1. Clone the repository.
2. Open the project in Unity Hub with the version listed above.
3. Open the scene `MainMenu`.
4. Press Play.

## Controls

| Action | Key |
|---|---|
| Move | W A S D / Arrow keys |
| Run | R (hold) |
| Jump | Space |
| Crawl (toggle) | X |
| Grab / release / interact | E |
| Make Items | F |

While grabbing an object, rotation, jumping, running and crawling are disabled. Move toward or away from the object to push or pull it, or sideways to slide it.

## Scripts

| Script | Purpose |
|---|---|
| `BasicWalker` | Player movement, grounding, crawling, grab/release, and interaction raycast |
| `Door` | Hinged door that implements `IInteractable`; handles the swing and the win-screen trigger |
| `IInteractable` | Interface for anything the player can interact with using the grab key |
| `FreezableProp` | Freezes resting props and unfreezes them on impact or contact with the player |
| `CollectibleItem` | Items that are collected when grabbed |
| `ResetManager` | Resets props to their start positions |

## Setup Guides

### Player

- Attach `BasicWalker` to the player object. It requires a `CharacterController`.
- Add an `Animator` on the player or a child. Expected parameters: `Speed` (float), `IsGrounded`, `IsCrawling`, `IsPushing`, `IsPulling`, `IsRunning` (bool).
- Tag the player `Player` so `FreezableProp` objects react to it.

**Inspector settings (Push / Pull):**

- `grabKey`: key used to grab and interact (default E)
- `grabReach`: ray distance for grabbing, scaled with the character size
- `grabSpeed`: speed while pushing or pulling
- `allowSideways` and `sidewaysSpeed`: sideways sliding while grabbing
- `grabMask`: layers that can be grabbed

