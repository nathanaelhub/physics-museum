# Physics Museum

An interactive Unity 6 sandbox that turns introductory mechanics into walk-up exhibits — kinematic projectiles, force-vs-mass drag races, friction ramps, a skydiver with deployable parachute, off-centre angular impulses, and a first-person "physics gun" that shoots impulses at Rigidbody stacks.

![Unity](https://img.shields.io/badge/-Unity_6-black?style=for-the-badge&logoColor=white&logo=unity&color=000000)
![C#](https://img.shields.io/badge/-C%23-black?style=for-the-badge&logoColor=white&logo=csharp&color=239120)
![License: MIT](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)

**▶ Live demo:** <https://nathanaelhub.github.io/physics-museum/>

---

## Exhibits

| Exhibit | Script | What it demonstrates |
|---|---|---|
| **Kinematic Catapult** | `KinematicProjectile` | Pure-math projectile motion via $x_f = \tfrac{1}{2}at^2 + v_it + x_i$ — no Rigidbody, transform-driven |
| **Drag Race** | `ForceApplier` | $F = ma$ — identical thrust, different masses, different accelerations |
| **Friction Ramps** | *(Physic Materials)* | Static / dynamic friction coefficients on ice vs. rubber ramps |
| **Skydiver** | `TerminalVelocityTracker` | Terminal velocity, with a deployable parachute that bumps linear damping |
| **Impulse Shooter** | `ImpulseShooter` | First-person ray-cast that applies `ForceMode.Impulse` at the hit point — gives both linear and angular response |
| **Spin Cabinet** | `TorqueApplier` | Instantaneous angular impulse — $\Delta\omega = I^{-1}\tau_{impulse}$ |
| **Reset Plinth** | `ExhibitResetManager` | Snapshots every exhibit's launch-state pose + velocities; restores on demand |

---

## Tech Stack

| Layer | Technology |
|---|---|
| Engine | Unity 6 (6000.x) — built-in 3D render pipeline |
| Language | C# (.NET Standard 2.1) |
| Physics | Unity's built-in PhysX (Rigidbody, Physic Materials, Raycast) |
| Input | Legacy Input Manager (one swap-line away from the new Input System) |

---

## Getting Started

### Prerequisites

- Unity Hub
- Unity Editor **6000.0 LTS** or newer
  - For Unity 2022 LTS, swap `linearVelocity` → `velocity` and `linearDamping` → `drag` in `ForceApplier.cs`, `TerminalVelocityTracker.cs`, and `ExhibitResetManager.cs`.

### Open the project

```bash
git clone https://github.com/nathanaelhub/physics-museum.git
```

Open Unity Hub → **Add project from disk** → select the cloned folder. The Editor will generate `Library/`, `Packages/manifest.json`, `ProjectSettings/`, and the `.csproj`/`.sln` on first open.

### Assemble a scene

The repo ships the scripts; the scenes are yours to build so the spatial design is part of the portfolio piece.

1. **Floor + skybox** — a `Plane` for the ground, default lighting.
2. **Kinematic Catapult** — drop a `Sphere` ("Rock"), attach `KinematicProjectile`, set `initialVelocity ≈ (5, 8, 0)`. Add a UI **Button** whose `OnClick()` calls `KinematicProjectile → Launch()`.
3. **Drag Race** — a ramp, two `Cube`s with `Rigidbody` (`mass = 10` and `mass = 100`), attach `ForceApplier` to each, set `thrustForce ≈ 50`, toggle `isThrusting` on both at the same time.
4. **Friction Ramps** — two ramps; in the Project window **Create → Physic Material** for "Ice" (`dynamicFriction = 0`, `staticFriction = 0`) and "Rubber" (`dynamicFriction = 1`, `staticFriction = 1`). Drag onto each ramp's Collider.
5. **Skydiver** — a tall `Capsule` with `Rigidbody` and `TerminalVelocityTracker`. Add a UI Button → `DeployParachute(5)`.
6. **Impulse Shooter** — attach `ImpulseShooter` to the Main Camera (or your Player). Build a Jenga tower out of `Cube`s with `Rigidbody`.
7. **Spin Cabinet** — a `Cube` with `Rigidbody` and `TorqueApplier`. Default `torqueVector = (0, 10, 0)` spins fast (~9.5 rev/s on a 1 kg unit cube); lower to `(0, 3, 0)` for a calmer demo. Wire a Button → `ApplyInstantSpin()`.
8. **Reset Plinth** — empty GameObject with `ExhibitResetManager`. Drag every exhibit's root Transform into `exhibitObjects`. Wire a Button → `ResetExhibit()`.

### Controls

| Input | Action |
|---|---|
| `Left Mouse` | Fire the impulse shooter ray from screen-centre |
| `UI Buttons` | Launch / Deploy Parachute / Spin / Reset Exhibit |

---

## Project Structure

```
physics-museum/
└── Assets/
    └── Scripts/
        ├── Exhibits/
        │   ├── KinematicProjectile.cs   # transform-driven projectile motion
        │   ├── ForceApplier.cs          # continuous thrust along forward
        │   ├── TerminalVelocityTracker.cs # speed readout + parachute hook
        │   └── TorqueApplier.cs         # one-shot angular impulse
        ├── Player/
        │   └── ImpulseShooter.cs        # screen-centre raycast → AddForceAtPosition
        └── Managers/
            └── ExhibitResetManager.cs   # snapshot & restore every exhibit
docs/                                    # served by GitHub Pages
├── .nojekyll                            # disable Jekyll so Unity assets aren't dropped
├── index.html                           # the live catalogue site (exhibits + canvas demos)
├── favicon.svg
├── play/                                # (Unity WebGL output — created by the editor)
└── screenshots/                         # GIFs / stills referenced from this README
```

---

## Building for the Web (GitHub Pages)

The live site is served from the [`docs/`](./docs) folder of this repo via GitHub Pages — `docs/index.html` is the catalogue page (don't overwrite it). To publish a playable WebGL build alongside it:

### 1. Build WebGL in Unity

1. **File → Build Settings → WebGL → Switch Platform.**
2. **Player Settings → Publishing Settings → Compression Format: `Disabled`** *(or `Gzip` with Decompression Fallback enabled).* GitHub Pages doesn't serve gzip/brotli `Content-Encoding` headers for `.unityweb` files, so the browser has to handle decompression itself.
3. Add every exhibit scene to **Scenes in Build**.
4. **Build** → output folder: `docs/play/` (keeps the catalogue page at the root; the build gets its own `index.html` at `/physics-museum/play/`).

### 2. Commit & push

```bash
git add docs/
git commit -m "Update WebGL build"
git push
```

GitHub Pages will pick up the new build within ~30 s. If you renamed the output, make sure `docs/index.html` still exists at the top — Pages won't auto-discover a nested `index.html`.

### 3. Keep the `.nojekyll` file

`docs/.nojekyll` (empty file) disables Jekyll processing. Unity's WebGL build references files with underscore-prefixed names (e.g. inside `TemplateData/`), which Jekyll silently drops by default. Don't delete it.

### Notes on size

A bare-bones WebGL build typically lands at **15–25 MB**. With Decompression Fallback enabled and several exhibits' worth of physics scenes, expect **30–50 MB**. GitHub's soft repo size limit is 1 GB and Pages bandwidth is 100 GB/month — plenty of headroom for a portfolio piece, but consider squashing/force-pushing if you iterate on builds frequently.

---

## Design Notes

- **`KinematicProjectile` is intentionally not a Rigidbody.** The exhibit is about the equation, not collision response — a Rigidbody would introduce drag and substep integration noise that obscure the formula.
- **`ImpulseShooter` uses `AddForceAtPosition`, not `AddForce`.** Hitting a Jenga block dead-centre versus at the corner has to feel different — `AddForceAtPosition` produces the off-axis torque automatically.
- **`ExhibitResetManager.ResetExhibit()` calls `Rigidbody.Sleep()`** after zeroing velocities. Without it, a body still in contact with the floor can pick up a micro-velocity on the next `FixedUpdate` from the physics solver re-resolving the contact, leaving the exhibit subtly drifting.
- **Modern Unity API.** Scripts use `linearVelocity` / `linearDamping` (Unity 6 names). The older `velocity` / `drag` still compile on 6 with a deprecation warning; on 2022 LTS, swap them.

---

## License

MIT
