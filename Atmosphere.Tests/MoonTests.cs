using Xunit;

namespace Atmosphere.Tests;

public class MoonTests
{
    [Fact]
    public void The_Full_Moon_Gives_A_Third_Of_A_Lux_And_The_Quarter_A_Tenth_Of_That()
    {
        var full = Moon.OutsideIlluminance(0);
        Assert.Equal(0.313f, full, 0.002f);
        Assert.InRange(Moon.OutsideIlluminance(90) / full, 0.07f, 0.12f);
        Assert.True(Moon.OutsideIlluminance(180) < 1e-3f);
    }

    [Fact]
    public void The_Moons_Light_Outside_The_Air_Is_The_Suns_Times_The_Discs_Reflectance()
    {
        // Kieffer and Stone's ROLO model (2005) gives the lunar disc's reflectance in its bands, a
        // line in its logarithm from 0.09 at 400 nm to 0.15 at 700, so the moon's light in each
        // band is the sun's times that line, scaled to the moon's illuminance by its phase.
        var spectrum = Spectrum.Light;
        foreach (var phaseAngle in new[] { 0f, 60f })
        {
            var moon = Moon.Outside(phaseAngle);
            Assert.Equal(Moon.OutsideIlluminance(phaseAngle), Colorimetry.Luminance(spectrum.ToLinearSrgb(moon)), Moon.OutsideIlluminance(phaseAngle) * 1e-4f);
            var (red, blue) = (spectrum.Count - 2, 2);
            var expected = MathF.Exp(0.1634f * (spectrum.Centers[red] - spectrum.Centers[blue]) / 100);
            Assert.Equal(expected, moon[red] / spectrum.SunLight[red] / (moon[blue] / spectrum.SunLight[blue]), expected * 0.01f);
        }
    }

    [Theory]
    [InlineData(10f)]
    [InlineData(30f)]
    [InlineData(90f)]
    public void The_Moon_Dims_Through_The_Air_As_The_Sun_Does_And_Is_Redder(float elevation)
    {
        // The air takes the moon's light band by band as it takes the sun's, so its share differs
        // from the sun's by the moon's redder light alone, which the air lets through more of, 1.0%
        // more at 10 degrees and 0.2% overhead, and the moon stays the redder, 3,501 K against the
        // sun's 3,963 at 10 degrees and 4,574 against 5,398 overhead (dotnet test
        // Atmosphere.Tests).
        var moon = Moon.At(Air.Earth, elevation, 0);
        var sun = Sun.At(Air.Earth, elevation);
        var (moonShare, sunShare) = (moon.Illuminance / Moon.OutsideIlluminance(0), sun.Illuminance / Sun.OutsideIlluminance);
        Assert.InRange(moonShare / sunShare, 1, 1.03f);
        Assert.True(moon.Temperature < sun.Temperature - 300, $"at {elevation} degrees the moon is {moon.Temperature} K and the sun {sun.Temperature}");
    }

    [Fact]
    public void The_Moonlit_Sky_Is_The_Sunlit_Skys_Times_The_Moons_Light_Over_The_Suns_And_Redder()
    {
        // The sky's light lies in the blue bands, where the moon's light is the less against the
        // sun's, so the moonlit sky is 0.982 of the sunlit sky's by the moon's lux over the sun's
        // and 13,346 K where the sunlit is 26,272, the light 29 degrees high (dotnet test
        // Atmosphere.Tests).
        var sky = Skies.Earth;
        var toward = new System.Numerics.Vector3(MathF.Cos(0.5f), MathF.Sin(0.5f), 0);
        var (sunlit, moonlit) = (sky.GroundIlluminance(toward), sky.GroundIlluminanceBy(Moon.Outside(0), toward, 0));
        var share = Colorimetry.Luminance(moonlit) / Colorimetry.Luminance(sunlit) / (Moon.OutsideIlluminance(0) / Sun.OutsideIlluminance);
        Assert.InRange(share, 0.98f, 1);
        Assert.True(Colorimetry.TemperatureOf(moonlit) < Colorimetry.TemperatureOf(sunlit) - 1_000);
    }

    [Fact]
    public void The_Full_Moons_Disc_Of_Half_A_Degree_Shows_4_900_Candelas_A_Square_Meter()
    {
        Assert.Equal(6.43e-5f, Moon.SolidAngle, 0.02e-5f);
        Assert.Equal(4_870f, Moon.LitLuminance(0), 50f);
        Assert.Equal(0.5f, Moon.LitShare(90), 1e-5f);
    }

    [Fact]
    public void The_Earth_Lights_The_New_Moons_Dark_Part_By_8e_5_Of_The_Full_Moons_Luminance_And_None_When_Full()
    {
        Assert.Equal(8e-5f, Moon.EarthshineLuminance(180) / Moon.LitLuminance(0), 1e-7f);
        Assert.Equal(0f, Moon.EarthshineLuminance(0), 1e-9f);
    }

    [Fact]
    public void The_Earths_Phase_Function_Is_A_Lambert_Spheres_One_Third_At_The_Half_Moon()
    {
        // The sphere's law, (sin b + (pi - b) cos b) / pi at the earth's phase angle b, is 1 at 0,
        // 1/pi at 90 degrees and 0 at 180, and falls the whole way between.
        Assert.Equal(1f, Moon.EarthPhaseFunction(180), 1e-6f);
        Assert.Equal(1 / MathF.PI, Moon.EarthPhaseFunction(90), 1e-6f);
        Assert.Equal(0f, Moon.EarthPhaseFunction(0), 1e-6f);
        Assert.Equal(0.7554f, Moon.EarthPhaseFunction(135), 1e-3f);
        var before = 0f;
        for (var angle = 1f; angle <= 180; angle++)
        {
            var share = Moon.EarthPhaseFunction(angle);
            Assert.True(share >= before, $"at {angle} degrees");
            before = share;
        }
    }

    [Fact]
    public void The_Half_Moons_Dark_Part_Is_14_9_Magnitudes_A_Square_Arcsecond_As_Bazzon_And_Others_Quote()
    {
        // At 90 degrees the dark part is 0.124 candelas a square meter, 14.85 magnitudes in V with
        // 1.08e5 candelas a square meter for 0 magnitudes a square arcsecond, against the 14.9
        // quoted for the earthshine at the half moon, 400 to 700 nm (dotnet test Atmosphere.Tests).
        var magnitude = -2.5f * MathF.Log10(Moon.EarthshineLuminance(90) / 1.08e5f);
        Assert.Equal(14.9f, magnitude, 0.1f);
        // The dark part of a crescent at 135 degrees, 0.295, is 1,300 times the moonless night's
        // glow of 2.26e-4, so the glow does not hide it.
        Assert.True(Moon.EarthshineLuminance(135) > 1000 * Night.SkyLuminance);
    }

    [Fact]
    public void The_Moons_Disc_Is_Lit_By_The_Phases_Share_And_Dark_Beyond_The_Terminator()
    {
        const float step = 0.004f;
        foreach (var angle in new[] { 0f, 45, 90, 135, 180 })
        {
            var (on, lit) = (0f, 0f);
            var light = 0f;
            for (var x = -1f; x <= 1; x += step)
                for (var y = -1f; y <= 1; y += step)
                {
                    var luminance = Moon.DiscLuminance(angle, x, y);
                    if (luminance == 0) continue;
                    on++;
                    light += luminance;
                    if (luminance == Moon.LitLuminance(angle)) lit++;
                }
            Assert.Equal(Moon.LitShare(angle), lit / on, 2e-3f);
            // The disc's light over its solid angle is the moon's illuminance and the dark part's.
            var expected = Moon.LitLuminance(angle) * Moon.LitShare(angle) + Moon.EarthshineLuminance(angle) * (1 - Moon.LitShare(angle));
            Assert.Equal(expected, light / on, expected * 5e-3f);
        }
        Assert.Equal(0, Moon.DiscLuminance(90, 1.01f, 0));
        Assert.Equal(0, Moon.DiscLuminance(90, 0.8f, 0.8f));
        // The lit limb is on the +x side and the dark on the -x, whose edge shows the earthshine.
        Assert.Equal(Moon.LitLuminance(135), Moon.DiscLuminance(135, 0.9f, 0));
        Assert.Equal(Moon.EarthshineLuminance(135), Moon.DiscLuminance(135, -0.9f, 0));
        Assert.Equal(Moon.EarthshineLuminance(135), Moon.DiscLuminance(135, 0, 0));
    }

    [Fact]
    public void A_Moonless_Sky_Gives_Less_Than_A_Thousandth_Of_A_Lux() => Assert.InRange(Night.SkyIlluminance, 5e-4f, 1e-3f);

    [Fact]
    public void A_Moonless_Nights_Own_Glow_Has_The_Color_Of_A_Dark_Skys_Measured_B_Minus_V()
    {
        // Benn and Ellison (1998) measured the dark sky over La Palma at B 22.7 and V 21.9
        // magnitudes a square arcsecond, a B-V of 0.8, redder than the sun's 0.65, where white
        // light would be the night's color with none of the airglow's red in it.
        Assert.Equal(Stars.Temperature(0.8f), Colorimetry.TemperatureOf(Night.SkyColor), 150f);
        Assert.Equal(1, Colorimetry.Luminance(Night.SkyColor), 1e-4f);
        var night = SceneLight.At(new SkyClock { Latitude = 0, DayOfYear = 79, Hour = 0, MoonAgeAtStart = -79 }, Skies.Earth);
        Assert.Equal(Stars.Temperature(0.8f), Colorimetry.TemperatureOf(night.SkyIlluminance), 150f);
    }
}
