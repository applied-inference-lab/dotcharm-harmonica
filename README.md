# DotCharm.Harmonica

A **.NET 11** (`net11.0`) feature-for-feature port of [charmbracelet/harmonica](https://github.com/charmbracelet/harmonica) — a simple, physics-based animation library for terminal UIs, 2D/3D graphics, and games.

[![CI](https://github.com/applied-inference-lab/dotcharm-harmonica/actions/workflows/ci.yml/badge.svg)](https://github.com/applied-inference-lab/dotcharm-harmonica/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/DotCharm.Harmonica.svg)](https://www.nuget.org/packages/DotCharm.Harmonica/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

## Why Harmonica? (Context & Charm Ecosystem)

At first glance, Harmonica can look like a small proof of concept (~200 lines of spring math and a lightweight projectile integrator), because it intentionally has **no** collision detection, rigid-body solver, or rendering layer. In [Charmbracelet's](https://charm.sh/) Go ecosystem, that minimalism is deliberate:

- **Interruptible UI Motion**: Fixed-duration easing/tweening (e.g., "move from A to B in 300ms") breaks down when a user interrupts an animation mid-flight—if a progress bar target jumps or a user scrolls again, timer-based easing snaps or restarts. A damped harmonic spring only tracks `(position, velocity, target)`, preserving momentum and smoothly redirecting whenever the target changes.
- **Closed-Form Stability**: Using Ryan Juckett's analytical spring-damper solution, `Spring.Update` is unconditionally stable at any frame rate and requires only a handful of floating-point operations with zero heap allocations.
- **Role in the Charm Stack**: Harmonica is the zero-dependency physics primitive used under the hood by higher-level Charm libraries (such as **Bubbles** for animated progress bars and smooth UI transitions inside **Bubble Tea** apps).

### The `DotCharm` Ecosystem Roadmap

This repository is the starting point for porting the Charmbracelet stack to **.NET 11** under `applied-inference-lab`, built bottom-up along the dependency graph:

1. **`DotCharm.Harmonica`** *(this repo)* — Damped springs & 2D/3D projectile kinematics (zero dependencies).
2. **`DotCharm.Lipgloss`** *(planned)* — Terminal styling, borders, layout, and ANSI/TrueColor rendering.
3. **`DotCharm.BubbleTea`** *(planned)* — Elm-architecture TUI runtime (`Init`, `Update`, `View`, commands/messages, input, synchronized rendering).
4. **`DotCharm.Bubbles`** *(planned)* — Reusable TUI components (`Progress` powered by `DotCharm.Harmonica`, `Spinner`, `TextInput`, `Viewport`, `Table`, `List`).

## Features

- **Spring Physics (`Spring`)**: Analytical damped harmonic oscillator (ported from Ryan Juckett's algorithm via Charmbracelet), supporting under-damped, critically-damped, and over-damped motion with precomputed coefficients and zero-allocation per-frame updates.
- **Projectile & Particle Motion (`Projectile`)**: 2D and 3D kinematics with `Point`, `Vector`, `Harmonica.Gravity`, and `Harmonica.TerminalGravity`.
- **Exact Go Parity**: Verified frame-by-frame against `charmbracelet/harmonica` `float64` trajectories.
- **Zero Dependencies & NativeAOT Ready**: `IsAotCompatible` and `IsTrimmable` enabled.

## Installation

```bash
dotnet add package DotCharm.Harmonica
```

## Usage

### Spring Animation

```csharp
using DotCharm.Harmonica;

// Run once to initialize (60 FPS, angular frequency 6.0, damping ratio 0.2)
var spring = new Spring(Harmonica.Fps(60), angularFrequency: 6.0, dampingRatio: 0.2);

double pos = 0.0;
double velocity = 0.0;
const double targetPos = 100.0;

// Update on every frame
(pos, velocity) = spring.Update(pos, velocity, targetPos);
```

### Projectile / Particle Motion

```csharp
using DotCharm.Harmonica;

// Run once to initialize
var projectile = new Projectile(
    Harmonica.Fps(60),
    new Point(0.0, 0.0),
    new Vector(5.0, 0.0),
    Harmonica.TerminalGravity);

// Update on every frame
Point pos = projectile.Update();
```

## API Parity (Go → .NET 11)

| Go (`charmbracelet/harmonica`) | C# (`DotCharm.Harmonica`) |
|---|---|
| `harmonica.FPS(n int)` | `Harmonica.Fps(int fps)` |
| `harmonica.NewSpring(dt, freq, damping)` | `new Spring(deltaTime, angularFrequency, dampingRatio)` |
| `spring.Update(pos, vel, target)` | `spring.Update(position, velocity, equilibriumPosition)` |
| `harmonica.Point{X, Y, Z}` | `new Point(x, y, z)` |
| `harmonica.Vector{X, Y, Z}` | `new Vector(x, y, z)` |
| `harmonica.Gravity` | `Harmonica.Gravity` |
| `harmonica.TerminalGravity` | `Harmonica.TerminalGravity` |
| `harmonica.NewProjectile(dt, pos, vel, acc)` | `new Projectile(deltaTime, initialPosition, initialVelocity, initialAcceleration)` |
| `p.Update()` | `projectile.Update()` |
| `p.Position()`, `p.Velocity()`, `p.Acceleration()` | `projectile.Position`, `projectile.Velocity`, `projectile.Acceleration` |

## Running the Terminal Samples

```bash
dotnet run --project samples/SpringSample -c Release
dotnet run --project samples/ProjectileSample -c Release
dotnet run --project samples/ParticleFountainSample -c Release
dotnet run --project samples/InterruptibleSpringSample -c Release
```

### Visual Parity (Go Original vs .NET 11 Port)

![Spring TUI Parity](docs/images/spring-parity.png)

![Projectile Parity](docs/images/projectile-parity.png)

## Building & Testing

```bash
dotnet test DotCharm.Harmonica.slnx
dotnet pack src/DotCharm.Harmonica/DotCharm.Harmonica.csproj -c Release
```

## License

MIT — see [LICENSE](LICENSE).
