using Xunit;

namespace Atmosphere.Tests;

/// <summary>
/// The light under cloud by its kind and its optical depth (<see cref="CloudLight"/>), and the
/// CIE overcast sky's luminance over the dome.
/// </summary>
public class CloudLightTests
{
    private static readonly SkyLight Sky = Skies.Earth;

    private static SkyClock Clock(float hour) =>
        new() { Latitude = 0, DayOfYear = 79, Hour = hour, MoonAgeAtStart = -79 - (hour / 24) };

    [Theory]
    [InlineData(30f, 0.526f)]
    [InlineData(60f, 0.357f)]
    public void A_Stratus_Deck_Passes_About_Half_To_A_Third_Of_The_Light_At_An_Optical_Depth_Of_30_To_60(float depth, float expected)
    {
        // The two-stream transmittance of a deck of droplets, 1 / (1 + k tau), with k set to 0.03
        // so that the module's default depth of 100 gives Kasten and Czeplak's quarter. At 30 to
        // 60 it falls inside the range of 0.3 to 0.5 the review reads for stratus, a hair over
        // at 30.
        Assert.Equal(expected, CloudLight.Transmittance(depth, 1500f), 1e-3f);
        Assert.Equal(0.25f, CloudLight.Transmittance(100f, 1500f), 1e-6f);
    }

    [Fact]
    public void A_High_Cirrus_Veil_Passes_More_Than_Nine_Tenths_Of_The_Light_At_An_Optical_Depth_Of_10()
    {
        // Ice crystals scatter nearly all they take straight on, so a veil of the Hazy preset's
        // depth loses well under a tenth of the light, where the same depth of droplets would
        // pass a quarter of it.
        Assert.True(CloudLight.Transmittance(10f, 6000f) > 0.9f);
        Assert.True(CloudLight.Transmittance(10f, 1500f) < 0.8f);
        Assert.True(CloudLight.Transmittance(100f, 6000f) > CloudLight.Transmittance(100f, 3000f));
    }

    [Fact]
    public void The_Transmittance_Falls_With_Depth_And_Runs_From_One_To_Zero()
    {
        Assert.Equal(1, CloudLight.Transmittance(0, 1500f));
        var last = 1f;
        for (var depth = 1f; depth <= 500; depth *= 2)
        {
            var t = CloudLight.Transmittance(depth, 1500f);
            Assert.InRange(t, 0f, last);
            last = t;
        }
        Assert.Equal(1, CloudLight.Transmittance(-5, 1500f));
        Assert.Throws<ArgumentOutOfRangeException>(() => CloudLight.Transmittance(float.NaN, 1500f));
        Assert.Throws<ArgumentOutOfRangeException>(() => CloudLight.Transmittance(10f, float.NaN));
    }

    [Fact]
    public void A_Thicker_Deck_Gives_A_Darker_Day_Under_The_Same_Cover()
    {
        var clear = SceneLight.At(Clock(12 - 36 / 15f), Sky);
        float Level(WeatherPreset preset) => clear.Under(WeatherConditions.Of(preset)).LevelIlluminance / clear.LevelIlluminance;
        // Each overcast kind takes the transmittance of its own depth.
        Assert.Equal(CloudLight.Transmittance(57.2f, 1100f), Level(WeatherPreset.Overcast), 1e-4f);
        Assert.Equal(CloudLight.Transmittance(484f, 500f), Level(WeatherPreset.Thunderstorm), 1e-4f);
        Assert.True(Level(WeatherPreset.Overcast) > Level(WeatherPreset.Rain));
        Assert.True(Level(WeatherPreset.Rain) > Level(WeatherPreset.Storm));
        Assert.True(Level(WeatherPreset.Storm) > Level(WeatherPreset.Thunderstorm));
    }

    [Fact]
    public void A_Cirrus_Veil_Leaves_The_Day_Nearly_As_Bright_As_The_Clear_One()
    {
        // The Hazy preset's cover of 0.35 times its veil's loss of under a tenth is a
        // fraction of a percent of the light.
        var clear = SceneLight.At(Clock(12 - 36 / 15f), Sky);
        var hazy = clear.Under(WeatherConditions.Of(WeatherPreset.Hazy));
        Assert.InRange(hazy.LevelIlluminance / clear.LevelIlluminance, 0.99f, 1f);
    }

    [Fact]
    public void A_Dense_Deck_Dims_A_Partial_Cover_More_And_A_Full_One_Hides_The_Sun_Whatever_Its_Depth()
    {
        var clear = SceneLight.At(Clock(12 - 36 / 15f), Sky);
        var thin = clear.Under(new WeatherConditions { CloudCover = 0.8f, CloudOpticalDepth = 20f });
        var thick = clear.Under(new WeatherConditions { CloudCover = 0.8f, CloudOpticalDepth = 200f });
        Assert.True(thick.LevelIlluminance < thin.LevelIlluminance);
        Assert.True(thick.Sun.Illuminance < thin.Sun.Illuminance);
        Assert.Equal(0, clear.Under(new WeatherConditions { CloudCover = 1, CloudOpticalDepth = 5f }).Sun.Illuminance);
    }

    [Fact]
    public void The_CIE_Overcast_Sky_Is_Three_Times_As_Bright_At_The_Zenith_As_At_The_Horizon()
    {
        // Moon and Spencer's overcast sky, L = Lz (1 + 2 sin h) / 3, which the CIE took as its
        // standard in 1955.
        Assert.Equal(1, CloudLight.OvercastLuminance(90f), 1e-6f);
        Assert.Equal(1f / 3, CloudLight.OvercastLuminance(0f), 1e-6f);
        Assert.Equal(2f / 3, CloudLight.OvercastLuminance(30f), 1e-6f);
        Assert.Equal(1f / 3, CloudLight.OvercastLuminance(-10f), 1e-6f);
    }

    [Fact]
    public void The_Overcast_Dome_Sums_To_Its_Illuminance_On_A_Level_Surface()
    {
        // Integrating Lz (1 + 2 sin h) / 3 times cos(zenith) over the hemisphere gives 7 pi / 9
        // times the zenith's luminance, so a ground illuminance of E gives a zenith of 9 E / 7 pi.
        const float ground = 10000;
        var zenith = CloudLight.OvercastZenithLuminance(ground);
        Assert.Equal(9 * ground / (7 * MathF.PI), zenith, 1e-3f);
        double sum = 0;
        const int steps = 4000;
        for (var i = 0; i < steps; i++)
        {
            var h = (i + 0.5) / steps * 90;
            var theta = (90 - h) * Math.PI / 180;
            sum += zenith * CloudLight.OvercastLuminance((float)h) * Math.Cos(theta) * Math.Sin(theta) * (Math.PI / 2 / steps);
        }
        Assert.Equal(ground, 2 * Math.PI * sum, ground * 1e-3);
    }
}
