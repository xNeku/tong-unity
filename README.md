# TONG

Arcade 2D Pong-style game with AI paddle behavior, speed scaling, and match-state flow.

## What I implemented
- Rigidbody2D-based ball controller with custom paddle and wall bounce logic.
- Dynamic speed progression after collisions with capped max speed.
- AI paddle tracking with lead prediction, dead-zone smoothing, and home return behavior.
- Goal trigger zones and match manager with serve delays, win conditions, and restart flow.
- UI integration for score and state messages.

## Technical highlights
- State-driven game loop (`Serving`, `Playing`, `GameOver`).
- Deterministic velocity normalization in `FixedUpdate`.
- Tunable gameplay parameters exposed in inspector for balancing.

## Engine
- Unity `6000.3.10f1` (Unity 6)

## Run
1. Open project in Unity 6 (`6000.3.10f1`).
2. Load the main gameplay scene.
3. Controls:
   - `A`: move paddle up
   - `D`: move paddle down
   - `Space`: restart after game over
