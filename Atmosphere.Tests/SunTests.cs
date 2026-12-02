using System.Numerics;
using Xunit;

namespace Atmosphere.Tests;

public class SunTests
{
    [Fact]
    public void The_Sun_At_54_Degrees_Reaches_The_Ground_At_112000_Lux_And_5300_Kelvin()
    {
        // A sun 53.97 degrees high reaches the ground through the Earth's clear day at some 111,700
        // lux and 5,291 K, and through the ordinary day's thicker haze, which takes more of the
        // light and more of its blue, at 94,100 lux and 5,021 K (dotnet test Atmosphere.Tests).
        var ordinary = Sun.At(Air.ContinentalAverage, 53.97f);
        Assert.InRange(ordinary.Illuminance, 93_200, 95_000);
        Assert.InRange(ordinary.Temperature, 4_971, 5_071);
        var sun = Sun.At(Air.Earth, 53.97f);
        Assert.InRange(sun.Illuminance, 110_800, 112_600);
        Assert.InRange(sun.Temperature, 5_241, 5_341);
        Assert.Equal(1, Colorimetry.Luminance(sun.Color), 0.001f);
    }

    [Fact]
    public void The_Sun_Dims_And_Warms_As_It_Sinks_And_Is_Out_Below_The_Horizon()
    {
        var (lux, kelvin) = (float.MaxValue, float.MaxValue);
        foreach (var elevation in new[] { 90f, 60, 30, 15, 5, 1 })
        {
            var sun = Sun.At(Air.Earth, elevation);
            Assert.True(sun.Illuminance < lux && sun.Temperature < kelvin, $"at {elevation} degrees, {sun.Illuminance} lux at {sun.Temperature} K");
            (lux, kelvin) = (sun.Illuminance, sun.Temperature);
        }
        Assert.Equal(0, Sun.At(Air.Earth, -2).Illuminance);
    }

    [Fact]
    public void Haze_Dims_The_Sun()
    {
        var clear = Sun.At(Air.Earth.WithTurbidity(1.11f), 30).Illuminance;
        var hazy = Sun.At(Air.Earth.WithTurbidity(3), 30).Illuminance;
        Assert.InRange(hazy / clear, 0.5f, 0.8f);
    }

    [Fact]
    public void The_Suns_Disc_Is_Half_A_Degree_Wide_And_1_3e9_Candelas_A_Square_Meter_Bright_At_Noon()
    {
        // The sun's mean diameter seen from the earth is 32 minutes of arc, and its disc at the
        // ground under a high sun is about 1.6e9 candelas a square meter in very clear air, 1.3e9
        // through an ordinary day's haze.
        Assert.Equal(0.533f, Sun.AngularDiameter, 0.001f);
        Assert.InRange(Sun.SolidAngle, 6.75e-5f, 6.85e-5f);
        Assert.InRange(Colorimetry.Luminance(Sun.DiscLuminance(Air.ContinentalAverage, 53.97f)), 1.25e9f, 1.45e9f);
        var disc = Colorimetry.Luminance(Sun.DiscLuminance(Air.Earth, 53.97f));
        Assert.InRange(disc, 1.55e9f, 1.75e9f);
        Assert.Equal(Sun.At(Air.Earth, 53.97f).Illuminance / Sun.SolidAngle, disc, disc * 1e-4f);
    }

    [Fact]
    public void The_Share_Of_A_Disc_Above_The_Horizon_Goes_From_None_To_All_As_Its_Edge_Rises()
    {
        // The ends are exact on every processor, a disc whose lower edge is at the horizon or
        // above wholly up and one whose upper edge is at it or below wholly down; the shares
        // between stand on acos and a square root and are held to 1e-4.
        var radius = Sun.AngularDiameter / 2;
        foreach (var (discShare, half) in new (Func<float, float>, float)[] { (Sun.DiscShare, radius), (Moon.DiscShare, Moon.AngularDiameter / 2) })
        {
            Assert.Equal(0, discShare(-half - 0.01f));
            Assert.Equal(0, discShare(-half));
            Assert.Equal(1, discShare(half));
            Assert.Equal(1, discShare(half + 0.01f));
            Assert.Equal(0.5f, discShare(0), 1e-4f);
        }
        // A segment of a circle whose chord stands half the radius above the middle, a share of
        // 0.804.
        Assert.Equal(0.804f, Sun.DiscShare(radius / 2), 0.001f);
        var share = 0f;
        for (var elevation = -radius; elevation <= radius; elevation += 0.01f)
        {
            Assert.True(Sun.DiscShare(elevation) >= share, $"at {elevation} degrees");
            share = Sun.DiscShare(elevation);
        }
    }

    [Fact]
    public void A_Sun_Of_Another_Strength_Comes_Through_The_Air_In_Proportion_With_The_Same_Color()
    {
        var sun = Sun.At(Air.Earth, 30);
        var half = Sun.Through(Air.Earth, Sun.Outside / 2, 30);
        Assert.Equal(sun.Illuminance / 2, half.Illuminance, sun.Illuminance * 1e-5f);
        Assert.Equal(sun.Temperature, half.Temperature, 1f);
    }

    // The mean over the disc's area of a channel of the limb's profile, summed over rings of equal
    // width, each weighted by the ring's area.
    private static Vector3 MeanOverDisc()
    {
        const int rings = 2000;
        var sum = Vector3.Zero;
        for (var i = 0; i < rings; i++)
        {
            var radius = (i + 0.5f) / rings;
            sum += Sun.Limb(radius) * (2 * radius / rings);
        }
        return sum;
    }

    [Fact]
    public void The_Limb_Falls_To_0_44_Of_The_Centers_Light_In_The_Green_And_Less_In_The_Blue()
    {
        // The limb gives 0.44 of the center's in the green, as the linear law's coefficient of 0.56
        // does, the red's darker by less and the blue's by more, so the limb is the redder light.
        var (center, limb) = (Sun.Limb(0), Sun.Limb(1));
        Assert.Equal(0.44f, limb.Y / center.Y, 0.005f);
        Assert.True(limb.X / center.X > limb.Y / center.Y && limb.Y / center.Y > limb.Z / center.Z);
        Assert.True(center.Z > center.Y && center.Y > center.X, "the center is the bluer light");
        var before = center;
        for (var radius = 0.05f; radius <= 1; radius += 0.05f)
        {
            var at = Sun.Limb(radius);
            Assert.True(at.X < before.X && at.Y < before.Y && at.Z < before.Z, $"at radius {radius}");
            before = at;
        }
        Assert.Equal(limb, Sun.Limb(1.5f));
        Assert.Equal(center, Sun.Limb(-0.5f));
    }

    [Fact]
    public void The_Limb_Keeps_The_Discs_Mean_Light_In_Each_Channel()
    {
        // The profile is the disc's light over its mean, so the disc whose mean is DiscLuminance
        // gives the same light to a surface, in the same color, as a disc of one luminance.
        var mean = MeanOverDisc();
        Assert.Equal(1, mean.X, 1e-3f);
        Assert.Equal(1, mean.Y, 1e-3f);
        Assert.Equal(1, mean.Z, 1e-3f);
        var through = Sun.At(Air.ContinentalAverage, 20);
        var disc = Sun.DiscLuminance(Air.ContinentalAverage, 20) * mean * Sun.SolidAngle;
        Assert.Equal(through.Illuminance, Colorimetry.Luminance(disc), through.Illuminance * 1e-3f);
        Assert.Equal(through.Color.X, disc.X / Colorimetry.Luminance(disc), 1e-3f);
    }

    // The sun's vertical size over its horizontal that Bennett's refraction from the apparent
    // height gives, the true height of a point on the disc being its apparent height less the
    // refraction there, so the disc's height in the sky is the apparent step over the true.
    private static float BennettFlattening(float apparent)
    {
        const float step = 0.01f;
        float True(float a) => a - (1 / MathF.Tan(float.DegreesToRadians(a + 7.31f / (a + 4.4f))) / 60);
        return 1 / ((True(apparent + step) - True(apparent - step)) / (2 * step));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(0.5f)]
    [InlineData(1f)]
    [InlineData(2f)]
    [InlineData(5f)]
    public void The_Disc_Seen_Near_The_Horizon_Is_Flattened_As_Bennetts_Refraction_Gives(float apparent)
    {
        // Bennett's formula from the apparent height and Saemundsson's from the true agree within
        // a tenth of a minute, so the flattening agrees within a hundredth.
        var truly = apparent - (1 / MathF.Tan(float.DegreesToRadians(apparent + 7.31f / (apparent + 4.4f))) / 60);
        Assert.Equal(BennettFlattening(apparent), Sun.DiscFlattening(truly), 0.01f);
    }

    [Fact]
    public void The_Disc_Is_Round_High_Up_And_Flatter_The_Nearer_The_Horizon()
    {
        Assert.Equal(1, Sun.DiscFlattening(30), 2e-3f);
        Assert.Equal(1, Sun.DiscFlattening(90), 1e-4f);
        var before = 1f;
        foreach (var elevation in new[] { 20f, 10, 5, 3, 2, 1, 0.5f, 0, -0.3f })
        {
            var flat = Sun.DiscFlattening(elevation);
            Assert.True(flat <= before && flat > 0.5f, $"at {elevation} degrees, {flat}");
            before = flat;
        }
        // The sun's middle seen at the horizon, 34.5 minutes of arc under it truly.
        Assert.InRange(Sun.DiscFlattening(-34.5f / 60), 0.8f, 0.9f);
        // Colder air bends the light more and flattens the disc more.
        Assert.True(Sun.DiscFlattening(-0.3f, celsius: -20) < Sun.DiscFlattening(-0.3f));
    }

    [Fact]
    public void The_Disc_Seen_Sets_When_Its_Middle_Is_Seen_At_The_Horizon_Not_When_Its_True_Place_Is()
    {
        // Half the disc is up with its middle seen at the horizon, 34.5 minutes of arc under it
        // truly, where the round disc cut at its true height is down.
        var sunset = -34.5f / 60;
        Assert.Equal(0, Sun.DiscShare(sunset));
        Assert.Equal(0.5f, Sun.SeenDiscShare(sunset), 0.02f);
        Assert.Equal(1, Sun.SeenDiscShare(2));
        Assert.Equal(0, Sun.SeenDiscShare(-2));
        var share = 0f;
        for (var elevation = -1.5f; elevation <= 2; elevation += 0.01f)
        {
            Assert.True(Sun.SeenDiscShare(elevation) >= share, $"at {elevation} degrees");
            share = Sun.SeenDiscShare(elevation);
        }
    }
}
