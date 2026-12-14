using DotCharm.Harmonica;

namespace DotCharm.Harmonica.Tests;

public class ProjectileTests
{
    private const int Fps = 60;
    private const double EqualityThreshold = 1e-2;

    [Fact]
    public void NewProjectile_FirstUpdate_MatchesGoTestNew()
    {
        var projectile = new Projectile(
            Harmonica.Fps(Fps),
            new Point(8, 20, 0),
            new Vector(1, 1, 0),
            new Vector(0, 9.81, 0));

        Point pos = projectile.Update();

        Assert.Equal(8, (int)pos.X);
        Assert.Equal(20, (int)pos.Y);
    }

    [Fact]
    public void Update_ConstantVelocity_MatchesGoTestUpdate()
    {
        var projectile = new Projectile(
            Harmonica.Fps(Fps),
            new Point(0, 0, 0),
            new Vector(5, 5, 0),
            new Vector(0, 0, 0));

        Point[] expectedCoordinates =
        [
            new(5.0, 5.0),
            new(10.0, 10.0),
            new(15.0, 15.0),
            new(20.0, 20.0),
            new(25.0, 25.0),
            new(30.0, 30.0),
            new(35.0, 35.0),
        ];

        foreach (Point expected in expectedCoordinates)
        {
            Point pos = default;
            for (int i = 0; i < Fps; i++)
            {
                pos = projectile.Update();
            }

            Vector vel = projectile.Velocity;
            Assert.InRange(Math.Abs(vel.X - 5.0), 0, EqualityThreshold);
            Assert.InRange(Math.Abs(vel.Y - 5.0), 0, EqualityThreshold);
            Assert.InRange(Math.Abs(vel.Z - 0.0), 0, EqualityThreshold);

            Assert.InRange(Math.Abs(pos.X - expected.X), 0, EqualityThreshold);
            Assert.InRange(Math.Abs(pos.Y - expected.Y), 0, EqualityThreshold);
        }
    }

    [Fact]
    public void Update_WithTerminalGravity_MatchesGoTestUpdateGravity()
    {
        var projectile = new Projectile(
            Harmonica.Fps(Fps),
            new Point(0, 0, 0),
            new Vector(5, 5, 0),
            Harmonica.TerminalGravity);

        Point[] expectedCoordinates =
        [
            new(5.0, 9.82),
            new(10.0, 29.46),
            new(15.0, 58.90),
            new(20.0, 98.15),
            new(25.0, 147.22),
            new(30.0, 206.09),
            new(35.0, 274.77),
        ];

        foreach (Point expected in expectedCoordinates)
        {
            Point pos = default;
            for (int f = 0; f < Fps; f++)
            {
                pos = projectile.Update();
            }

            Assert.InRange(Math.Abs(projectile.Acceleration.Y - Harmonica.TerminalGravity.Y), 0, EqualityThreshold);
            Assert.InRange(Math.Abs(pos.X - expected.X), 0, EqualityThreshold);
            Assert.InRange(Math.Abs(pos.Y - expected.Y), 0, EqualityThreshold);
        }
    }

    [Fact]
    public void Properties_ReturnCurrentState()
    {
        var initPos = new Point(1, 2, 3);
        var initVel = new Vector(4, 5, 6);
        var initAcc = Harmonica.Gravity;

        var projectile = new Projectile(Harmonica.Fps(60), initPos, initVel, initAcc);

        Assert.Equal(initPos, projectile.Position);
        Assert.Equal(initVel, projectile.Velocity);
        Assert.Equal(initAcc, projectile.Acceleration);
    }
}
