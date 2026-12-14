namespace DotCharm.Harmonica;

/// <summary>
/// Represents a point in 2D or 3D space.
/// </summary>
/// <param name="X">The X coordinate.</param>
/// <param name="Y">The Y coordinate.</param>
/// <param name="Z">The Z coordinate (defaults to 0 for 2D usage).</param>
public readonly record struct Point(double X, double Y, double Z = 0.0)
{
    /// <summary>
    /// Translates a point by a vector displacement.
    /// </summary>
    public static Point operator +(Point point, Vector offset) =>
        new(point.X + offset.X, point.Y + offset.Y, point.Z + offset.Z);

    /// <summary>
    /// Translates a point by the negation of a vector displacement.
    /// </summary>
    public static Point operator -(Point point, Vector offset) =>
        new(point.X - offset.X, point.Y - offset.Y, point.Z - offset.Z);
}
