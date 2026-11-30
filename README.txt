GitHub: 
https://github.com/jammingg/Arena-Survival


Arena Survival is a simple first-person 3D action game. The player must defeat all procedurally generated enemies while surviving their attacks and avoiding falling off the arena.

Controls

WASD - Move

Mouse - Look around

Space - Jump

Left Shift - Dash toward the camera direction

Left Mouse Button - Attack


Player State Machine:

Normal State
├── Move
├── Look
├── Jump
├── Attack
└── Dash Input → Dash State

Dash State
└── Dash Finished → Normal State

Any State
└── HP = 0 → Dead State


Enemy State Machine:

Idle State
└── Player Detected → Chase State

Chase State
├── Within Attack Range → Attack State
└── Outside Detection Range → Idle State

Attack State
├── Attack on Cooldown
└── Outside Attack Range → Chase State

Any State
└── HP = 0 → Dead State → Destroy