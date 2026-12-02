using System.Numerics;

namespace Atmosphere;

/// <summary>
/// The air's part in the way a thing is seen at a distance, the reading of
/// <see cref="SkyLight.AerialPerspective"/>, the sky's own light between the eye and the thing and
/// the share of the thing's light that comes through, in linear sRGB.
/// </summary>
/// <param name="Light">
/// The luminance in candelas a square meter the air between adds, the sky's light scattered toward
/// the eye over the distance.
/// </param>
/// <param name="Through">
/// The share of the thing's light that comes through the air over the distance, in each channel,
/// 1 for none and 0 for all.
/// </param>
public readonly record struct Aerial(Vector3 Light, Vector3 Through)
{
    /// <summary>
    /// A thing of <paramref name="luminance"/> candelas a square meter seen through the air, its
    /// light times <see cref="Through"/> plus <see cref="Light"/>.
    /// </summary>
    public Vector3 Over(Vector3 luminance) => luminance * Through + Light;
}
