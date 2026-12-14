namespace DotCharm.Harmonica;

/// <summary>
/// Represents a 2D or 3D vector carrying magnitude and direction.
/// </summary>
/// <param name="X">The X component.</param>
/// <param name="Y">The Y component.</param>
/// <param name="Z">The Z component (defaults to 0 for 2D usage).</param>
public readonly record struct Vector(double X, double Y, double Z = 0.0)
{
    /// <summary>
    /// Adds two vectors component-wise.
    /// </summary>
    public static Vector operator +(Vector left, Vector right) =>
        new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);

    /// <summary>
    /// Subtracts two vectors component-wise.
    /// </summary>
    public static Vector operator -(Vector left, Vector right) =>
        new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);

    /// <summary>
    /// Scales a vector by a scalar value.
    /// </summary>
    public static Vector operator *(Vector vector, double scalar) =>
        new(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);

    /// <summary>
    /// Scales a vector by a scalar value.
    /// </summary>
    public static Vector operator *(double scalar, Vector vector) =>
        vector * scalar;
}
