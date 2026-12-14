namespace DotCharm.Harmonica;

/// <summary>
/// Physics-based animation utilities for 2D, 3D, and terminal applications.
/// Ported from Charmbracelet's Harmonica library for Go.
/// </summary>
public static class Harmonica
{
    private const long NanosecondsPerSecond = 1_000_000_000L;

    /// <summary>
    /// Gravity vector for 2D/3D Cartesian coordinate planes where the origin is at the bottom-left
    /// (positive Y points upward).
    /// </summary>
    public static readonly Vector Gravity = new(0.0, -9.81, 0.0);

    /// <summary>
    /// Gravity vector for terminal/screen coordinate planes where the origin is at the top-left
    /// (positive Y points downward).
    /// </summary>
    public static readonly Vector TerminalGravity = new(0.0, 9.81, 0.0);

    /// <summary>
    /// Returns a time delta (in seconds) for a given number of frames per second.
    /// Matches Go's <c>(time.Second / time.Duration(n)).Seconds()</c> nanosecond truncation.
    /// </summary>
    /// <param name="fps">Frames per second (must be greater than zero).</param>
    /// <returns>Frame duration in seconds.</returns>
    public static double Fps(int fps)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fps);
        return (NanosecondsPerSecond / fps) / (double)NanosecondsPerSecond;
    }
}
