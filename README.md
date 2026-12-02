[Devlog](https://github.com/EggyStudio/3DEngine.Atmosphere/blob/main/DEVLOG.md) [Cheatsheet](https://github.com/EggyStudio/3DEngine.Atmosphere/blob/main/CHEATSHEET.md)

# Atmosphere

![The sky at noon, at sunset, at the end of civil twilight and under a full moon](.github/assets/readings/2026-11-22-sky-by-time.webp)

The module's own sky as a fisheye at noon, at sunset, at the end of civil twilight and under a full moon, each at the exposure its label gives.

![The sky at sunset and on a moonless night, from 10 degrees under the horizon to the zenith](.github/assets/readings/2026-11-22-sky-panoramas.webp)

The same sky as a panorama, at sunset and on a moonless night, each at the exposure its label gives.

Atmosphere is a physically based sky, an atmosphere worked out by wavelength in twelve bands from
380 to 780 nm, the sun's, the moon's and the night's light in lux and candelas a square meter, the
sky's clock, the weather and the looks by the sun's height. An engine takes it as a git submodule,
lights its scenes from its numbers and draws its sky on a GPU from the tables a made sky gives. It
references no engine, and each engine implements the interfaces it declares where it binds the
module.

## What it holds

| Type | Gives |
|---|---|
| `Air` | The air as data, the planet's radius, the molecules' scattering, the aerosols' extinction and the ozone's absorption with their heights, the ground's albedo, and the transmittance along a way through it. `Air.Earth` is the Earth's air on a clear day, a real column of ozone, 300 Dobson units, which `OzoneColumn` sets in Dobson units for another place and day, `Air.ContinentalAverage` an ordinary day's, and `WithTurbidity` sets its haze |
| `Sun` | The sun's light outside the air, 133,800 lux in its measured spectrum's color, and `Sun.At`, its lux, color and color temperature at the ground for its height over the horizon, with its disc's size, its luminance, the limb's darkening and the disc's flattening at the horizon, and the share of it above the horizon, and `Sun.Through` for a light of another strength or color |
| `SkyLight` | The sky's luminance along a way and its illuminance on a level surface, the sun's light scattered once and more than once, in candelas a square meter and lux, with the illuminance at the ground read from a table in microseconds |
| `SkyTables` and `SkyLaneTables` | A made `SkyLight`'s tables as a read-only view, each lane's transmittance, light scattered more than once and ground table with its sizes and axes, the air's coefficients in its bands and the matrix that turns its bands into linear sRGB, for a sky drawn on a GPU |
| `SceneLight` | The light a scene takes at an hour of a `SkyClock`, the sun's and the moon's at the ground by the share of their discs above the horizon, the sky's lit by each and the night's own on a level surface, the key light's way, and the EV100 an incident meter gives for all of it, and the same light under a `WeatherConditions`'s cloud |
| `CloudLight` | The share of the clear day's light a full deck of cloud passes by its optical depth and whether it is water or ice, which `SceneLight` takes under a `WeatherConditions`'s cloud, and the CIE overcast sky's luminance over the dome with the zenith's luminance for a ground illuminance |
| `Aerial` | What `SkyLight.AerialPerspective` gives for a thing seen at a distance along a way, the sky's light the air between adds and the share of the thing's light that comes through, in linear sRGB |
| `Haze` | The air near the ground between the eye and what it sees, the share of a thing's light that comes through a distance and the share hidden, clear and in a `WeatherConditions`'s fog, and the visibility by Koschmieder's law |
| `Moon` and `Night` | The moon's light by its phase and height, redder than the sun's by the lunar disc's reflectance, its disc's size and luminance, the earthshine on its dark part by the earth's phase and the disc drawn lit and dark, and a moonless sky's luminance, illuminance and color with the Milky Way's band over it |
| `Stars` and `Star` | The Bright Star Catalogue's 9,096 stars, their places, magnitudes and colors, and a star's illuminance and luminance by its magnitude |
| `Thunderstorm` | A storm's lightning about a place at a `WeatherConditions`'s rate of strikes, each placed, timed and flickered from the storm's seed, with the flash's light at a distance and the thunder's delay by the air's temperature, each strike a `LightningStrike`, and a `LightningFlash`, one strike's flicker made once from its seed |
| `Colorimetry` | Linear sRGB's luminance and a black body's color, to and from its temperature |
| `SkyClock` | Where the sun, the moon and the stars stand at an hour of a day of the year for a latitude, by spherical astronomy, with the moon's phase, how far the stars have turned about the pole, and the part of the day, a `DayPhase`, the sun's height makes it |
| `WeatherState` | The weather as it goes, its `WeatherConditions` easing toward a `WeatherPreset` or toward a forecast a `WeatherClimate` writes from the clock, the wind gusting and the ground wetting in rain and whitening under snow |
| `LookCycle` | A camera's look by the sun's height, the `LookSettings` kept at heights of the sun and worked out between the two about any other, its curve a `LookCurve` |

Through the Earth's air, its own ozone and a clear day's haze, the sun 54 degrees high reaches
the ground at 111,700 lux and 5,292 K and the sky lights a level surface with 9,200 lux beside the
sun's 90,400 (`dotnet test Atmosphere.Tests`). The air takes the light in 12 bands of wavelength
and turns it into color at the end.

## Taking it into an engine

An engine adds the repository as a git submodule under `modules/` and references its project, here
from a project one folder below the engine's root.

```bash
git submodule add https://github.com/EggyStudio/3DEngine.Atmosphere.git modules/Atmosphere
```

```xml
<ProjectReference Include="..\modules\Atmosphere\Atmosphere\Atmosphere.csproj" />
```

The project builds the assembly `3DEngine.Atmosphere`, whose types are in the namespace
`Atmosphere`.

A clone of the engine fetches the module with `git clone --recurse-submodules`, or with
`git submodule update --init` in a clone made without it, and a workflow checks it out with
`submodules: true` on `actions/checkout`. A change the engine uses is committed and pushed here
before the engine's commit that moves its pointer, so the engine's history never names a commit
this repository does not have.

## Binding it in your engine

The module declares no interface, since it asks nothing of an engine. It draws nothing, opens no
window, reads no file (the star catalog is carried in its assembly) and keeps no thread of its own,
making a `SkyLight`'s tables on .NET's thread pool, so a binding is the engine's code that calls
it and gives the numbers it returns to the engine's lights, sky, fog and camera. The library
references nothing past .NET's own assemblies, which a test of its own holds.

It stands on these conventions.

- Lengths are in meters, and an altitude is meters above the ground.
- +Y is up, -Z north and +X east, so the axes are right-handed with +Z south. A way toward a body
  points from the place to it, and a directional light from that body shines along its negative.
- A height over the horizon, a latitude, a disc's angular size and the moon's phase angle are in
  degrees, and so is a compass direction, as `WeatherConditions.WindFrom`, clockwise from north. A
  right ascension, a declination and `SkyClock.SkyTurn` are in radians.
- A height is the true one, unbent by the air, unless `SkyClock.Refracted` is set, which
  lifts the sun, the moon and the stars to the heights an eye sees them at, 34 minutes of arc at
  the horizon by `SkyClock.ApparentAltitude`. A published sunset is the apparent one, and a
  twilight's degrees are the sun's true height.
- `SkyClock.Hour` is the local solar time from 0 to 24, noon when the sun stands highest, and
  `DayOfYear` counts from 0 on the first of January in a year of 365 days. `WeatherState` advances
  by seconds.
- A color is linear sRGB, the BT.709 primaries with a D65 white and no transfer curve. Where a
  color carries a light, its luminance is the light's lux or candelas a square meter; a
  `CelestialLight`'s color has a luminance of 1 and its illuminance carries the strength.
- `Air.Earth` is a clear day's air as Hillaire's sky and atmosphere rendering technique of
  2020 sets it, a visibility of 178 km and a turbidity of 1.09, its day sky a deep blue with a
  tight halo about the sun and its apparent sunset and end of civil twilight within twice the
  published figures. `Air.ContinentalAverage` is an ordinary day's, OPAC's continental
  average haze, 44 km and 2.39, its sunset and civil twilight within 1.55 times them. The clear
  day's over at those two heights is the sky's light scattered once, 81% of the sunset's 767 lux
  and 71% of the twilight's 6.66, and neither an ozone column of 300 to 450 Dobson units nor the
  weight of the light scattered more than once brings both within a quarter of the published
  figures with the evenings' chromaticity inside its spread, so the haze is the air's lever for
  those two, the ordinary day's at a turbidity of about 3.2 giving 493 lux at the sunset and
  4.2 at the twilight. The two bounds stay, since the published figures are compilation figures
  of an unknown sky and the clear air is not moved for them. A binding with another day's air
  sets it through `Air.WithTurbidity` and the haze's terms.
- Illuminance is in lux, luminance in candelas a square meter, a color temperature in kelvin and an
  exposure in EV100 by an incident meter's calibration of 250. The sun gives 133,800 lux outside the
  air, and an engine whose sun is another strength scales what the module returns by its sun's over
  `Sun.OutsideIlluminance`. A color temperature is the CIE's correlated one, the black body's
  nearest the color in CIE 1960's uv, read by `Colorimetry.TemperatureOf`. A light bluer than any
  black body, as the measured nautical twilight's is, reads as `float.PositiveInfinity`, so a
  binding that shows the twilight's color reads its chromaticity instead. A light redder than a
  black body at 1,000 K reads 1,000.
- A `SkyLight` makes its table of the sky's light at an altitude the first time that altitude is
  read, two thirds of a second to four fifths a row, so a binding calls
  `SkyLight.PrepareGround` over the altitudes its camera keeps while the world loads, and reads
  the light in microseconds after.
- A `SkyLight` does not change once made and is read from any thread, as a `LightningFlash` is.
  A `SkyClock`, a `WeatherState` and a `Thunderstorm` change as they advance and belong to one
  caller.

The smallest binding makes the sky once and reads the scene's light each step of the world's clock,
in a file that references the assembly `3DEngine.Atmosphere` and opens the namespaces `Atmosphere`
and `System.Numerics`. `host` stands for the engine's own calls, whatever it names them.

```csharp
// Once, as the world loads and off the frame, the air, its sky and the sky's ground table.
var sky = new SkyLight(Air.Earth);
sky.PrepareGround(0, 2_000);
host.UploadSkyTables(sky.Tables);
var clock = new SkyClock { Latitude = 51, DayOfYear = 172, Hour = 15 };
var weather = new WeatherState { Clock = clock, Forecast = true };

// Each step of the world's clock, seconds long.
clock.Advance(seconds / 3600);
weather.Advance(seconds);
var light = SceneLight.At(clock, sky).Under(weather.Current);
var key = light.MoonIsKey ? light.Moon : light.Sun;
host.SetDirectionalLight(-light.KeyToward, key.Color * key.Illuminance);
host.SetAmbientLuminance(light.SkyIlluminance / MathF.PI);
host.SetExposure(light.Exposure);
host.SetFogExtinction(Haze.Extinction(sky.Air, weather.Current));
```

The ambient luminance is the sky's illuminance over pi, the luminance of a sky alike over its
dome that lights a level surface as this one does. An engine that draws its own sky reads
`SkyLight.Luminance` along each way, the sun's disc from `Sun.DiscLuminance`, the moon's from
`Moon`, and the stars from `Stars.Catalog` placed by `SkyClock.TowardSky`. The tests draw the sky so
on the CPU with no engine, `Atmosphere.Tests/SkyPicture.cs`, a fisheye and a panorama of each scene
written where `ATMOSPHERE_PICTURES` names a folder, as a reference a binding's own sky is set
against. An engine that draws its sky in a pass of its own on the GPU reads `Air`'s terms into it,
and one whose renderer holds an atmosphere and clouds of its own feeds them from the clock and the
weather.

### Drawing the sky on a GPU

`SkyLight.Tables` holds a made sky's tables and the terms its arithmetic reads, read-only, which an
engine uploads once a sky is made, the binding's `host.UploadSkyTables`, and a pass of its own
repeats `SkyLight.Luminance` from them. The sky is held in lanes of three wavelength bands, each lane
its own tables, its air's coefficients in its bands and its sun's light outside the air, and every
table holds three floats a cell, one a band, row after row. For each lane, the light along a unit way
`v` from an altitude `h` in meters, the sun toward the unit way `s`, both with +Y up, is this.

- The way's length. With `R` the planet's radius, `r = R + max(h, 0)` and `m = v.y`, the way meets
  the ground at `-r m - sqrt(r^2 (m^2 - 1) + R^2)` where `m < 0` and the root's argument is not
  negative, and otherwise leaves the air at `max(0, -r m + sqrt(r^2 (m^2 - 1) + (R + Top)^2))`, or
  at 0 where that argument is not positive. The march runs to the ground where the way meets it.
- The steps. Of `ViewSteps`, 48, step `i` runs from `D (i / 48)^2` to `D ((i + 1) / 48)^2` of the
  way's length `D`, and is read at its middle distance `d`: the point `p = (0, R + h, 0) + v d`, its
  altitude `|p| - R` and its up `p / |p|`, and the sun's cosine there `up . s`.
- The air at an altitude `y`, `y` held at 0 at least in the exponentials. The molecules scatter
  `RayleighScattering e^(-y / RayleighScaleHeight)` and the aerosols take out `AerosolExtinction
  e^(-y / AerosolScaleHeight)`, scattering `AerosolAlbedo` of it; the ozone absorbs `OzoneAbsorption (OzoneColumn / 300)
  max(0, 1 - |2 (y - OzoneBottom) / OzoneWidth - 1|)`; the extinction is the three's sum.
- The phases, with `c = v . s` and `g` the `AerosolAnisotropy`: the molecules' `3 (1 + c^2) / (16
  pi)`, and the aerosols' Cornette and Shanks `3 (1 - g^2) (1 + c^2) / (8 pi (2 + g^2) b^1.5)` with
  `b = max(1 + g^2 - 2 g c, 1e-6)`.
- The tables, `Transmittance` and `Scattered`, each read at an altitude and a cosine in row `sqrt(
  clamp(y / Top, 0, 1)) (rows - 1)` and column `(clamp(cosine, -1, 1) + 1) / 2 (columns - 1)`,
  bilinearly, the next row and column held at the last, first along the column and then the row.
  `Scattered` holds the natural logarithm, read between cells as it is and then raised by `e`.
- `Scattered` at an altitude and a sun cosine is made over 256 ways, 16 rings of equal area over the
  sphere by 16 turns about the zenith over half the turn, the sun lying in the plane that mirrors
  the sphere. Along each way of 20 steps the source of the sun's light scattered once is the
  molecules' scattering times their phase and the aerosols' scattering times theirs, each at the
  angle between the way and the sun, times the transmittance toward the sun at the step, in place
  of one quarter pi alike; the second scattering is alike in every direction, so each way weighs
  one over the ways, and the light over the ways is divided by one less the share they send on.
- Each step adds to the light the step's source, the molecules' scattering times their phase and
  the aerosols' scattering times theirs times the transmittance toward the sun, with the sum of the
  two scatterings times `Scattered`, times the light that has come through so far and times the
  step's span, `(1 - e^(-x l)) / x` for the extinction `x` and the step's length `l`, or `l` where
  `x l` is under 1e-5, and the light that comes through is multiplied by `e^(-x l)`.
- A way that meets the ground adds, from the cosine `u` of the sun at the ground point, the light
  come through times the transmittance from the ground at `u` times `max(u, 0)` times
  `GroundAlbedo` over pi. The light is then multiplied by `Sun`, and to it is added the light come
  through times `GroundAlbedo` over pi times the ground's table at its first row, altitude 0, read
  at the height `asin(u)` in degrees between the two heights about it in its logarithm, and none
  under `LowestGround`.

The sky's luminance in linear sRGB, candelas a square meter, is the sum over the lanes of each
lane's `ToLinearSrgb`, nine floats row by row, times its light. The sky the moon lights is the same
march toward the moon with each lane's `Moon(phaseAngle)` in place of `Sun`, the ground's table
term multiplied by `Moon` over `Sun` band by band, and is added to the sun's. The sun's disc is apart, as
`Sun.DiscLuminance` gives it, and the ground's other rows give `SkyLight.GroundIlluminance` at those
altitudes.

### Aerial perspective

The air between the eye and a thing a distance `L` along the way `v` adds its own light and takes
a share of the thing's, `SkyLight.AerialPerspective`, which an engine draws the far scene through
as Hillaire's 2020 paper holds it in its volume by distance along each way of the frustum. The
thing is seen as its light times the share `through` plus the air's `light`. Both come of the march
above with `D` replaced by the smaller of `L` and the way's length to the ground or the top of the
air, the ground's light left out: `light` is the sum of the march's light over the lanes as the
sky's luminance is, and `through` the product of the march's `e^(-x l)` over the steps, each lane's
`Sun` times it turned by `ToLinearSrgb`, summed, and divided by the same sum without it, a
negative channel held at 0.

A way that climbs by at least ten degrees and goes a kilometer or more has the share without the
march. Its start is at altitude `h` with the cosine `m` with the zenith, and its end at the
point `p = (0, R + h, 0) + v L` with altitude `|p| - R` and cosine `(v . p) / |p|`. The share from
the start to the end is the `Transmittance` table read at the start over the table read at the
end, in each lane, and is held within 1.5% of the march's. Closer to the horizon and over the first
kilometers the two reads fall in cells of the table too far apart for the quotient, which errs by up
to 7% of a thing's light a kilometer along a way a degree up in an ordinary day's air, so the
march is the reading there. Along the ground `Haze` gives the share from the air at the ground
within 3% of the march's out to some ten kilometers, and fog is `Haze`'s alone.

### The sun's disc

The disc's luminance at a radius `r` of its edge, 0 at its middle and 1 at the edge, is
`Sun.DiscLuminance` times `Sun.Limb(r)`, in each channel. The law is the linear one, the
luminance `1 - u (1 - mu)` of the middle's with `mu = sqrt(1 - r^2)`, divided by its mean over the
disc, `1 - u / 3`, so the profile's mean is 1 in each channel and the disc's light and color on a
surface stay what `Sun.At` gives. The coefficients `u` are 0.50, 0.56 and 0.64 in red, green and
blue, the green's edge 0.44 of its middle. An engine that draws the disc by `Limb` takes the
middle's color a little bluer and the edge's redder than the mean.

The air lifts the disc's lower edge more than its upper, so near the horizon the disc is seen
flatter than wide. `Sun.DiscFlattening(h)` is the seen height, `ApparentAltitude(h + r) -
ApparentAltitude(h - r)` for `r` the disc's angular radius, over its width, 0.83 with the middle
seen at the horizon and round within two thousandths from 30 degrees. Refraction keeps luminance
and takes solid angle, so the disc's light on a level surface is the round disc's times this
share, and an engine draws the ellipse at `DiscLuminance`. `Sun.SeenDiscShare(h)` is the share of
that ellipse above the horizon, which sets when the disc's middle is seen at the horizon and not
when its true place is. `SceneLight` and `Sun.DiscShare` cut the round disc at its true height, so
they keep the sun's light in the true terms, and at the apparent sunset the disc's direct light is
under a lux against a sky's hundreds.

### The moon's phase and its earthshine

The moon's lit part, `Moon.LitLuminance`, is the phase fit's illuminance over the disc's solid
angle times the lit share, and the dark part is the earth's light, `Moon.EarthshineLuminance`.
That light is the full earth's, `EarthshineShare` of the full moon's lit part, times
`Moon.EarthPhaseFunction`, the phase function of a Lambert sphere, one when the earth is full and
a third at the half moon, which Pallé and others take for the earth's own between phase angles of
0 and 120 degrees (2016). The earth's lit share in its place gave a dark part 1.6 times as bright
at the half moon. The test reads 14.85 magnitudes a square arcsecond in V against the 14.9 that
Bazzon and others quote from Montañés-Rodríguez and others (2007, 2013), and the lit part over the
dark is 7.4 to 13.0 magnitudes from 150 degrees to 40, a wider span than the 8 to 12 that
Montañés-Rodríguez and others report there, by a magnitude at the near end and six tenths at the far.

The share of 8e-5 is the module's own derivation, a full earth of 8.6e-4 steradian at some 12,800
candelas a square meter, about 11 lux on the moon against the sun's 133,800, and the conversion
from the published magnitudes takes 1.08e5 candelas a square meter for 0 magnitudes a square
arcsecond. The published patches are highland ones, where the module's figures are means over the
dark part, and the earthshine and crescent figures of Danjon and of Qiu and others (2003) were not
read. `Moon.DiscLuminance(phaseAngle, x, y)` is the disc a sphere lit from one side shows, with +x
toward the lit limb and a hard terminator, the lit part at `LitLuminance` and the rest at the
earthshine. The lit luminance rises again beyond about 150 degrees, where the fit's lit share is
clamped, so the lit part and the contrast are read to there.

### The looks by the sun's height

`LookCycle.Day()` keys a look at the sun's true height in degrees and works out the looks between
the two keys about any other, holding the end looks beyond them. The keys are a design, and no
published figure stands for them, so the tests state where the look follows the light and where
it does not. From 30 degrees down to the key at 2 the look's red over its blue rises with the
sun's own light, whose temperature falls from some 5,000 K to 2,281 K. The sun and the sky's light
on a level surface is not so warm, its temperature lowest at about 10 degrees, 5,469 K, and 7,203
K by 2 degrees where the sky's blue has overtaken the sun's red, so the look's warmth at 2 degrees
is a grade over what the sun's own surfaces show. From 6 degrees under to 18 the look cools as the
light's chromaticity falls. The light the look is read against is the module's, its daylight
inside the 5,500 to 6,500 K the figures state from 20 degrees up and its evenings' air within the
bins of Spitschan and others (2016), the 360 DU ozone column of `EveningsAir` a fit to those bins.
`SceneLight` cuts the sun's disc at its true height, which leaves out the seen disc's 0.88 lux at
the apparent sunset, a share of 0.1% of the 767 lux there that moves the light's x by 0.0003.

## Building and testing

The tests take the checks every module keeps from the Tools module, a git submodule under
`modules/Tools`, so a clone fetches it with `git clone --recurse-submodules`, or with
`git submodule update --init` in a clone made without it. With the .NET 10 SDK:

```bash
dotnet build Atmosphere.slnx
dotnet test Atmosphere.Tests
```

## License

The Mozilla Public License 2.0, in [LICENSE](LICENSE).
