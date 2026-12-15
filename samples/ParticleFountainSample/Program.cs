using System.Diagnostics;
using System.Text;
using DotCharm.Harmonica;
using ParticleFountainSample;

const int fps = 60;
const int maxParticles = 60;
const double gravityScale = 2.4;

var rng = new Random(42);
var particles = new List<Particle>();

// Palette inspired by Charmbracelet's signature colors
string[] palette =
[
    "\x1b[38;2;255;121;198m", // pink
    "\x1b[38;2;139;233;253m", // cyan
    "\x1b[38;2;189;147;249m", // purple
    "\x1b[38;2;80;250;123m",  // green
    "\x1b[38;2;241;250;140m", // yellow
];

Console.OutputEncoding = Encoding.UTF8;
Console.Write("\x1b[?25l\x1b[2J\x1b[H");

try
{
    long frameTicks = (long)(Stopwatch.Frequency / (double)fps);
    long nextFrame = Stopwatch.GetTimestamp() + frameTicks;
    int frame = 0;

    while (!ShouldQuit())
    {
        int width = Math.Clamp(Console.WindowWidth, 40, 120);
        int height = Math.Clamp(Console.WindowHeight - 2, 16, 40);

        SpawnParticles(particles, rng, palette, width, height, fps, maxParticles, gravityScale);
        UpdateParticles(particles, width, height, fps, gravityScale);
        RenderFrame(particles, width, height, frame++);

        WaitUntil(nextFrame);
        nextFrame += frameTicks;
    }
}
finally
{
    Console.Write("\x1b[0m\x1b[?25h\n");
}

static bool ShouldQuit()
{
    if (!Console.KeyAvailable)
    {
        return false;
    }

    Console.ReadKey(intercept: true);
    return true;
}

static void SpawnParticles(
    List<Particle> particles,
    Random rng,
    string[] palette,
    int width,
    int height,
    int fps,
    int maxParticles,
    double gravityScale)
{
    for (int s = 0; s < 2 && particles.Count < maxParticles; s++)
    {
        double vx = (rng.NextDouble() - 0.5) * 28.0;
        double vy = -(18.0 + rng.NextDouble() * 14.0);
        var proj = new Projectile(
            Harmonica.Fps(fps),
            new Point(width / 2.0, height - 1.0),
            new Vector(vx, vy),
            Harmonica.TerminalGravity * gravityScale);

        char glyph = rng.Next(3) switch
        {
            0 => '●',
            1 => '✦',
            _ => '•'
        };

        particles.Add(new Particle(proj, palette[rng.Next(palette.Length)], glyph));
    }
}

static void UpdateParticles(List<Particle> particles, int width, int height, int fps, double gravityScale)
{
    for (int i = particles.Count - 1; i >= 0; i--)
    {
        Particle p = particles[i];
        Point pos = p.Projectile.Update();

        if (!TryUpdateOrBounce(p, pos, width, height, fps, gravityScale))
        {
            particles.RemoveAt(i);
        }
    }
}

static bool TryUpdateOrBounce(Particle p, Point pos, int width, int height, int fps, double gravityScale)
{
    if (pos.X < 0 || pos.X >= width)
    {
        return false;
    }

    if (pos.Y < height - 1 || p.Projectile.Velocity.Y <= 0)
    {
        return true;
    }

    if (p.Bounced)
    {
        return false;
    }

    Vector v = p.Projectile.Velocity;
    p.Projectile = new Projectile(
        Harmonica.Fps(fps),
        new Point(pos.X, height - 1.0),
        new Vector(v.X * 0.85, -v.Y * 0.55),
        Harmonica.TerminalGravity * gravityScale);
    p.Bounced = true;
    return true;
}

static void RenderFrame(List<Particle> particles, int width, int height, int frame)
{
    (char Glyph, string Color)?[,] grid = BuildGrid(particles, width, height);

    var sb = new StringBuilder(width * height + 256);
    sb.Append("\x1b[?2026h\x1b[H");

    for (int y = 0; y < height; y++)
    {
        AppendRow(sb, grid, y, width);
    }

    sb.Append($"\x1b[38;5;241m  DotCharm.Harmonica Projectile Fountain | Active: {particles.Count,2} | Frame: {frame} | Press any key to quit\x1b[0m\x1b[K\x1b[J\x1b[?2026l");
    Console.Write(sb.ToString());
}

static (char Glyph, string Color)?[,] BuildGrid(List<Particle> particles, int width, int height)
{
    var grid = new (char Glyph, string Color)?[height, width];
    foreach (Particle p in particles)
    {
        int x = (int)Math.Round(p.Projectile.Position.X);
        int y = (int)Math.Round(p.Projectile.Position.Y);
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            grid[y, x] = (p.Glyph, p.Color);
        }
    }

    return grid;
}

static void AppendRow(StringBuilder sb, (char Glyph, string Color)?[,] grid, int y, int width)
{
    for (int x = 0; x < width; x++)
    {
        if (grid[y, x] is { } cell)
        {
            sb.Append(cell.Color).Append(cell.Glyph).Append("\x1b[0m");
        }
        else
        {
            sb.Append(' ');
        }
    }

    sb.Append("\x1b[K\n");
}

static void WaitUntil(long targetTimestamp)
{
    long remaining = targetTimestamp - Stopwatch.GetTimestamp();
    if (remaining <= 0)
    {
        return;
    }

    double remainingMs = remaining * 1000.0 / Stopwatch.Frequency;
    if (remainingMs > 16.0)
    {
        Thread.Sleep((int)(remainingMs - 16.0));
    }

    while (Stopwatch.GetTimestamp() < targetTimestamp)
    {
        Thread.SpinWait(64);
    }
}
