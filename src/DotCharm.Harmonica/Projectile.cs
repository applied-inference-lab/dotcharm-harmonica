namespace DotCharm.Harmonica;

/// <summary>
/// Simulates 2D or 3D projectile and particle motion under constant acceleration.
/// </summary>
public sealed class Projectile
{
    private readonly double _deltaTime;
    private Point _position;
    private Vector _velocity;
    private readonly Vector _acceleration;

    /// <summary>
    /// Initializes a new <see cref="Projectile"/> with a fixed time step and initial kinematics.
    /// </summary>
    /// <param name="deltaTime">Time step per frame (e.g., <see cref="Harmonica.Fps"/>).</param>
    /// <param name="initialPosition">Initial position.</param>
    /// <param name="initialVelocity">Initial velocity.</param>
    /// <param name="initialAcceleration">Constant acceleration (e.g., <see cref="Harmonica.Gravity"/> or <see cref="Harmonica.TerminalGravity"/>).</param>
    public Projectile(
        double deltaTime,
        Point initialPosition,
        Vector initialVelocity,
        Vector initialAcceleration)
    {
        _deltaTime = deltaTime;
        _position = initialPosition;
        _velocity = initialVelocity;
        _acceleration = initialAcceleration;
    }

    /// <summary>
    /// Gets the current position of the projectile.
    /// </summary>
    public Point Position => _position;

    /// <summary>
    /// Gets the current velocity of the projectile.
    /// </summary>
    public Vector Velocity => _velocity;

    /// <summary>
    /// Gets the acceleration acting on the projectile.
    /// </summary>
    public Vector Acceleration => _acceleration;

    /// <summary>
    /// Advances the projectile simulation by one time step and returns the updated position.
    /// </summary>
    /// <returns>The updated <see cref="Point"/> position.</returns>
    public Point Update()
    {
        _position = new Point(
            _position.X + (_velocity.X * _deltaTime),
            _position.Y + (_velocity.Y * _deltaTime),
            _position.Z + (_velocity.Z * _deltaTime));

        _velocity = new Vector(
            _velocity.X + (_acceleration.X * _deltaTime),
            _velocity.Y + (_acceleration.Y * _deltaTime),
            _velocity.Z + (_acceleration.Z * _deltaTime));

        return _position;
    }
}
