using System.Text.Json;
using System.Text.Json.Serialization;

namespace DotCharm.Harmonica.Tests;

public class GoldenParityTests
{
    private const double Tolerance = 1e-12;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static GoldenData LoadGoldenData()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "golden_trajectories.json");
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<GoldenData>(json, JsonOptions)
               ?? throw new InvalidOperationException("Failed to deserialize golden_trajectories.json");
    }

    [Fact]
    public void Springs_MatchGoGoldenTrajectoriesFrameByFrame()
    {
        GoldenData golden = LoadGoldenData();
        Assert.NotEmpty(golden.Springs);

        foreach (SpringCase testCase in golden.Springs)
        {
            var spring = new Spring(Harmonica.Fps(testCase.Fps), testCase.Frequency, testCase.Damping);
            double pos = 0.0;
            double vel = 0.0;

            foreach (SpringFrame expected in testCase.Frames)
            {
                (pos, vel) = spring.Update(pos, vel, testCase.Target);

                Assert.True(
                    Math.Abs(pos - expected.Pos) <= Tolerance,
                    $"Spring '{testCase.Name}' frame {expected.Frame} pos mismatch: expected {expected.Pos:R}, got {pos:R}");
                Assert.True(
                    Math.Abs(vel - expected.Vel) <= Tolerance,
                    $"Spring '{testCase.Name}' frame {expected.Frame} vel mismatch: expected {expected.Vel:R}, got {vel:R}");
            }
        }
    }

    [Fact]
    public void Projectiles_MatchGoGoldenTrajectoriesFrameByFrame()
    {
        GoldenData golden = LoadGoldenData();
        Assert.NotEmpty(golden.Projectiles);

        foreach (ProjectileCase testCase in golden.Projectiles)
        {
            var projectile = new Projectile(
                Harmonica.Fps(testCase.Fps),
                new Point(testCase.InitPos.X, testCase.InitPos.Y, testCase.InitPos.Z),
                new Vector(testCase.InitV.X, testCase.InitV.Y, testCase.InitV.Z),
                new Vector(testCase.InitA.X, testCase.InitA.Y, testCase.InitA.Z));

            foreach (ProjectileFrame expected in testCase.Frames)
            {
                Point pos = projectile.Update();
                Vector vel = projectile.Velocity;

                Assert.True(Math.Abs(pos.X - expected.Pos.X) <= Tolerance, $"{testCase.Name} f{expected.Frame} pos.X");
                Assert.True(Math.Abs(pos.Y - expected.Pos.Y) <= Tolerance, $"{testCase.Name} f{expected.Frame} pos.Y");
                Assert.True(Math.Abs(pos.Z - expected.Pos.Z) <= Tolerance, $"{testCase.Name} f{expected.Frame} pos.Z");
                Assert.True(Math.Abs(vel.X - expected.Vel.X) <= Tolerance, $"{testCase.Name} f{expected.Frame} vel.X");
                Assert.True(Math.Abs(vel.Y - expected.Vel.Y) <= Tolerance, $"{testCase.Name} f{expected.Frame} vel.Y");
                Assert.True(Math.Abs(vel.Z - expected.Vel.Z) <= Tolerance, $"{testCase.Name} f{expected.Frame} vel.Z");
            }
        }
    }

    private sealed record GoldenData(
        [property: JsonPropertyName("springs")] List<SpringCase> Springs,
        [property: JsonPropertyName("projectiles")] List<ProjectileCase> Projectiles);

    private sealed record SpringCase(
        string Name,
        int Fps,
        double Frequency,
        double Damping,
        double Target,
        List<SpringFrame> Frames);

    private sealed record SpringFrame(int Frame, double Pos, double Vel);

    private sealed record Point3(double X, double Y, double Z);

    private sealed record ProjectileFrame(int Frame, Point3 Pos, Point3 Vel);

    private sealed record ProjectileCase(
        string Name,
        int Fps,
        [property: JsonPropertyName("initPos")] Point3 InitPos,
        [property: JsonPropertyName("initVel")] Point3 InitV,
        [property: JsonPropertyName("initAcc")] Point3 InitA,
        List<ProjectileFrame> Frames);
}
