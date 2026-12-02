using System.Numerics;

namespace Atmosphere;

/// <summary>
/// The light of the sun or the moon where it reaches a place, its illuminance on a surface facing
/// it, its color and that color's temperature.
/// </summary>
/// <param name="Illuminance">Lux on a surface facing the light, 0 where it is below the
/// horizon.</param>
/// <param name="Color">The light's color in linear sRGB at a luminance of 1, so the illuminance
/// carries all of its strength.</param>
/// <param name="Temperature">The color's correlated color temperature in kelvin, 0 where the light
/// is out.</param>
public readonly record struct CelestialLight(float Illuminance, Vector3 Color, float Temperature);

/// <summary>The sun's light outside the air and where it reaches the ground through it.</summary>
/// <remarks>
/// Outside the air the sun gives the same light at every height over the horizon, the luminous
/// solar constant of 133,800 lux Darula, Kittler and Gueymard give (2005), in the color of its
/// measured spectrum, some 5,900 K. Through the air the molecules take more of its blue than of its
/// red and the way through grows long as the sun sinks, so the light that reaches the ground dims
/// and warms toward the horizon, the air taking it wavelength by wavelength.
/// </remarks>
public static class Sun
{
    /// <summary>The sun's illuminance outside the air in lux on a surface facing it.</summary>
    public const float OutsideIlluminance = 133_800;

    /// <summary>
    /// The sun's effective temperature in kelvin, the black body's that sends out as much power a
    /// square meter as it does, its light's color being its spectrum's.
    /// </summary>
    public const float Temperature = 5_772;

    /// <summary>
    /// The sun's light outside the air in linear sRGB, its luminance in lux, its color its measured
    /// spectrum's.
    /// </summary>
    public static Vector3 Outside { get; } = Spectrum.Light.ToLinearSrgb(Spectrum.Light.SunLight);

    /// <summary>
    /// How wide the sun's disc looks from the earth, in degrees, its mean of 0.533.
    /// </summary>
    public const float AngularDiameter = 0.533f;

    /// <summary>The solid angle of the sun's disc, in steradians, 6.8e-5.</summary>
    public static float SolidAngle { get; } = 2 * MathF.PI * (1 - MathF.Cos(float.DegreesToRadians(AngularDiameter / 2)));

    /// <summary>
    /// The sun's light at <paramref name="altitude"/> meters through <paramref name="air"/>, with
    /// the sun <paramref name="elevation"/> degrees over the horizon there.
    /// </summary>
    /// <remarks>
    /// The sun is taken as a point, so it is out from the moment its middle meets the ground's
    /// horizon, and the light scattered toward the place by the sky above is the sky's
    /// (<see cref="SkyLight"/>), none of it counted here. An engine that lets the light go as the
    /// disc sets multiplies it by <see cref="DiscShare"/>.
    /// </remarks>
    public static CelestialLight At(Air air, float elevation, float altitude = 0) => Through(air, Outside, elevation, altitude);

    /// <summary>
    /// The luminance of the sun's disc in candelas a square meter at <paramref name="altitude"/>
    /// meters through <paramref name="air"/>, the sun <paramref name="elevation"/> degrees over the
    /// horizon, in linear sRGB whose luminance is the disc's, about 1.3e9 under a high sun.
    /// </summary>
    /// <remarks>
    /// The light of <see cref="At"/> spread over <see cref="SolidAngle"/>, alike over the disc.
    /// While the disc sets, its part still up is taken through the air along the horizon, and the
    /// part below is the engine's to hide by <see cref="DiscShare"/>; once all of it is down it is
    /// none.
    /// </remarks>
    public static Vector3 DiscLuminance(Air air, float elevation, float altitude = 0)
    {
        if (DiscShare(elevation) <= 0) return Vector3.Zero;
        var light = Through(air, Outside, MathF.Max(elevation, 0), altitude);
        return light.Color * (light.Illuminance / SolidAngle);
    }

    /// <summary>
    /// The linear limb darkening law's coefficient in each channel of linear sRGB, 0.50 in the red,
    /// 0.56 in the green and 0.64 in the blue, the disc's light at a point being
    /// 1 - u (1 - cos), the angle taken at the sun's surface, over the center's.
    /// </summary>
    /// <remarks>
    /// The green's 0.56 is the limb's 0.44 of the center's light that the module's review gives,
    /// taken as stated. The red's and the blue's are that scaled by the ratios a gray atmosphere
    /// of <see cref="Temperature"/> gives, Eddington's temperature by depth with Planck's law at
    /// 610, 540 and 460 nm, whose disc-mean over center gives a linear coefficient 0.90 as large
    /// in the red and 1.15 times in the blue. The scale is the model's and the level is the
    /// review's, so neither is a published table of the sun's by wavelength, Neckel and Labs's of
    /// 1994, which the module does not hold.
    /// </remarks>
    public static Vector3 LimbCoefficients { get; } = new(0.50f, 0.56f, 0.64f);

    /// <summary>
    /// The sun's luminance at <paramref name="radius"/> of the disc's, 0 at its middle and 1 at its
    /// edge, over the disc's mean in each channel, so <see cref="DiscLuminance"/> times it is the
    /// luminance there.
    /// </summary>
    /// <remarks>
    /// The center is the brighter and bluer light and the limb the dimmer and redder, 0.44 of the
    /// center's in the green and 0.36 in the blue, as <see cref="LimbCoefficients"/> give it. The
    /// profile's mean over the disc's area is 1 in each channel, which the disc's light and color
    /// on a surface need, so an engine that draws the disc by it keeps <see cref="At"/>'s
    /// illuminance. A radius outside the disc is held to its edge.
    /// </remarks>
    public static Vector3 Limb(float radius)
    {
        var mu = MathF.Sqrt(1 - Math.Clamp(radius, 0f, 1f) * Math.Clamp(radius, 0f, 1f));
        var u = LimbCoefficients;
        return (Vector3.One - (u * (1 - mu))) / (Vector3.One - (u / 3));
    }

    /// <summary>
    /// How much shorter the sun's disc is than wide, 1 for a round one, with its middle
    /// <paramref name="elevation"/> degrees over the horizon, as the air's refraction squeezes it,
    /// for air at <paramref name="celsius"/> degrees and <paramref name="hectopascals"/>.
    /// </summary>
    /// <remarks>
    /// The air lifts the disc's lower edge more than its upper, by
    /// <see cref="SkyClock.ApparentAltitude"/>, so the disc whose middle is seen at the horizon is
    /// 0.83 as tall as wide, 0.85 with its middle truly there, and round again within two
    /// thousandths from 30 degrees. The height is the true one, as
    /// <see cref="SkyClock.SunAltitude"/> gives it, and the sun's light on a level surface is what
    /// a round disc gives, a flattened disc of the same luminance giving this share of it, since
    /// refraction keeps luminance and takes solid angle.
    /// </remarks>
    public static float DiscFlattening(float elevation, float celsius = 10f, float hectopascals = 1010f)
    {
        var half = AngularDiameter / 2;
        var top = SkyClock.ApparentAltitude(elevation + half, celsius, hectopascals);
        var bottom = SkyClock.ApparentAltitude(elevation - half, celsius, hectopascals);
        return Math.Clamp((top - bottom) / AngularDiameter, 0f, 1f);
    }

    /// <summary>
    /// The share of the disc as the air shows it above the horizon with its middle truly
    /// <paramref name="elevation"/> degrees over it, lifted and flattened as
    /// <see cref="DiscFlattening"/> gives it, from none to all.
    /// </summary>
    /// <remarks>
    /// <see cref="DiscShare"/> cuts the round disc at its true height, so it is none from 0.27
    /// degrees under, where the disc is seen half up. This cuts the disc seen, the ellipse
    /// <see cref="DiscFlattening"/> makes about the middle <see cref="SkyClock.ApparentAltitude"/>
    /// gives, so it is a half at a true height of 34.5 minutes of arc under and none once the
    /// middle is seen a half height of the flattened disc under the horizon.
    /// </remarks>
    public static float SeenDiscShare(float elevation, float celsius = 10f, float hectopascals = 1010f)
    {
        var flattening = DiscFlattening(elevation, celsius, hectopascals);
        if (flattening <= 0)
            return 0;
        var seen = SkyClock.ApparentAltitude(elevation, celsius, hectopascals);
        return ShareAbove(seen / flattening, AngularDiameter);
    }

    /// <summary>
    /// The share of the sun's disc above the horizon with its middle <paramref name="elevation"/>
    /// degrees over it, from none once its upper edge is down to all once its lower edge is up.
    /// </summary>
    public static float DiscShare(float elevation) => ShareAbove(elevation, AngularDiameter);

    /// <summary>
    /// A light of <paramref name="outside"/> in linear sRGB outside the air, whose luminance is its
    /// lux, through <paramref name="air"/> to <paramref name="altitude"/> meters from
    /// <paramref name="elevation"/> degrees over the horizon.
    /// </summary>
    /// <remarks>
    /// For a sun an engine gives another strength or color than <see cref="Outside"/>, and for the
    /// moon's light, which <see cref="Moon.At"/> sends through here. The air takes the same share
    /// of any strength, so the light that comes through is in proportion and its color the same.
    /// </remarks>
    public static CelestialLight Through(Air air, Vector3 outside, float elevation, float altitude = 0)
    {
        ArgumentNullException.ThrowIfNull(air);
        return Of(outside * air.Transmittance(altitude, MathF.Sin(float.DegreesToRadians(elevation))));
    }

    // A light come through the air, in linear sRGB whose luminance is its lux, as its lux, its
    // color at a luminance of 1 and that color's temperature.
    internal static CelestialLight Of(Vector3 through)
    {
        var lux = Colorimetry.Luminance(through);
        return lux <= 0 ? new CelestialLight(0, Vector3.Zero, 0) : new CelestialLight(lux, through / lux, Colorimetry.TemperatureOf(through));
    }

    /// <summary>
    /// The share of a disc <paramref name="angularDiameter"/> degrees wide above the horizon with
    /// its middle <paramref name="elevation"/> degrees over it, the circle's segment above the
    /// horizon's line over the whole, the horizon taken as straight across so small a disc.
    /// </summary>
    internal static float ShareAbove(float elevation, float angularDiameter)
    {
        // The ends by comparison before the arithmetic, since acos and the division by pi round
        // apart on some processors.
        var radius = angularDiameter / 2;
        if (elevation >= radius) return 1;
        if (elevation <= -radius) return 0;
        var x = elevation / radius;
        return (MathF.Acos(-x) + x * MathF.Sqrt(1 - x * x)) / MathF.PI;
    }
}
