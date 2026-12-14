# DotCharm.Harmonica

A **.NET 11** (`net11.0`) feature-for-feature port of [charmbracelet/harmonica](https://github.com/charmbracelet/harmonica) — a simple, physics-based animation library for terminal UIs, 2D/3D graphics, and games.

[![CI](https://github.com/applied-inference-lab/dotcharm-harmonica/actions/workflows/ci.yml/badge.svg)](https://github.com/applied-inference-lab/dotcharm-harmonica/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/DotCharm.Harmonica.svg)](https://www.nuget.org/packages/DotCharm.Harmonica/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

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
