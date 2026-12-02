namespace Atmosphere;

/// <summary>
/// What a cloud does to the light under it, the share of the clear day's light a deck passes by
/// its optical depth and kind, and the CIE overcast sky's luminance over the dome.
/// </summary>
/// <remarks>
/// <see cref="SceneLight.Under"/> takes its dimming from <see cref="Transmittance"/>, and an engine
/// that draws an overcast dome takes its shape from <see cref="OvercastLuminance"/>.
/// </remarks>
public static class CloudLight
{
    // The two-stream transmittance of a deck that takes no light but only scatters it, 1 / (1 + k
    // tau), where k is 0.75 (1 - g) in the two-stream form and 0.5 (1 - g) in another, g being
    // how far forward the cloud's particles throw what they scatter. Droplets, g near 0.85, give
    // a k of 0.1125 or 0.075 in the two forms, which reads a deck of 60 a shade darker than the
    // review's 0.3 to 0.5. The k of 0.03 here is set instead so that the module's default depth
    // of 100 gives Kasten and Czeplak's quarter of the clear light under a full cover, and it
    // gives 0.526 at 30 and 0.357 at 60, where the review reads about 0.5 and 0.3.
    private const float DropletK = 0.03f;

    // Ice throws far more of what it scatters straight on, and a k of 0.01 gives the 0.909 of a
    // veil of the Hazy preset's depth of 10, the review's "above 0.9" for cirrus. This k is the
    // review's figure fitted and no measurement of ice's own.
    private const float IceK = 0.01f;

    // The cloud's base, in meters, under which a deck is taken as water and over which as ice,
    // the weight between them running linearly. The World Meteorological Organization's high
    // clouds, the cirrus, stand some 5 to 13 kilometers up in the temperate zone and the low
    // ones, stratus, under 2.
    private const float WaterBase = 4000f;
    private const float IceBase = 6000f;

    /// <summary>
    /// The share of the clear day's global light, the sun's and the sky's on a level surface, that
    /// a full deck of <paramref name="opticalDepth"/> passes, where a deck based at
    /// <paramref name="cloudBase"/> meters is water below 4,000 and ice above 6,000.
    /// </summary>
    /// <param name="opticalDepth">The deck's optical depth straight through it, none or less
    /// passing all.</param>
    /// <param name="cloudBase">The deck's base, in meters, which says whether it is water or
    /// ice.</param>
    /// <remarks>
    /// The two-stream transmittance 1 / (1 + k tau), whose k is 0.03 for a water deck, a quarter
    /// at the default depth of 100 where Kasten and Czeplak find a quarter under a full cover,
    /// and 0.01 for ice. The figures read by the review, about 0.3 to 0.5 for stratus at 30 to 60
    /// and above 0.9 for cirrus, are what the two ks are set to, since the primary measurements
    /// could not be read. A deck with heaps rather than a flat sheet takes the same figure for the
    /// same depth, the heaps' own gaps being the cover's.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">A number given is not a number.</exception>
    public static float Transmittance(float opticalDepth, float cloudBase)
    {
        if (float.IsNaN(opticalDepth)) throw new ArgumentOutOfRangeException(nameof(opticalDepth), opticalDepth, "The optical depth is not a number.");
        if (float.IsNaN(cloudBase)) throw new ArgumentOutOfRangeException(nameof(cloudBase), cloudBase, "The base is not a number.");
        var tau = MathF.Max(opticalDepth, 0);
        var ice = Math.Clamp((cloudBase - WaterBase) / (IceBase - WaterBase), 0f, 1f);
        var k = DropletK + ((IceK - DropletK) * ice);
        return 1 / (1 + (k * tau));
    }

    /// <summary>
    /// The CIE overcast sky's luminance at <paramref name="elevation"/> degrees over the horizon
    /// as a share of the zenith's, from a third at the horizon to 1 overhead.
    /// </summary>
    /// <param name="elevation">The height over the horizon, in degrees, held from 0 to 90.</param>
    /// <remarks>
    /// Moon and Spencer's overcast sky of 1942, L = Lz (1 + 2 sin h) / 3, which the CIE took as
    /// its standard in 1955 and which the standard general sky of ISO 15469 keeps as its overcast
    /// type, the same at every bearing. It sums over the dome to 7 pi / 9 times the zenith's
    /// luminance on a level surface (<see cref="OvercastZenithLuminance"/>).
    /// </remarks>
    public static float OvercastLuminance(float elevation) =>
        (1 + (2 * MathF.Sin(float.DegreesToRadians(Math.Clamp(elevation, 0f, 90f))))) / 3;

    /// <summary>
    /// The zenith's luminance, in candelas a square meter, of an overcast sky that gives
    /// <paramref name="groundIlluminance"/> lux on a level surface.
    /// </summary>
    /// <param name="groundIlluminance">The light on a level surface, in lux.</param>
    /// <remarks>
    /// 9 E / 7 pi, the integral of <see cref="OvercastLuminance"/> times the cosine of the
    /// angle from the zenith over the hemisphere inverted.
    /// </remarks>
    public static float OvercastZenithLuminance(float groundIlluminance) =>
        9 * groundIlluminance / (7 * MathF.PI);
}
