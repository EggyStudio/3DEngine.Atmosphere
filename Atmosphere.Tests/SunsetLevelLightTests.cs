using System.Numerics;
using Xunit;

namespace Atmosphere.Tests;

public class SunsetLevelLightTests
{
    // The sun's true height when its middle is seen at the horizon, 34.5 minutes of arc under it,
    // which a published sunset is, and the end of civil twilight.
    private const float ApparentSunset = -34.5f / 60, CivilEnd = -6;

    // The evenings' bins as Spitschan, Aguirre, Brainard and Sweeney (2016) give them, the height,
    // the mean x and y and the tolerance the evenings' test holds each to.
    private static readonly (float Height, float X, float Y, float Tolerance)[] Bins =
        [(0, 0.276f, 0.295f, 0.01f), (-3, 0.262f, 0.278f, 0.025f), (-6, 0.235f, 0.242f, 0.01f)];

    // A sky of an air whose light scattered more than once can be weighed, the table's logarithm
    // shifted by the weight's, so the sky's single scattering stays as it is made and the rest is
    // the weight times what the series gives. A weight of 0 leaves the single scattering alone.
    private sealed class Weighed
    {
        private readonly SkyLight _sky;
        private readonly Vector3[][] _kept;

        public Weighed(Air air)
        {
            Air = air;
            _sky = new SkyLight(air);
            _kept = [.. _sky.Lanes.Select(lane => (Vector3[])lane.ScatteredTable.Clone())];
        }

        public Air Air { get; }

        public void Weigh(float weight)
        {
            for (var lane = 0; lane < _kept.Length; lane++)
            {
                var table = _sky.Lanes[lane].ScatteredTable;
                for (var i = 0; i < table.Length; i++)
                    table[i] = weight == 0 ? new Vector3(-80) : _kept[lane][i] + new Vector3(MathF.Log(weight));
            }
        }

        // The sky's light on a level surface, and the sun's by the round disc's share.
        public (float Sky, float Sun, float X, float Y) At(float elevation)
        {
            var r = float.DegreesToRadians(elevation);
            var sky = _sky.Illuminance(new Vector3(MathF.Cos(r), MathF.Sin(r), 0));
            var sun = Sun.At(Air, elevation);
            var direct = sun.Illuminance * MathF.Max(MathF.Sin(r), 0) * Sun.DiscShare(elevation);
            var xyz = Colorimetry.ToXyz(sky + sun.Color * direct);
            var sum = xyz.X + xyz.Y + xyz.Z;
            return (Colorimetry.Luminance(sky), direct, xyz.X / sum, xyz.Y / sum);
        }

        public bool InBins() => Bins.All(bin =>
        {
            var (_, _, x, y) = At(bin.Height);
            return MathF.Abs(x - bin.X) <= bin.Tolerance && MathF.Abs(y - bin.Y) <= bin.Tolerance;
        });
    }

    [Fact]
    public void The_Single_Scattering_Carries_The_Over_At_The_Sunset_And_The_End_Of_Civil_Twilight()
    {
        // Through the Earth's clear air the level light at the apparent sunset is 767 lux, of which
        // the sun's disc gives none cut round, the sky's light scattered once 622 and the light
        // scattered more than once as the module weighs it 145, and at the end of civil twilight
        // 6.66 lux, of which 4.71 is scattered once and 1.96 more than once. The published 400
        // and 442 lux and 3.4 lux are the sources' own, so the single scattering alone is 1.41 to
        // 1.55 times the sunset's and 1.38 times the twilight's (dotnet test Atmosphere.Tests).
        var earth = new Weighed(Air.Earth);
        earth.Weigh(1);
        var (sunset, civil) = (earth.At(ApparentSunset), earth.At(CivilEnd));
        Assert.Equal(0, sunset.Sun);
        Assert.Equal(0, civil.Sun);
        earth.Weigh(0);
        var (alone, aloneCivil) = (earth.At(ApparentSunset).Sky, earth.At(CivilEnd).Sky);
        Assert.Equal(622, alone, 622 * 0.02f);
        Assert.Equal(145, sunset.Sky - alone, 145 * 0.03f);
        Assert.Equal(4.71f, aloneCivil, 4.71f * 0.02f);
        Assert.Equal(1.96f, civil.Sky - aloneCivil, 1.96f * 0.03f);
        Assert.InRange(alone / sunset.Sky, 0.79f, 0.83f);
        Assert.InRange(aloneCivil / civil.Sky, 0.68f, 0.72f);
        foreach (var source in new[] { 400f, 442f })
            Assert.True(alone > 1.4f * source, $"{alone} lux against {source}");
        Assert.True(aloneCivil > 1.35f * 3.4f, $"{aloneCivil} lux against 3.4");
    }

    [Fact]
    public void Neither_The_Ozone_Column_Nor_The_First_Orders_Weight_Brings_Both_Heights_Within_A_Quarter_Of_The_Sources_With_The_Evenings_Inside()
    {
        // Within a quarter is 0.75 to 1.25 times a published figure, so at most 500 lux at the
        // sunset against 400 and 4.25 at the end of civil twilight against 3.4, each held 2% wider
        // so that the processors' sums do not tip a reading on the edge. Over ozone columns
        // of 300 to 450 Dobson units, the clear day's 300 and the evenings' fit of 360 among them,
        // and the weight of the light scattered more than once from 1 to 0, the only reading with
        // the evenings' bins at 0, 3 and 6 down inside their tolerance and both heights within a
        // quarter is 450 units with the multiple scattering left out, 499.6 lux and 3.45. The
        // lowest sunset a column of 420 or fewer gives with the bins inside is 552 lux, with the
        // weight at a quarter, 1.38 times the 400 (dotnet test Atmosphere.Tests).
        var within = new List<(float Ozone, float Weight)>();
        var lowest = float.MaxValue;
        foreach (var ozone in new[] { 300f, 360, 420, 450 })
        {
            var sky = new Weighed(Air.Earth with { OzoneColumn = ozone });
            foreach (var weight in new[] { 1f, 0.75f, 0.5f, 0.25f, 0 })
            {
                sky.Weigh(weight);
                var (sunset, civil) = (sky.At(ApparentSunset).Sky, sky.At(CivilEnd).Sky);
                var inside = sky.InBins();
                if (inside && ozone <= 420)
                    lowest = MathF.Min(lowest, sunset);
                if (inside && sunset <= 500 * 1.02f && civil <= 4.25f * 1.02f)
                    within.Add((ozone, weight));
            }
        }
        Assert.Equal([(450f, 0f)], within);
        Assert.InRange(lowest, 540, 565);
    }

    [Fact]
    public void A_Haze_Of_3_2_Reaches_A_Quarter_Of_The_Sources_Lux_With_The_Evenings_At_The_Edge_Of_Their_Spread()
    {
        // The Earth's air at the turbidity of 3.2, a haze above the ordinary day's 2.392 that the
        // Earth's 1.09 is not, gives 493 lux at the sunset and 4.21 at the end of civil twilight,
        // 1.23 and 1.24 times the sources', and its chromaticity at 0 down is 0.2694, 0.2847
        // against the evenings' 0.276, 0.295 within 0.01, so its y lies 0.0003 outside the spread
        // and the bins at 3 and 6 down hold. Between 3.0 and 3.1 the lux is over a quarter and
        // the y inside, and from 3.1 to 3.2 the lux is within and the y out, so no one haze has
        // both (dotnet test Atmosphere.Tests).
        var hazy = new Weighed(Air.Earth.WithTurbidity(3.2f));
        hazy.Weigh(1);
        var (sunset, civil) = (hazy.At(ApparentSunset).Sky, hazy.At(CivilEnd).Sky);
        Assert.InRange(sunset / 400, 1.2f, 1.25f);
        Assert.InRange(civil / 3.4f, 1.2f, 1.25f);
        var bin = hazy.At(0);
        Assert.InRange(MathF.Abs(bin.Y - 0.295f), 0.0100f, 0.0108f);
        var (_, _, x3, y3) = hazy.At(-3);
        var (_, _, x6, y6) = hazy.At(-6);
        Assert.True(MathF.Abs(x3 - 0.262f) <= 0.025f && MathF.Abs(y3 - 0.278f) <= 0.025f);
        Assert.True(MathF.Abs(x6 - 0.235f) <= 0.01f && MathF.Abs(y6 - 0.242f) <= 0.01f);
        var clear = new Weighed(Air.Earth.WithTurbidity(3f));
        clear.Weigh(1);
        Assert.True(clear.InBins());
        Assert.True(clear.At(ApparentSunset).Sky / 400 > 1.25f);
    }
}
