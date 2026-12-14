// Ported from Ryan Juckett's simple damped harmonic motion (C++) and
// Charmbracelet's Harmonica (Go).
// For background on the algorithm see: https://www.ryanjuckett.com/damped-springs/

namespace DotCharm.Harmonica;

/// <summary>
/// Contains a cached set of motion parameters that can be used to efficiently update
/// multiple springs sharing the same time step, angular frequency, and damping ratio.
/// </summary>
public readonly struct Spring
{
    // IEEE-754 float64 machine epsilon: math.Nextafter(1, 2) - 1
    private static readonly double Epsilon = double.BitIncrement(1.0) - 1.0;

    private readonly double _posPosCoef;
    private readonly double _posVelCoef;
    private readonly double _velPosCoef;
    private readonly double _velVelCoef;

    /// <summary>
    /// Initializes a new <see cref="Spring"/>, precomputing the analytical coefficients needed
    /// to simulate a damped harmonic oscillator over a fixed time step.
    /// </summary>
    /// <param name="deltaTime">Time step to advance per frame (e.g., <see cref="Harmonica.Fps"/>).</param>
    /// <param name="angularFrequency">Angular frequency of motion, controlling speed.</param>
    /// <param name="dampingRatio">
    /// Damping ratio controlling oscillation:
    /// <list type="bullet">
    /// <item><description>&gt; 1: over-damped (never oscillates, slower convergence)</description></item>
    /// <item><description>= 1: critically-damped (fastest convergence without oscillation)</description></item>
    /// <item><description>&lt; 1: under-damped (overshoots and oscillates as amplitude decays)</description></item>
    /// </list>
    /// </param>
    public Spring(double deltaTime, double angularFrequency, double dampingRatio)
    {
        angularFrequency = Math.Max(0.0, angularFrequency);
        dampingRatio = Math.Max(0.0, dampingRatio);

        if (angularFrequency < Epsilon)
        {
            _posPosCoef = 1.0;
            _posVelCoef = 0.0;
            _velPosCoef = 0.0;
            _velVelCoef = 1.0;
            return;
        }

        if (dampingRatio > 1.0 + Epsilon)
        {
            // Over-damped.
            double za = -angularFrequency * dampingRatio;
            double zb = angularFrequency * Math.Sqrt(dampingRatio * dampingRatio - 1.0);
            double z1 = za - zb;
            double z2 = za + zb;

            double e1 = Math.Exp(z1 * deltaTime);
            double e2 = Math.Exp(z2 * deltaTime);

            double invTwoZb = 1.0 / (2.0 * zb);

            double e1OverTwoZb = e1 * invTwoZb;
            double e2OverTwoZb = e2 * invTwoZb;

            double z1e1OverTwoZb = z1 * e1OverTwoZb;
            double z2e2OverTwoZb = z2 * e2OverTwoZb;

            _posPosCoef = e1OverTwoZb * z2 - z2e2OverTwoZb + e2;
            _posVelCoef = -e1OverTwoZb + e2OverTwoZb;

            _velPosCoef = (z1e1OverTwoZb - z2e2OverTwoZb + e2) * z2;
            _velVelCoef = -z1e1OverTwoZb + z2e2OverTwoZb;
        }
        else if (dampingRatio < 1.0 - Epsilon)
        {
            // Under-damped.
            double omegaZeta = angularFrequency * dampingRatio;
            double alpha = angularFrequency * Math.Sqrt(1.0 - dampingRatio * dampingRatio);

            double expTerm = Math.Exp(-omegaZeta * deltaTime);
            double cosTerm = Math.Cos(alpha * deltaTime);
            double sinTerm = Math.Sin(alpha * deltaTime);

            double invAlpha = 1.0 / alpha;

            double expSin = expTerm * sinTerm;
            double expCos = expTerm * cosTerm;
            double expOmegaZetaSinOverAlpha = expTerm * omegaZeta * sinTerm * invAlpha;

            _posPosCoef = expCos + expOmegaZetaSinOverAlpha;
            _posVelCoef = expSin * invAlpha;

            _velPosCoef = -expSin * alpha - omegaZeta * expOmegaZetaSinOverAlpha;
            _velVelCoef = expCos - expOmegaZetaSinOverAlpha;
        }
        else
        {
            // Critically damped.
            double expTerm = Math.Exp(-angularFrequency * deltaTime);
            double timeExp = deltaTime * expTerm;
            double timeExpFreq = timeExp * angularFrequency;

            _posPosCoef = timeExpFreq + expTerm;
            _posVelCoef = timeExp;

            _velPosCoef = -angularFrequency * timeExpFreq;
            _velVelCoef = -timeExpFreq + expTerm;
        }
    }

    /// <summary>
    /// Updates position and velocity values against a given target equilibrium position.
    /// </summary>
    /// <param name="position">Current position.</param>
    /// <param name="velocity">Current velocity.</param>
    /// <param name="equilibriumPosition">Target equilibrium position.</param>
    /// <returns>The updated <c>(Position, Velocity)</c> tuple.</returns>
    public (double Position, double Velocity) Update(double position, double velocity, double equilibriumPosition)
    {
        double oldPos = position - equilibriumPosition;
        double oldVel = velocity;

        double newPos = oldPos * _posPosCoef + oldVel * _posVelCoef + equilibriumPosition;
        double newVel = oldPos * _velPosCoef + oldVel * _velVelCoef;

        return (newPos, newVel);
    }

    /// <summary>
    /// Updates <paramref name="position"/> and <paramref name="velocity"/> in place against
    /// a given target equilibrium position.
    /// </summary>
    public void Update(ref double position, ref double velocity, double equilibriumPosition)
    {
        (position, velocity) = Update(position, velocity, equilibriumPosition);
    }
}
