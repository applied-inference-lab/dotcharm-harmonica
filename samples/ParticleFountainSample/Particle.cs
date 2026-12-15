using DotCharm.Harmonica;

namespace ParticleFountainSample;

internal sealed class Particle(Projectile projectile, string color, char glyph)
{
    public Projectile Projectile { get; set; } = projectile;
    public string Color { get; } = color;
    public char Glyph { get; } = glyph;
    public bool Bounced { get; set; }
}
