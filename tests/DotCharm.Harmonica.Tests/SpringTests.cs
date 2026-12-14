using DotCharm.Harmonica;

namespace DotCharm.Harmonica.Tests;

public class SpringTests
{
    [Fact]
    public void Fps_MatchesGoNanosecondTruncation()
    {
        // In Go: (time.Second / time.Duration(60)).Seconds() == 0.016666666
        Assert.Equal(0.016666666, Harmonica.Fps(60), precision: 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => Harmonica.Fps(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Harmonica.Fps(-10));
    }

    [Fact]
    public void ZeroAngularFrequency_ReturnsIdentity()
    {
        var spring = new Spring(Harmonica.Fps(60), angularFrequency: 0.0, dampingRatio: 0.5);
        (double pos, double vel) = spring.Update(12.5, 3.25, 100.0);

        Assert.Equal(12.5, pos);
        Assert.Equal(3.25, vel);
    }

    [Fact]
    public void UnderDampedSpring_OvershootsAndConverges()
    {
        var spring = new Spring(Harmonica.Fps(60), angularFrequency: 7.0, dampingRatio: 0.15);
        double pos = 0.0;
        double vel = 0.0;
        const double target = 60.0;

        bool overshot = false;
        for (int i = 0; i < 600; i++)
        {
            (pos, vel) = spring.Update(pos, vel, target);
            if (pos > target)
            {
                overshot = true;
            }
        }

        Assert.True(overshot, "Under-damped spring should overshoot target.");
        Assert.InRange(Math.Abs(pos - target), 0, 1e-2);
    }

    [Fact]
    public void CriticallyDampedSpring_ConvergesWithoutOvershoot()
    {
        var spring = new Spring(Harmonica.Fps(60), angularFrequency: 8.0, dampingRatio: 1.0);
        double pos = 0.0;
        double vel = 0.0;
        const double target = 100.0;

        for (int i = 0; i < 300; i++)
        {
            (pos, vel) = spring.Update(pos, vel, target);
            Assert.True(pos <= target + 1e-9, $"Critically-damped spring overshot at frame {i}: {pos}");
        }

        Assert.InRange(Math.Abs(pos - target), 0, 1e-6);
    }

    [Fact]
    public void OverDampedSpring_ConvergesWithoutOvershootSlowerThanCritical()
    {
        var critical = new Spring(Harmonica.Fps(60), angularFrequency: 8.0, dampingRatio: 1.0);
        var overDamped = new Spring(Harmonica.Fps(60), angularFrequency: 8.0, dampingRatio: 2.5);

        double cPos = 0.0, cVel = 0.0;
        double oPos = 0.0, oVel = 0.0;
        const double target = 100.0;

        for (int i = 0; i < 30; i++)
        {
            (cPos, cVel) = critical.Update(cPos, cVel, target);
            (oPos, oVel) = overDamped.Update(oPos, oVel, target);
            Assert.True(oPos <= target + 1e-9);
        }

        Assert.True(oPos < cPos, "Over-damped spring should converge slower than critically-damped spring.");
    }

    [Fact]
    public void RefOverload_MatchesTupleUpdate()
    {
        var spring = new Spring(Harmonica.Fps(60), 6.0, 0.25);
        double posA = 10.0, velA = 2.0;
        double posB = 10.0, velB = 2.0;

        (posA, velA) = spring.Update(posA, velA, 50.0);
        spring.Update(ref posB, ref velB, 50.0);

        Assert.Equal(posA, posB);
        Assert.Equal(velA, velB);
    }
}
