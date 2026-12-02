using System.Numerics;
using Xunit;

namespace Atmosphere.Tests;

/// <summary>
/// The day's look (<see cref="LookCycle.Day"/>) read against the light the module gives by the
/// sun's height, the sun's own and the sun's and the sky's together on a level surface. The look's
/// keys are a design with no published figure to read them against, so these state what the light
/// does by height and where the look follows it and where it does not, as the sheet of the looks
/// by height draws them.
/// </summary>
public class LookByHeightTests
{
    // The sun's and the sky's light on a level surface in the Earth's air, the sun's disc cut at
    // its true height as SceneLight cuts it.
    private static Vector3 Level(float elevation)
    {
        var r = float.DegreesToRadians(elevation);
        var sun = Sun.At(Air.Earth, elevation);
        return sun.Color * (sun.Illuminance * MathF.Max(MathF.Sin(r), 0) * Sun.DiscShare(elevation))
            + Skies.Earth.GroundIlluminance(new Vector3(MathF.Cos(r), MathF.Sin(r), 0));
    }

    private static float RedOverBlue((float R, float G, float B) tint) => tint.R / tint.B;

    private static float Chromaticity(Vector3 light)
    {
        var xyz = Colorimetry.ToXyz(light);
        return xyz.X / (xyz.X + xyz.Y + xyz.Z);
    }

    [Fact]
    public void The_Daylights_Temperature_Is_Lowest_Between_7_And_13_Degrees_And_Rises_Toward_Noon()
    {
        // The level light is warmest at about 10 degrees, 5,469 K, against 5,769 K at 5 degrees
        // and 5,806 K at 60, and by 2 degrees the sky's blue has made it 7,203 K, so the light is
        // warmest well above the 2 degrees the look is warmest at (dotnet test Atmosphere.Tests).
        var (lowest, at) = (float.MaxValue, 0f);
        for (var elevation = 5f; elevation <= 60; elevation += 0.5f)
        {
            var kelvin = Colorimetry.TemperatureOf(Level(elevation));
            if (kelvin < lowest) (lowest, at) = (kelvin, elevation);
        }
        Assert.InRange(at, 7f, 13f);
        Assert.InRange(lowest, 5_400, 5_550);
        Assert.InRange(Colorimetry.TemperatureOf(Level(2)), 7_000, 7_400);
    }

    [Fact]
    public void The_Look_Warms_As_The_Suns_Own_Light_Does_From_30_Degrees_To_2()
    {
        var day = LookCycle.Day();
        var (kelvin, warmth) = (float.MaxValue, 0f);
        foreach (var elevation in new[] { 30f, 20, 10, 8, 5, 2 })
        {
            var sun = Sun.At(Air.Earth, elevation).Temperature;
            var tint = RedOverBlue(day.At(elevation).Tint);
            Assert.True(sun < kelvin && tint >= warmth, $"at {elevation} degrees, the sun {sun} K and the look {tint}");
            (kelvin, warmth) = (sun, tint);
        }
        Assert.Equal(2f, day.Keys.MaxBy(key => RedOverBlue(key.Look.Tint)).Degrees);
        Assert.InRange(Sun.At(Air.Earth, 2).Temperature, 2_200, 2_400);
    }

    [Fact]
    public void The_Look_Cools_From_6_Degrees_Down_To_18_As_The_Lights_Chromaticity_Falls()
    {
        var day = LookCycle.Day();
        var (x, warmth) = (float.MaxValue, float.MaxValue);
        foreach (var elevation in new[] { -6f, -9, -12, -15, -18 })
        {
            var (here, tint) = (Chromaticity(Level(elevation)), RedOverBlue(day.At(elevation).Tint));
            Assert.True(here < x && tint < warmth, $"at {elevation} degrees, x {here} and the look {tint}");
            (x, warmth) = (here, tint);
        }
    }

    [Fact]
    public void The_Seen_Discs_Cut_Leaves_Out_Under_Half_A_Percent_Of_The_Sunsets_Light()
    {
        // The seen disc's direct light at the apparent sunset, a true 34.5 minutes of arc under,
        // is bounded by the sun's light on a surface facing it times the sine of the seen disc's
        // top over the horizon, half its flattened height, times the share seen, some 2.6 lux
        // against 0.88 by the item's sheet of the sun's limb, on the sky's 767 lux.
        var sunset = -34.5f / 60;
        var sun = Sun.Through(Air.Earth, Sun.Outside, 0);
        var top = float.DegreesToRadians(Sun.DiscFlattening(sunset) * Sun.AngularDiameter / 2);
        var bound = sun.Illuminance * MathF.Sin(top) * Sun.SeenDiscShare(sunset);
        var level = Level(sunset);
        Assert.Equal(0, Sun.DiscShare(sunset));
        Assert.InRange(Colorimetry.Luminance(level), 760, 775);
        Assert.InRange(bound / Colorimetry.Luminance(level), 0.002f, 0.005f);
        var with = level + (sun.Color * bound);
        Assert.InRange(MathF.Abs(Chromaticity(with) - Chromaticity(level)), 0f, 0.0015f);
    }
}
