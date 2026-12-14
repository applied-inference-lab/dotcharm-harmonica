using System.Diagnostics;
using System.Globalization;
using System.Text;
using DotCharm.Harmonica;

const int fps = 60;
const double maxHeight = 100.0;

var projectile = new Projectile(
    Harmonica.Fps(fps),
    new Point(0.0, 0.0),
    new Vector(5.0, 0.0),
    Harmonica.TerminalGravity);

Point pos = projectile.Position;

// Optional deterministic snapshot mode: --frame <N>
if (args is ["--frame", var frameArg] && int.TryParse(frameArg, out int targetFrame) && targetFrame >= 0)
{
    for (int i = 0; i < targetFrame; i++)
    {
        pos = projectile.Update();
    }

    Console.Write(RenderView(pos));
    return;
}

Console.OutputEncoding = Encoding.UTF8;
Console.Write("\x1b[?25l\x1b[2J\x1b[H");

try
{
    Console.Write($"\x1b[H{RenderView(pos)}\x1b[J");
    Thread.Sleep(500);

    long frameTicks = (long)(Stopwatch.Frequency / (double)fps);
    long nextFrame = Stopwatch.GetTimestamp() + frameTicks;

    while (true)
    {
        if (Console.KeyAvailable)
        {
            Console.ReadKey(intercept: true);
            break;
        }

        pos = projectile.Update();
        if (pos.Y > maxHeight)
        {
            break;
        }

        Console.Write($"\x1b[?2026h\x1b[H\x1b[2J{RenderView(pos)}\x1b[?2026l");

        WaitUntil(nextFrame);
        nextFrame += frameTicks;
    }
}
finally
{
    Console.Write("\x1b[0m\x1b[?25h\n");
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

static string RenderView(Point p)
{
    var sb = new StringBuilder();
    int yLines = Math.Max(0, (int)p.Y);
    int xSpaces = Math.Max(0, (int)p.X);

    sb.Append('\n', yLines);
    sb.Append(' ', xSpaces);
    sb.Append(string.Create(CultureInfo.InvariantCulture, $"({p.X:F2}, {p.Y:F2})"));
    return sb.ToString();
}
