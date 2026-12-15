using DotCharm.Harmonica;

namespace InterruptibleSpringSample;

internal sealed class SpringTrack(string label, Spring spring, string color)
{
    public string Label { get; } = label;
    public Spring Spring { get; } = spring;
    public string Color { get; } = color;
    public double Position { get; set; }
    public double Velocity { get; set; }
}
