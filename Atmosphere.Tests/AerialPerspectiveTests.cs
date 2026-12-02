using System.Numerics;
using Xunit;

namespace Atmosphere.Tests;

/// <summary>
/// The air's part in how a thing is seen at a distance (<see cref="SkyLight.AerialPerspective"/>),
/// along the ground by Koschmieder's law through <see cref="Haze"/> and along a way that climbs by
/// the transmittance table's two readings a reader of the README's section divides.
/// </summary>
public class AerialPerspectiveTests
{
    private static readonly Vector3 Sun = Toward(30);

    private static Vector3 Toward(float height)
    {
        var r = float.DegreesToRadians(height);
        return new Vector3(MathF.Cos(r), MathF.Sin(r), 0);
    }

    [Theory]
    [InlineData(25f)]
    [InlineData(1_000f)]
    [InlineData(5_000f)]
    public void Along_The_Ground_The_Air_Hides_What_Haze_Says_Within_Three_Percent_Of_It(float distance)
    {
        // Haze reads the air at the ground in the green channel's 550 nm, and the march reads it by
        // bands turned into sRGB, whose green takes some of the neighbors, which is the whole of
        // their difference over a way short enough for the planet's curve to lift it little.
        foreach (var air in new[] { Air.Earth, Air.ContinentalAverage })
        {
            var hidden = Vector3.One - Skies.Of(air).AerialPerspective(Vector3.UnitZ, Sun, 0, distance).Through;
            var share = Haze.Share(air, distance);
            Assert.True(MathF.Abs(hidden.Y - share.Y) <= 0.03f * share.Y, $"{distance} m hides {hidden.Y} where Haze says {share.Y}");
            Assert.True(hidden.X < hidden.Y && hidden.Y < hidden.Z, $"the haze at {distance} m is {hidden}");
        }
    }

    [Fact]
    public void An_Ordinary_Days_Air_Passes_A_Fiftieth_Of_A_Things_Light_At_Its_Visibility()
    {
        // Koschmieder's law is that a black thing's contrast falls to 2% at the visibility,
        // 44 km here, in air alike all the way. A level way climbs 150 m in that, into air a
        // little thinner, and the band's colors add a little, so the fiftieth holds within a fifth.
        var air = Air.ContinentalAverage;
        var through = Skies.Of(air).AerialPerspective(Vector3.UnitZ, Sun, 0, Haze.Visibility(air)).Through;
        Assert.InRange(through.Y, 0.016f, 0.024f);
    }

    [Fact]
    public void The_Earths_Clear_Air_Keeps_Twice_The_Fiftieth_At_Its_Visibility_Since_A_Level_Way_Climbs_Out_Of_It()
    {
        // Over 178 km the planet's curve lifts a level way 2.5 km, into air whose aerosols are a
        // fifth of the ground's, so Haze, which reads the ground's air all the way, hides more.
        var air = Air.Earth;
        var through = Skies.Of(air).AerialPerspective(Vector3.UnitZ, Sun, 0, Haze.Visibility(air)).Through;
        Assert.InRange(through.Y, 0.03f, 0.05f);
        Assert.True(through.Y > 1.5f * Haze.Transmittance(air, Haze.Visibility(air)).Y);
    }

    [Theory]
    [InlineData(10f)]
    [InlineData(30f)]
    [InlineData(90f)]
    public void A_Way_Ten_Degrees_Up_Or_More_Is_The_Transmittance_Table_Read_At_Its_Two_Ends_And_Divided_Within_One_And_A_Half_Percent(float elevation)
    {
        // The share through the way from p0 to p1 is the share from p0 to the top of the air over
        // the share from p1 to it, so a reader of the tables needs no march. Within a few degrees
        // of the horizon and the first kilometers the two readings are of nearly the same cell
        // of a table whose rows and columns are far apart where the share falls quickly, and the
        // quotient errs by up to seven in a hundred of a thing's light, so the march is read there.
        foreach (var air in new[] { Air.Earth, Air.ContinentalAverage })
        {
            var sky = Skies.Of(air);
            var view = Toward(elevation);
            foreach (var distance in new[] { 1_000f, 10_000, 50_000, 200_000 })
            {
                var march = sky.AerialPerspective(view, Sun, 0, distance).Through;
                var read = ReadThrough(sky.Tables, view, 0, distance);
                for (var c = 0; c < 3; c++)
                    Assert.True(MathF.Abs(read[c] - march[c]) <= 0.015f * march[c] + 1e-3f,
                        $"{elevation} degrees up for {distance} m reads {read} where the march gives {march}");
            }
        }
    }

    [Fact]
    public void A_Way_Within_A_Few_Degrees_Of_The_Horizon_Divided_From_The_Table_Errs_By_More_Than_The_March_Does()
    {
        // The limit the test above leaves out, kept as a fact of the tables: a kilometer along a
        // way a degree up in an ordinary day's air the quotient keeps 0.845 of a thing's light
        // where the march keeps 0.914, so the README sends such a way to the march.
        var (sky, view) = (Skies.ContinentalAverage, Toward(1));
        var march = sky.AerialPerspective(view, Sun, 0, 1_000).Through.Y;
        var read = ReadThrough(sky.Tables, view, 0, 1_000).Y;
        Assert.InRange(march - read, 0.04f, 0.1f);
    }

    [Theory]
    [InlineData(60f)]
    [InlineData(10f)]
    public void A_Way_To_The_Top_Of_The_Air_Keeps_What_The_Suns_Light_Keeps_Through_It_And_Gives_The_Skys_Luminance(float elevation)
    {
        foreach (var air in new[] { Air.Earth, Air.ContinentalAverage })
        {
            var sky = Skies.Of(air);
            var view = Toward(elevation);
            var whole = sky.AerialPerspective(view, Sun, 0, 1e7f);
            var kept = air.Transmittance(0, view.Y);
            Assert.True(Vector3.Distance(whole.Through, kept) <= 0.002f, $"{whole.Through} against {kept}");
            Assert.Equal(sky.Luminance(view, Sun), whole.Light);
        }
    }

    [Fact]
    public void The_Light_Grows_And_The_Share_Falls_With_Distance_And_None_Of_It_Is_Negative()
    {
        var sky = Skies.ContinentalAverage;
        var (light, through) = (0f, 1f);
        foreach (var distance in new[] { 0f, 50, 500, 5_000, 50_000, 500_000 })
        {
            var read = sky.AerialPerspective(Toward(10), Sun, 0, distance);
            Assert.True(read.Light.Y >= light && read.Through.Y <= through, $"at {distance} m");
            Assert.True(read.Through.X >= 0 && read.Through.Y >= 0 && read.Through.Z >= 0, $"at {distance} m the share is {read.Through}");
            (light, through) = (read.Light.Y, read.Through.Y);
        }
        Assert.Equal(new Aerial(Vector3.Zero, Vector3.One), sky.AerialPerspective(Toward(10), Sun, 0, 0));
        Assert.Equal(new Aerial(Vector3.Zero, Vector3.One), sky.AerialPerspective(Toward(10), Sun, 0, -5));
    }

    [Fact]
    public void A_Way_Down_Ends_At_The_Ground_And_Takes_None_Of_The_Grounds_Light()
    {
        // From 1,000 m looking 30 degrees down the ground is some 2,000 m off; a longer distance is
        // that far, and the ground's own light, which Luminance adds, is left to the engine's own
        // drawing of the ground.
        var (sky, view) = (Skies.Earth, Toward(-30));
        var atGround = sky.AerialPerspective(view, Sun, 1_000, sky.Air.Distances(1_000, view.Y).Ground!.Value);
        Assert.Equal(atGround, sky.AerialPerspective(view, Sun, 1_000, 90_000));
        Assert.True(atGround.Light.Y < sky.Luminance(view, Sun, 1_000).Y);
    }

    [Fact]
    public void A_Thing_Is_Its_Light_Times_The_Share_Plus_The_Airs_Light()
    {
        var read = Skies.Earth.AerialPerspective(Toward(5), Sun, 0, 20_000);
        var thing = new Vector3(100, 50, 20);
        Assert.Equal(thing * read.Through + read.Light, read.Over(thing));
    }

    // The README's reading of a way that climbs from altitude meters over distance meters, the
    // transmittance table read at the way's start and at its end and the first divided by the
    // second in each lane, the sun's light through it turned into channels and over the sun's.
    private static Vector3 ReadThrough(SkyTables t, Vector3 view, float altitude, float distance)
    {
        double R = t.PlanetRadius, r = R + altitude;
        var p = new Vector3(0, (float)r, 0) + view * distance;
        var size = p.Length();
        var (end, cosEnd) = (size - (float)R, Vector3.Dot(p / size, view));
        var (kept, white) = (Vector3.Zero, Vector3.Zero);
        foreach (var lane in t.Lanes)
        {
            var (start, finish) = (Table(lane, t.Top, altitude, view.Y), Table(lane, t.Top, end, cosEnd));
            var through = new Vector3(start.X / finish.X, start.Y / finish.Y, start.Z / finish.Z);
            var m = lane.ToLinearSrgb.Span;
            static Vector3 Rgb(ReadOnlySpan<float> m, Vector3 l) =>
                new(m[0] * l.X + m[1] * l.Y + m[2] * l.Z, m[3] * l.X + m[4] * l.Y + m[5] * l.Z, m[6] * l.X + m[7] * l.Y + m[8] * l.Z);
            kept += Rgb(m, lane.Sun * through);
            white += Rgb(m, lane.Sun);
        }
        return kept / white;
    }

    private static Vector3 Table(SkyLaneTables lane, float top, float altitude, float cosine)
    {
        var (rows, columns) = (lane.TransmittanceHeights, lane.TransmittanceAngles);
        var row = MathF.Sqrt(Math.Clamp(altitude / top, 0, 1)) * (rows - 1);
        var column = (Math.Clamp(cosine, -1, 1) + 1) / 2 * (columns - 1);
        var (r0, c0) = ((int)row, (int)column);
        var (r1, c1) = (Math.Min(r0 + 1, rows - 1), Math.Min(c0 + 1, columns - 1));
        var (fr, fc) = (row - r0, column - c0);
        return Vector3.Lerp(Vector3.Lerp(Cell(lane, r0, c0), Cell(lane, r0, c1), fc), Vector3.Lerp(Cell(lane, r1, c0), Cell(lane, r1, c1), fc), fr);
    }

    private static Vector3 Cell(SkyLaneTables lane, int r, int c)
    {
        var table = lane.Transmittance.Span;
        var at = 3 * (r * lane.TransmittanceAngles + c);
        return new Vector3(table[at], table[at + 1], table[at + 2]);
    }
}
