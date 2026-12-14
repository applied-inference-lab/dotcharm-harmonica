using System.Diagnostics;
using System.Text;
using DotCharm.Harmonica;

const int fps = 60;
const int trackWidth = 76;
const double frequency = 6.5;

double dt = Harmonica.Fps(fps);
var tracks = new[]
{
    new SpringTrack("Under-damped (0.25)   ", new Spring(dt, frequency, 0.25), "\x1b[38;2;255;121;198m"),
    new SpringTrack("Critical     (1.00)   ", new Spring(dt, frequency, 1.00), "\x1b[38;2;80;250;123m"),
    new SpringTrack("Over-damped  (2.20)   ", new Spring(dt, frequency, 2.20), "\x1b[38;2;139;233;253m"),
};

double target = 50.0;

Console.OutputEncoding = Encoding.UTF8;
Console.Write("\x1b[?25l\x1b[2J\x1b[H");

try
{
    long frameTicks = (long)(Stopwatch.Frequency / (double)fps);
    long nextFrame = Stopwatch.GetTimestamp() + frameTicks;

    while (true)
    {
        while (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.D1: target = 8; break;
                case ConsoleKey.D2: target = 28; break;
                case ConsoleKey.D3: target = 48; break;
                case ConsoleKey.D4: target = 68; break;
                case ConsoleKey.LeftArrow: target = Math.Max(0, target - 15); break;
                case ConsoleKey.RightArrow: target = Math.Min(trackWidth - 1, target + 15); break;
                case ConsoleKey.Q:
                case ConsoleKey.Escape:
                    return;
            }
        }

        foreach (SpringTrack track in tracks)
        {
            (track.Position, track.Velocity) = track.Spring.Update(track.Position, track.Velocity, target);
        }

        Render(tracks, target, trackWidth);

        WaitUntil(nextFrame);
        nextFrame += frameTicks;
    }
}
finally
{
    Console.Write("\x1b[0m\x1b[?25h\n");
}

static void Render(SpringTrack[] tracks, double target, int trackWidth)
{
    int targetCol = Math.Clamp((int)Math.Round(target), 0, trackWidth - 1);

    var sb = new StringBuilder(1024);
    sb.Append("\x1b[?2026h\x1b[H\n");
    sb.Append("  \x1b[1mInterruptible Spring Demo\x1b[0m  (Press \x1b[36m1-4\x1b[0m or \x1b[36m←/→\x1b[0m mid-flight to jump target, \x1b[36mQ\x1b[0m to quit)\x1b[K\n\n");

    // Target marker row
    sb.Append("                          ");
    sb.Append(' ', targetCol);
    sb.Append($"\x1b[38;2;241;250;140m▼ ({target,2:F0})\x1b[0m\x1b[K\n");

    foreach (SpringTrack track in tracks)
    {
        int posCol = Math.Clamp((int)Math.Round(track.Position), 0, trackWidth - 1);
        sb.Append("  ").Append(track.Label);
        for (int c = 0; c < trackWidth; c++)
        {
            if (c == posCol)
            {
                sb.Append(track.Color).Append("██\x1b[0m");
            }
            else if (c == targetCol)
            {
                sb.Append("\x1b[38;5;240m│\x1b[0m");
            }
            else
            {
                sb.Append("\x1b[38;5;237m─\x1b[0m");
            }
        }

        sb.Append($"  \x1b[38;5;245mpos={track.Position,5:F1} vel={track.Velocity,6:F1}\x1b[0m\x1b[K\n");
    }

    sb.Append("\x1b[J\x1b[?2026l");
    Console.Write(sb.ToString());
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

sealed class SpringTrack(string label, Spring spring, string color)
{
    public string Label { get; } = label;
    public Spring Spring { get; } = spring;
    public string Color { get; } = color;
    public double Position { get; set; }
    public double Velocity { get; set; }
}
