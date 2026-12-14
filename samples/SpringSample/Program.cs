using System.Diagnostics;
using System.Text;
using DotCharm.Harmonica;

const int fps = 60;
const int spriteWidth = 12;
const int spriteHeight = 5;
const double frequency = 7.0;
const double damping = 0.15;
const double targetX = 60.0;

var spring = new Spring(Harmonica.Fps(fps), frequency, damping);
double x = 0.0;
double xVel = 0.0;

// Optional deterministic snapshot mode: --frame <N>
if (args is ["--frame", var frameArg] && int.TryParse(frameArg, out int targetFrame) && targetFrame >= 0)
{
    for (int i = 0; i < targetFrame; i++)
    {
        (x, xVel) = spring.Update(x, xVel, targetX);
    }

    Console.Write(RenderView(x));
    return;
}

Console.OutputEncoding = Encoding.UTF8;
Console.Write("\x1b[?25l\x1b[2J\x1b[H"); // Hide cursor, clear screen, home

try
{
    Console.Write($"\x1b[H{RenderView(x)}\x1b[J");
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

        (x, xVel) = spring.Update(x, xVel, targetX);

        // Single buffered, synchronized write (DEC 2026): prevents row tearing across the 5 sprite lines
        Console.Write($"\x1b[?2026h\x1b[H{RenderView(x, clearEol: true)}\x1b[J\x1b[?2026l");

        if (Math.Abs(x - targetX) < 0.01)
        {
            Thread.Sleep(750);
            break;
        }

        WaitUntil(nextFrame);
        nextFrame += frameTicks;
    }
}
finally
{
    Console.Write("\x1b[0m\x1b[?25h\n"); // Reset colors & restore cursor
}

static void WaitUntil(long targetTimestamp)
{
    // Avoid Windows's 15.6ms default Thread.Sleep quantum overshooting 16.67ms frames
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

static string RenderView(double currentX, bool clearEol = false)
{
    int indent = (int)Math.Round(currentX, MidpointRounding.AwayFromZero);
    if (indent < 0)
    {
        return string.Empty;
    }

    // Matches Charmbracelet lipgloss styles:
    // Foreground: #FFFDF5 (255, 253, 245), Background: #575BD8 (87, 91, 216)
    const string spriteStyleStart = "\x1b[38;2;255;253;245;48;2;87;91;216m";
    const string reset = "\x1b[0m";
    const string helpStyle = "\x1b[38;5;241m";

    string eol = clearEol ? "\x1b[K" : string.Empty;
    string spriteRow = $"{spriteStyleStart}{new string('/', spriteWidth)}{reset}";
    string row = $"{new string(' ', indent)}{spriteRow}{eol}\n";

    var sb = new StringBuilder();
    sb.Append(eol).Append('\n');
    for (int i = 0; i < spriteHeight; i++)
    {
        sb.Append(row);
    }

    sb.Append(eol).Append('\n');
    sb.Append($"  {helpStyle}Press any key to quit{reset}{eol}");
    return sb.ToString();
}
