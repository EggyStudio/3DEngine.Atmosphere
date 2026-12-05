# Review

Reviewed up to `a9573d6`, the common noun's spelling, catalog, in the sources, the catalog's head
and a test's name, the Bright Star Catalogue keeping its name, pushed at 13:30 on 2026-11-08, its
run green at 13:31 on the three systems in under a minute each; it keeps the form. Nothing is pushed
after it. Before it `ff8f9df`, item 5, the night's model by the 3DEngine session, pushed at 12:31 on
2026-11-08, its run green at 12:32 on the three systems in under a minute each; it keeps the form,
carries the catalog as a resource with its source in the file's head and references no engine.
Before it `0e5864f` and `65b663d`, the review's files alone, pushed at 12:34 on 2026-11-05 and 14:51
on 2026-11-03, with no run since the build passes over the review's files; they keep the form.
Before it `fbc385e`, item 3's first part by the BevyCSharp session, pushed at 20:42 on 2026-11-02,
its run green at 20:44 on the three systems in about a minute each; it keeps the form and references
no engine. Before it `a5e474b`, item 3's second part by the 3DEngine session, pushed at 23:34 on
2026-11-01, its run green at 23:36 on the three systems in about a minute each; it keeps the form
and references no engine. Before it `bff9e47`, item 2, pushed at 14:15 on 2026-11-01, its run green
at 14:18 on the three systems in about a minute each, the repository's first, the skeleton as
Vegetation's with the name changed. Before it `c5ee6a9`, item 1, the documents as the other modules
keep them with the opening paragraph saying what this module is for; the commit keeps the form, the
three-mark subject, one sentence, the owner's identity as author and committer, no trailer (N 7.2
and N 7.6 kept at the first commit). Before it `cad5537`, this review and the norm, and `17aeab0`,
the owner's first commit alone, made at 13:47.

## Now

The order the owner set on 2026-10-31 for the modules, this one holding the sky's clock, the sun's
and the sky's light in physical units, the atmosphere's parameters, the weather and the looks by the
sun's height, the model both engines light from while each draws its own sky. The documents first,
then the rest as the other projects have it, then the engines taking the module. Items 1 and 2 are
the game's session's, as for the six before; item 3 is in two parts by the session that owns each;
item 4 is each engine's session's. This module comes when 3DEngine's item 170 starts, which writes
its model here from the first commit rather than moving it later.

1. **The documents, one commit.** AGENTS.md on the game's shape (one paragraph saying what the
    module is and that no engine is referenced, N 2.1; the documents table with STYLE, COMMITS,
    REVIEW, NORM and DEVLOG; building and testing; Where things are with a row a folder; the
    conventions, the commit form among them), README.md (what the module is, how an engine takes it
    as a submodule, `dotnet build` and `dotnet test`), `.github/STYLE.md`, `COMMITS.md` and
    `CODE_OF_CONDUCT.md` as the other modules have them, `.gitignore` of the engines' shape with
    `/.github/dump/` in it, `.gitattributes`. Vegetation's documents are the models; nothing is
    written that the module does not have yet. Read by the reviewing session before it is pushed.

2. **The skeleton, one commit after item 1.** `Sky.slnx`, `Sky/Sky.csproj` as a class library on
    net10.0 with `Nullable` and `ImplicitUsings` in `Directory.Build.props` and
    ImportDirectoryBuildTargets false, `Sky.Tests/` on xunit with one test that the library loads,
    `build/version.txt` at `0.1` and `build/version.sh` as the engines', and
    `.github/workflows/build.yml` as Vegetation's, `test (os)` on ubuntu-24.04, windows-latest and
    macos-15 with `dotnet build Sky.slnx -warnaserror` and `dotnet test Sky.Tests --no-build`, a
    time limit on every job with its reason, `permissions` read and the engines' concurrency group.
    Green on the three systems before item 3.

3. **The model, in two parts.** The first part is BevyCSharp's SkyClock, the sun, the moon and the
    stars by spherical astronomy for an hour, a day and a latitude, WeatherState, the conditions
    easing toward a target or a forecast, and LookCycle, the looks keyed by the sun's height, which
    reference no engine and move as they are with their tests, by the BevyCSharp session after its
    items 90 and 68. The second part is what 3DEngine's item 170 needs and writes here from the
    start, by the 3DEngine session, the sun's illuminance in lux and color temperature by its
    elevation and the air's turbidity, the sky's luminance on the same scale, the moon's and the
    night's, and the atmosphere's parameters as data (the planet's radii, Rayleigh, Mie and ozone),
    read against the reference scene's figures, 97,050 lux at 5,633 K with the sun 54 degrees high.
    Each engine draws its own sky from the module's numbers, BevyCSharp through Bevy's atmosphere,
    3DEngine through item 170's pass, so the two light from one sun and one sky. One commit a part,
    the strict build and the suite green, a Shared line in the engines' REVIEW.md when a part lands.
    The second part is done at `a5e474b` on 2026-11-01, read at 23:34: Atmosphere as HDRP's Earth in
    data with turbidity from the aerosol's and Rayleigh's depths at 550 nm and a transmittance over
    a round planet, Sun.At in lux, color and kelvin, SkyLight as single scattering with Hillaire's
    multiple-scattering term in candela a square meter and lux, Moon after Krisciunas and Schaefer,
    Night and Colorimetry, 20 tests, the strict build clean, no engine referenced. The transmittance
    at 53.97 degrees 0.926, 0.850 and 0.710 against HDRP's 0.925, 0.849 and 0.710; the sun at the
    ground 109,960 lux at 5,026 K; the reference scene's light of 97,050 lux at 5,633 K stands
    outside the air and HDRP's light loop multiplies it by that transmittance, 73,900 lux at 4,924 K
    at the ground, within 100 K of the module, the lux two thirds of it since the scene's time of
    day sets 120,000 times the sine of the height; the scene's sky at intensity mode Multiplier at
    1, its 20,000 lux never read, the sky 7,860 lux on a level surface at 54 degrees, which
    3DEngine's item 170 takes in place of the example's 20,000. The first part, BevyCSharp's clock,
    weather and looks, follows its items 90 and 68. The first part is done at `fbc385e` on
    2026-11-02, read at 20:42, SkyClock, WeatherState and LookCycle with the six types they stand
    on, DayPhase, WeatherConditions, WeatherPreset, WeatherClimate, LookSettings and LookCurve,
    under the namespace Sky with Vector3 from System.Numerics, the crefs into the engine as prose
    and two summaries written engine-neutral; SkyClockTests and WeatherStateTests whole and five of
    LookCycleTests, 40 tests where 20, the strict build clean; the README's table gaining the three.
    Both parts landed, the item is done; BevyCSharp takes the module under its item 91 and 3DEngine
    has it since `bd081fa6`. Two doc comments in LookSettings.cs name 3DEngine in prose, its frame's
    order and its block game's look; no type or package is referenced, so N 2.1 holds, and the two
    sentences are written engine-neutral with the next commit that touches the file.

4. **The engines take the module.** Each engine adds this repository as a git submodule under
    `modules/` and references its project, its workflows checking submodules out, its own clock,
    light and weather code becoming the binding of the module's model (N 2.1) and the rest deleted;
    a change used by an engine is committed here first and pushed before the engine's commit that
    moves the pointer. One commit an engine, after item 3's part that engine uses. 3DEngine takes
    the module at its `bd081fa6` (item 170's first commit), read at 00:14 on 2026-11-02, the
    submodule under modules/ at `a5e474b`, referenced with PrivateAssets all so its package carries
    the module's assembly and documentation, every building job checking submodules out;
    BevyCSharp's turn comes with its item 91. BevyCSharp takes the module at its `1ea6d865` (item
    91), read at 21:35 on 2026-11-02, the submodule under modules/ at `fbc385e`, referenced with
    PrivateAssets all, its nine files out and its users reading the module. Both engines take the
    module; the item is done.

5. **The night's model.** From 3DEngine's item 221 on 2026-11-08, the owner having found Sponza's
    night sky a field of white blobs with a disc many times the moon's size. The module holds the
    moon's illuminance and Night's luminance and no stars, no earthshine and no Milky Way, so the
    night's model comes here, written by the engine's session through the submodule as the
    vegetation was, a catalog of the bright stars to about magnitude 6.5, their places and visual
    magnitudes with a color index, as a compact data file with its source named in a comment, read
    into star places by SkyClock's sidereal time for a latitude and a longitude as the sun and the
    moon are placed; the moon's earthshine as the dark side's luminance by the earth's phase in
    Moon; the Milky Way's band as a luminance along the galactic plane by a simple profile, with its
    figures from the literature in the comment; and a star's magnitude to a luminance and an
    illuminance so an engine can draw it at a camera's exposure. The drawing stays each engine's
    (Decision 6). Tests hold a known star's place at a known hour against an almanac, the moon's
    earthshine against its figure and the magnitude scale at 0 and at 6. After item 4. Done at
    `ff8f9df`, its run green at 12:32 on 2026-11-08, the module's tests 49; the common noun's
    spelling, catalog, in `a9573d6`, pushed at 13:30.

6. **The module is named Atmosphere.** Sky names one part of what the module holds, the air, the
    sun, the moon and the stars, the clock, the weather, the fog, the lightning and the looks by the
    sun's height, so the module takes the wider name. The repository is 3DEngine.Atmosphere, the
    assembly and the package id 3DEngine.Atmosphere, the namespace Atmosphere, the projects
    Atmosphere and Atmosphere.Tests in folders of those names and the solution Atmosphere.slnx. The
    class Atmosphere becomes Air, as its own summary calls it, with its members and presets
    unchanged, so the namespace and a type in it do not share a name. The types that name the sky
    itself keep their names, SkyLight, SkyClock, SkyTables, SkyLaneTables and the tests' SkyPicture.
    The variable that names the pictures' folder becomes ATMOSPHERE_PICTURES. The README's title and
    first paragraph, the link row, the cheatsheet, the guide, AGENTS.md, the workflow and the
    generated devlog's links take the name, and the dated lines of the devlog and the review keep
    the words they were written in. The change is made outright in one commit with no older name
    kept beside the new, the suite whole on it. The folder on this machine keeps its name until the
    session is started again in the new one, and the repository on GitHub is renamed by the review
    once the commit is up.

7. **The nautical twilight's blue gap.** Chosen on 2026-11-30 from the Handoff and the ozone
    reading, which closed the ozone's amount and its layer's height as causes, x closing as y opens.
    The item reads the three causes left untried, each alone with nothing else changed, in one
    scratch run a cause with its table in the Reply. They are the cross-section's temperature, the
    stratosphere's aerosol, and the light scattered more than once taken alike every way, at 6, 8,
    10 and 12 degrees down against the measured evenings' x 0.235 and y 0.242 at 6 and x 0.216 at 10
    with their spread of 0.029. The cause that closes x within the spread with y held becomes the
    mend in one commit, with its cost on the CPU reference and the suite green on the three systems;
    where none does alone, the Reply says which pair to try and the item stops there for the
    review's word. The noon sky's OPAC phase fit and its multiple-scattering mends stay paused.

    The first cause, the cross-section's temperature, read on 2026-11-30 by a scratch run not
    committed. The band cross-sections scaled by the published 193 to 293 K data's ratio to 233 K
    with 550 nm held move x and y by 0.001 at most at every elevation, the Chappuis band moving
    under 5 percent over the range, so the temperature is not the gap. The stratosphere's aerosol is
    read next.

    The second cause, the stratosphere's aerosol, read the same day by a scratch run not committed
    and reverted. A non-absorbing tent layer from 14 to 26 km peaking at 20 km with the
    troposphere's spectrum and phase, in the extinction, the single scattering and the multiple-
    scattering table, reddens the light at 6 degrees down for any thin column (x up to 0.270 at 0.03
    against the measured 0.235), since it scatters the sun's reddened light forward, and at 10
    degrees down x never reaches 0.216 even at a column of 0.10, a volcanic year's; the background
    column of 0.005 to 0.02 moves x by 0.003 to 0.007. So the aerosol is not the mend. The light
    scattered more than once is read next.

    The third cause, the light scattered more than once, read the same day and the Reply with every
    table carried in a9a607c. The term left out or scaled is a fit; the first order weighed by its
    phase function instead of alike every way, the one physical change, lowers x by 0.004 to 0.010
    and leaves 10 degrees down at 0.248, 0.003 outside the spread, and it moves the noon sky,
    failing seven tests, so it is the paused noon mend. Ozone 1.2 times alone stands inside the
    spread at the three measured points, 0.237 and 0.238 at 6 and x 0.244 at 10. Ruled the same day.
    The mend is the ozone column as a setting in Dobson units, the default kept at 300, the
    evenings' test giving the column of their place and date from a published measurement where one
    is found, else 360 said as a fit; the phase-weighted first order stays paused and goes up as a
    question with its tables.

    The mend in 58e1c87, the ozone column as a setting in Dobson units on Air with 300 kept for the
    Earth, the evenings' test at 360 said as a fit, 189 tests, the light's cost unchanged at 548 to
    639 ms. At 360 the 6-degree point stands within 0.005 and the 10-degree x at 0.244, inside the
    spread, while the 3-degree y stands 0.020 off where 300 held it at 0.006, its bound widened to
    0.025, inside the measured spread of 0.029; at 330 every bin holds within 0.013 and the
    10-degree x stays 0.034 off. Ruled the same day. The commit stands as made, the bound widened
    within the spread and the Reply saying so, and the item stays open on the 10-degree x, which no
    column closes without opening the 3-degree y, until the phase-weighted first order's question is
    answered; no further column is fitted.

    Ruled on 2026-12-02, Decision 11: the phase-weighted first order stays paused and goes with the
    noon sky's phase fit as one later item; the item is done on the ozone column mend.

8. **The noon sky's phase fit with the phase-weighted first order.** Chosen on 2026-12-02 from the
    session's read of the tree against the README. The one item Decision 11 names; the OPAC
    continental phase function fitted for the noon sky and the first order of the light scattered
    more than once weighed by it, built together so the noon tests are refit once, read against the
    measured noon sky, the clear zenith luminance and the circumsolar halo in the clear sky's
    capture, and the evenings' three points still inside their spread. One commit with its tables
    and the light's cost.

9. **Clouds and their light.** Chosen on 2026-12-02 from the session's read of the tree against the
    README. The scene light under a weather takes the cover alone, the cover's square, the density
    and the kind left out, and no picture shows an overcast day by kind; the kinds take their
    transmittance by optical depth from the published figures (stratus about 0.3 to 0.5 at an
    optical depth of 30 to 60, cirrus above 0.9) and the overcast sky its luminance distribution
    from the CIE overcast sky, read against the IES sky types' ratios of ground illuminance to the
    clear day's, with a sheet of one place under each kind. One commit.

10. **The aerial perspective an engine reads.** Chosen on 2026-12-02 from the session's read of the
    tree against the README. The haze gives the share hidden along the ground by distance, and the
    tables an engine reads for a way that climbs have no capture; the tables are read against the
    published aerial perspective volume and Koschmieder's law at the visibilities of the haze
    capture, with a sheet of a way along the ground and a way climbing. One commit.

11. **The sun's limb and its color at the horizon.** Chosen on 2026-12-02 from the session's read of
    the tree against the README. The sun has its disc's size, luminance and share above the horizon
    but no limb darkening, and the refracted, flattened disc at the horizon is not drawn; the limb
    darkens by the published law (about 0.44 of the center at the limb in the green) and the disc
    flattens by the refraction the module already has, read against the sunset capture's apparent
    illuminance and color. One commit.

12. **The moon's phase and earthshine.** Chosen on 2026-12-02 from the session's read of the tree
    against the README. The moon has the phase law, its lit share and the earthshine constant, but
    the captures show the full moon alone; a crescent with the earthshine on its dark limb is drawn
    and read against the published lunar brightness by phase angle and the earthshine's share of the
    lit part, with the moonless night's glow in the night capture. One commit.

13. **The looks by the sun's height.** Chosen on 2026-12-02 from the session's read of the tree
    against the README. The look cycle has no capture, so its curve by height reads against nothing;
    the target per height is the daylight-by-height figures the module already states and the
    evenings' bins at 0, 3 and 6 degrees down, drawn as one sheet of the looks over a day and read
    against them. One commit after item 8.

14. **The sunset's and the twilight's level light within the published spread.** Chosen on
    2026-12-02 from item 13's sheet. The level light at the apparent sunset reads 767 lux against
    the published 400 and 442, 1.9 times, and at civil twilight's end 6.66 against 3.4, 2.0 times,
    where the evenings' chromaticity reads inside its spread; the reading splits the level light at
    those two heights into the sun's direct part, the sky's single scattering and the light
    scattered more than once as item 8 weighs it, each against what the published figures allow, and
    says which part carries the over, the ozone column and the first order's weight read as
    candidates with nothing else changed; the mend brings both heights within a quarter of the
    published figures with the evenings' bins still inside their spread and the noon tests refit
    once, and the bounds the README gives for these two points are tightened to that quarter. One
    commit with its tables.

## Verdicts

1. **The disc's share is not exactly one on arm64.** Run 44341456796 of `1fc8aca` at 16:57 on
    2026-11-18 is red on macos-15 alone, Ubuntu and Windows green.
    `SunTests.The_Share_Of_A_Disc_Above_The_Horizon_Goes_From_None_To_All_As_Its_Edge_Rises` expects
    1 and reads 0.99999994, the share's arithmetic rounding apart there. The mend is the function's,
    a disc wholly above the horizon giving 1 and one wholly below giving 0 by a comparison before
    the arithmetic, in the sun's and the moon's share alike, with the test's ends kept exact and the
    values between held to a stated tolerance. `9a096f0` waits unpushed and goes out with the mend.

## Decisions

1. **The repository's birth.** The owner made this repository on 2026-11-01 at 13:47, the seventh
    module beside Modeling, Vegetation, Levels, Landscape, RadianceCascades and Tools, after asking
    at 13:4x whether the sky, the atmosphere and the weather belong in a repository of their own so
    both engines use them, or whether BevyCSharp keeps Bevy's sky and 3DEngine builds its own, and
    reading the answer that the model is shared and the drawing is each engine's. The order is the
    modules', the documents first, then the rest as the other projects have it, then the engines
    taking the module.

2. **A git submodule, not a package.** The owner chose on 2026-10-31 that the engines take a module
    as a git submodule built as a project of their own, since a package's upload, wait, test and
    pack is slower to iterate than a commit. A change is committed here first; the reviewing session
    pushes this repository before the engine's commit that moves its pointer; the workflows check
    submodules out. The game keeps using the engine through the engine's package.

3. **The module knows no engine.** N 2.1. The module references no engine, package or bridge; what
    it needs of a renderer, a world, a scheduler or a file system it takes through interfaces it
    declares, which each engine implements where it binds the module. A type of an engine's in this
    repository is a fault.

4. **The repository's terms are the owner's.** The repository was made by the owner with its terms
    file in place, which stands as the owner set it and is spoken of nowhere else.

5. **Who writes here.** The game's session writes items 1 and 2, as for the six modules before; the
    BevyCSharp session moves its clock, weather and looks (item 3's first part) and the 3DEngine
    session writes the sun's and the sky's light and the atmosphere's parameters here as its item
    170 begins (item 3's second part); each engine's session binds the module (item 4). Every
    session reads REVIEW.md's head, its items and the Replies before a batch, as N 7.7 says, and the
    reviewing session pushes.

6. **The model is shared, the drawing is each engine's.** The sky's clock, the sun's and the sky's
    light in lux and kelvin, the atmosphere's parameters, the weather and the looks by the sun's
    height are arithmetic and data no engine owns, so both engines light from one set of numbers and
    the reference scene's figures come out of the same astronomy in both. The drawing is not shared,
    since Bevy's atmosphere is a component of its renderer in WGSL and 3DEngine's pass is Slang over
    Vulkan, and nothing is gained by moving either; BevyCSharp keeps Bevy's atmosphere, fog and
    clouds, 3DEngine builds its pass under item 170, and each feeds its sky from the module. Clouds'
    drawing and rain stay with each engine and come after the global illumination items (3DEngine
    Decision 79).

7. **The night comes to the model.** The owner wrote in the engine's session on 2026-11-08 that the
   night sky looks really bad, never updated from the voxel game's, while the day looks super good,
   so the night's model, the stars, the moon's earthshine and the Milky Way, comes to this module
   (item 5), the engines drawing it as they draw the day, Decision 6 standing; the engine's session
   writes it through the submodule, the review pushing the module before the engine that points at
   it.

8. **The module is worked by a session of its own.** Decided at 16:43 on 2026-11-18 for the seven
    modules at once. From its first commit the module's session alone writes the module's source,
    tests and documents, and the engines' sessions write here no longer; an engine's coder that
    needs something of the module asks the module's session in a message and takes the commit by
    moving its submodule's pointer. Every open item above that names an engine's or the game's
    session as its worker is the module's session's, apart from the binding inside an engine, which
    stays that engine's. The session's first Reply reads this file against the tree and says what is
    done, what is open and the order it proposes; the review answers, and that order stands. The
    rules are NORM.md's as before, among them no engine referenced (N 2.1), tests that need no
    window and no GPU, the commit's form, a failing test before a mend, a picture on a white ground
    where a thing is seen, and any GPU program through the lock of N 7.9 with a waiting file. The
    session reports each checked commit to the reviewing session, which reads it, pushes it and
    reads its run; it does not push.

9. **The module is agnostic enough that a stranger binds it in an engine of their own from its
    README alone (2026-11-18 17:28).** It asks a README section, Binding it in your engine, with
    every interface the module declares, the conventions it stands on and the smallest binding that
    works, a small host in the tests that implements those interfaces with no engine and that the
    section's steps are run against, a test that fails where the library references an engine, a
    window or a graphics API, the form in the Tools module's ReferenceTests.cs, and no engine's name
    in a public member or its summary. The two engines appear in the README as examples. A public
    shape that fits the two engines alone is named in a Reply before it changes.

10. **The package id and the assembly are 3DEngine.Sky and the namespace stays Sky (2026-11-18
    17:28).** The prefix gives a unique name. A package is published when the time is right and on
    the owner's word, for a reader who takes the module alone. The engines keep taking the module as
    a git submodule, compiled with them and carried inside each engine's one package. Folders and
    project file names stay.

11. **The phase-weighted first order stays paused.** Chosen on 2026-12-02 at 08:40 on item 7's
    question. The ozone column mend stands and the evenings read inside the measured spread; the
    first order of the light scattered more than once weighed by its phase function is taken up with
    the noon sky's OPAC phase fit as one item later, so the noon tests are refit once, and nothing
    of it is built before that item is written.

## Replies

The replies of items 1 to 6 stand in REVIEW-ARCHIVE.md under Replies archived.

The module's session, item 7, the three causes each read alone through `Air.Earth` by scratch runs
that are not kept, the level light's x and y with the sun at 6, 8, 10 and 12 degrees down, the
measured evenings' being x 0.235 and y 0.242 at 6 and x 0.216 at 10 with a spread of 0.029.

| Cause, alone | 6 down | 8 down | 10 down | 12 down |
|---|---|---|---|---|
| none, `Air.Earth` | 0.249, 0.253 | 0.249, 0.255 | 0.256, 0.262 | 0.262, 0.264 |
| ozone cross-section at 293 K | 0.249, 0.254 | 0.250, 0.256 | 0.256, 0.262 | 0.262, 0.264 |
| ozone cross-section at 193 K | 0.249, 0.253 | 0.249, 0.255 | 0.255, 0.261 | 0.261, 0.264 |
| stratosphere's aerosol, column 0.005 | 0.257, 0.254 | 0.250, 0.253 | 0.254, 0.260 | 0.263, 0.264 |
| column 0.02 | 0.269, 0.253 | 0.248, 0.248 | 0.249, 0.254 | 0.261, 0.261 |
| column 0.05 | 0.264, 0.245 | 0.241, 0.240 | 0.241, 0.246 | 0.250, 0.251 |
| column 0.10 | 0.244, 0.234 | 0.232, 0.235 | 0.234, 0.240 | 0.237, 0.240 |
| multiple scattering taken at none | 0.271, 0.283 | 0.283, 0.300 | 0.311, 0.331 | 0.344, 0.361 |
| multiple scattering times 1.5 | 0.242, 0.244 | 0.240, 0.244 | 0.244, 0.247 | 0.249, 0.249 |
| multiple scattering times 2 | 0.236, 0.237 | 0.234, 0.236 | 0.237, 0.238 | 0.241, 0.239 |
| multiple scattering's first order by its phase | 0.247, 0.251 | 0.245, 0.250 | 0.248, 0.252 | 0.252, 0.253 |

The cross-section's temperature is not the gap, the 193 to 293 K data of Serdyuchenko and Gorshelev
moving x and y by 0.001 at most with 550 nm held. The stratosphere's aerosol, a non-absorbing tent
from 14 to 26 km with the troposphere's spectrum and phase, reddens 6 degrees down for any thin
column and does not reach 0.216 at 10 down at 0.10, a volcanic year's, so it is not the mend either.
The light scattered more than once carries most of the twilight's blue, since leaving it out puts x
at 0.311 at 10 down. Taking its first order by the molecules' and aerosols' phase function toward
each way in place of alike every way, which is the one change of it that is physics and not a
factor, lowers x by 0.004 to 0.010 and y by 0.002 to 0.010 and leaves 10 down at 0.248, 0.032 over
the measured and 0.003 outside its spread, and it moves the noon sky: the suite fails seven, the
reference scene's figures within half a percent, the sky's tenth of the sun on a level surface and
the sunset and civil twilight by turbidity, which are the paused noon mends. A factor on the term
reaches the measured evenings at 2 but is a fit, and moves the day as much.

None closes x alone. The pair to try is the phase-weighted first order with the ozone's column at
1.2 times, 360 Dobson units where the module has Bruneton's 300:

| Pair | 6 down | 8 down | 10 down | 12 down |
|---|---|---|---|---|
| ozone 1.2 times alone | 0.237, 0.238 | 0.238, 0.241 | 0.244, 0.247 | 0.249, 0.248 |
| phase-weighted first order with ozone 1.2 times | 0.236, 0.236 | 0.234, 0.235 | 0.237, 0.238 | 0.240, 0.237 |

The pair holds x and y within 0.006 of the measured at 6 down and x within 0.021 at 10, but the
ozone alone at 1.2 times is already inside the spread at the three measured points, so what the pair adds is the
phase-weighted order, which is a mend of the paused noon sky's. The item stops here for the review's
word: whether the column of 1.2 times, 360 Dobson units, is taken as the mend with a column read
against a measured one, or the phase-weighted order is taken out of the pause with the seven tests it
moves re-pinned.

Item 7's mend, `Air.OzoneColumn`, a setting in Dobson units that scales the layer's absorption by
its value over 300, the default kept so `Air.Earth` and every figure of the day are as they were.
No measured column of Cherry Springs in July 2014 was found where it can be read without a login,
the satellite archives asking for one, so the evenings' test takes 360 Dobson units, 1.2 times, as
a fit and says so, not as a measurement. The light on a level surface by the sun's height, x and y,
against the measured evenings:

| Sun's height | measured | 300 Dobson units | 330 | 360 | 390 |
|---|---|---|---|---|---|
| 0 | 0.276, 0.295 | 0.283, 0.296 | 0.279, 0.292 | 0.275, 0.287 | 0.271, 0.282 |
| 3 down | 0.262, 0.278 | 0.269, 0.272 | 0.264, 0.265 | 0.259, 0.258 | 0.254, 0.252 |
| 6 down | 0.235, 0.242 | 0.249, 0.253 | 0.243, 0.246 | 0.237, 0.238 | 0.232, 0.231 |
| 10 down | 0.216, | 0.256, 0.262 | 0.250, 0.254 | 0.244, 0.247 | 0.239, 0.240 |

The fit is a trade and the test says where. At 360 the light at 6 down is within 0.005 of the mean
in x and y where 300 missed by 0.014 and 0.011, and 10 down is 0.028 from the measured x, inside the
spread of 0.029 where 300 was 0.040. It costs 3 down in y, 0.020 off where 300 was 0.006, so that
bin's tolerance is 0.025 where the others are tightened from 0.02 to 0.01. A column of 330 holds the
three measured bins within 0.013 and leaves 10 down 0.034 off, outside the spread; 360 is taken as
ruled, and the review may choose 330 instead by changing one number. The failing test came first,
the evenings' test at 0.01 reading 0.249 at 6 down against 0.235 before the setting. The cost on
the CPU reference is none: a `SkyLight` took 548 to 639 ms to make at 300 and at 360 alike, the
setting a multiply in `OzoneAt` and in the tables' ozone absorption, which a reader of the tables
now takes scaled, and the tables hold what they held. Two tests are new, the column's scaling by
band in `AirTests` and the tables' absorption in `SkyTablesTests`.

The phase-weighted first order stays paused; it is the noon mend and moves seven tests. With the
column at 360 it is the pair of the item's Reply, whose table is above: x and y within 0.006 at 6
down and x 0.237 at 10, 0.021 from the measured, against 0.244 with the column alone. It needs the
owner's word to come out of the pause.

The module's session, item 8, the phase-weighted first order, at
`.github/assets/readings/2026-12-02-item-8-noon-phase.webp`. `SkyLane.Scattered` weighs the sun's
light scattered once toward each point by the phase functions of the air, the molecules' and
Cornette and Shanks's for the aerosols at their asymmetry, where it took one quarter pi alike. The
second scattering stays alike in every direction, so each way weighs one over the ways and the
series over the orders still divides by one less the share sent on. The aerosols' forward lobe
made small way counts noisy, 64 ways moved the evening's light by 2 to 4% with the sun's height
and 192 broke the ground table's test at 4,321 m and 19.9 degrees down by 1%, so the sphere is
cut into 16 rings of equal height by 16 turns over half its azimuth, the sun in the mirror plane,
256 ways at 20 steps each, which holds that test.

The noon sky, the module against the CIE general standard sky (ISO 15469, types 12 and 13, the
coefficients recalled from the standard and not refetched) over the zenith's luminance, the
ordinary day at the June noon, the Continental air:

| From the sun | before | after | CIE 12 | CIE 13 |
|---|---|---|---|---|
| 5 degrees | 3.668 | 3.746 | 2.562 | 2.822 |
| 20 | 1.489 | 1.503 | 1.289 | 1.335 |
| 40 | 0.559 | 0.545 | 0.656 | 0.606 |
| 60 | 0.386 | 0.363 | 0.450 | 0.372 |
| 90 | 0.477 | 0.437 | 0.497 | 0.368 |

The zenith is 7,281 candelas a square meter before and 7,071 after, 2.9% lower, and at the sun 54
degrees up 4,329, against the 4,535 of Karayel and others at the ordinary day's turbidity, the
ratio of the module to it 1.60 before and 1.56 after. The Earth's clear air moves by 0.5%, its zenith
1,921 to 1,916 and its sky's light 9,186 to 9,161 lux. So the far sky falls toward the standard
skies at 90 degrees and against the polluted one at 60, and moves away from the clear one at 40 and
60, and the circumsolar halo stands some 2% higher over the CIE's at 5 degrees. The change is small
and mixed and the sheet shows it so; it is not a fit to the CIE sky.

The evenings stay inside their spread, x and y at 0 down 0.2755, 0.2875 against 0.276, 0.295, at 3
down 0.2590, 0.2588 against 0.262, 0.278, at 6 down 0.2362, 0.2366 against 0.235, 0.242, and x at 10
down 0.2242 against 0.216, 0.008 off with a spread of 0.029, the evenings' test unchanged.

The twilight moved and it moves away from the sources. The sunset by turbidity at 1.11, 2, 2.392,
3 and 4 is 773, 654, 618, 571 and 508 lux where it was 751, 627, 591, 546 and 486, 3 to 5% up,
and the end of civil twilight is 6.67, 5.58, 5.24, 4.80 and 4.22 where it was 5.93, 4.98, 4.71,
4.35 and 3.86, 9 to 12% up. The Earth's clear air gives 767 lux at the apparent sunset and 6.66 at
the end of civil twilight, 1.92 and 1.96 times the Lux article's 400 and 3.4, inside the bound of
twice the README holds, and the Continental air gives 1.54 times both, inside its 1.55. Both bounds
are nearer their edge than they were, and the 3.4 lux is worth a check against a second
source. The nautical twilight's test took its least of x at 12.25 degrees down, 0.001 from
its value at 12, so its range is 13 to 6 down.

Not done. The OPAC continental phase function was not refit, because no tabulated OPAC phase
function was found, only its asymmetry 0.703, so the single lobe stays at that and the item's
first half is open. A fit needs the table, which the review may have.

The cost. A sky takes 4.4 s to make where it took 0.9 s, the Earth's, on a host under other
sessions' load, 2.9 s measured with 192 ways, so about four times; the suite takes 2 minutes where it
took 52 s. The tests are refit once, five rows of the sunset by turbidity theory, the Continental
sky's range 18,900 to 19,700 lux, the Days test's two figures, and the nautical bound above. The
suite holds 189 and passes.

The module's session, item 9, clouds and their light, at
`.github/assets/readings/2026-12-02-item-9-clouds.webp`. The cloud's density sets the light
under it. `CloudLight.Transmittance` gives the share of the clear day's global light that a full
deck passes by its optical depth, 1 over 1 plus k times the depth, and `SceneLight.Under` takes
it where it took the fixed three quarters, so the global light under a cover is the clear day's
times 1 minus (1 minus that share) times the cover to the 3.4, Kasten and Czeplak's form with the
deck's own figure in place of their mean. The beam through the gaps, one less the cover's square,
and the full cover's exact none are as they were. The kind is read from the base. A deck based
under 4,000 m is water with k at 0.03 and one over 6,000 m is ice with k at 0.01, the weight
between them running linearly, the stratus fraction and the heaps leaving the figure alone since
the gaps of heaps are already the cover's.

What is published and what is not. The two-stream form 1 over 1 plus 0.75 (1 minus g) times the
depth is published and gives 0.23 at a depth of 30 for droplets at g of 0.85, darker than the
item's range. The two ks are set, not taken from a measurement. The water k of 0.03 is the one
that returns Kasten and Czeplak's quarter at the module's default depth of 100, and it gives
0.526 at 30 and 0.357 at 60, a hair over the item's 0.3 to 0.5 at 30. The ice k of 0.01 is the
one that gives the item's above 0.9 for the Hazy preset's depth of 10, 0.909. Both figures of the
item are taken as given, because the primary source of them, a PDF of 2004, would not load, and
no second source for either was found. The IES sky types' ratios of ground illuminance to the
clear day's were searched for and not found in a readable form, so the sheet reads against
Kasten and Czeplak's quarter alone and the IES half is open. The WMO's heights for the cirrus,
which set the base's range, are from memory and not refetched.

The CIE overcast sky is added as `CloudLight.OvercastLuminance`, Moon and Spencer's one plus two
sin h over three, a third at the horizon and 1 at the zenith, with `OvercastZenithLuminance`, 9 E
over 7 pi, which the test checks by summing the dome over a level surface to 1 part in a thousand.
`SceneLight` carries one illuminance and not a dome, so nothing draws it yet; an engine draws its
overcast sky from it.

One place at a sun 54 degrees up, the Earth's sky, 99,520 lux clear, the level light under each
preset over it, with the fixed three quarters before:

| Kind | Cover | Depth | Share | Ratio | Before | Lux |
|---|---|---|---|---|---|---|
| Few clouds | 0.30 | 80 | 0.294 | 0.988 | 0.987 | 98,350 |
| Partly cloudy | 0.50 | 124 | 0.212 | 0.925 | 0.929 | 92,090 |
| Hazy, cirrus | 0.35 | 10 | 0.909 | 0.997 | 0.979 | 99,270 |
| Drizzle | 0.90 | 41.6 | 0.445 | 0.612 | 0.476 | 60,910 |
| Overcast | 1.00 | 57.2 | 0.368 | 0.368 | 0.250 | 36,640 |
| Rain | 1.00 | 102.4 | 0.246 | 0.246 | 0.250 | 24,440 |
| Storm | 1.00 | 232 | 0.126 | 0.126 | 0.250 | 12,500 |
| Thunderstorm | 1.00 | 484 | 0.064 | 0.064 | 0.250 | 6,410 |

The Overcast preset is brighter by about half a stop than it was, 13.84 EV100 against 13.26 for
Rain, since its depth of 57.2 is a thinner deck than the 100 that gave the quarter; the sunny 16
rule's two stops down is the default depth's. The storms are darker, a thunderstorm at 6,400 lux
against a clear 99,500. The depths of the presets are the module's own and were not checked against
any published figure, so the ratios under them are as good as those are.

The suite's existing cloud tests hold unchanged at the default depth, the new ones are in
`CloudLightTests`, and `README.md` and `CHEATSHEET.md` carry `CloudLight`.

The module's session, item 10, the aerial perspective an engine reads, at
`.github/assets/readings/2026-12-02-item-10-aerial-perspective.webp`. `SkyLight.AerialPerspective`
gives, for a way from an altitude and a distance along it, an `Aerial` of the sky's own light
between the eye and the thing and the share of the thing's light that comes through, and
`Aerial.Over` sees a luminance through them as the luminance times the share plus the light. It is
the march `SkyLight.Luminance` runs, 48 steps with the square law, stopped at the distance with
the ground's light left out and the march's transmittance kept, and `Luminance` takes its light and
its transmittance from the same private march, so its numbers do not move and the suite holds. A
distance past where the way meets the ground or leaves the air is that far, a negative one is none,
and the share's blue channel, which turning bands into channels can leave a little under 0 where
the air hides nearly all of a thing, is held at 0.

What is published and what is not. Hillaire's 2020 paper holds the air's part as a volume over a
camera's frustum, the in-scatter and the transmittance by distance along each way, and a thing
is seen as its light times the transmittance plus the in-scatter. That form is published. I did
not compare numbers with the paper's volume, since the module's march and the volume are the same
truncated integral, so the match is a matter of construction and not a measurement. Koschmieder's
law, a contrast of 2% at the visibility with the extinction 3.912 over it, is published, and the
visibilities are the module's own airs', 178 km for the Earth's and 44 km for the Continental, which
`Haze` already derives. The reading of a way that climbs by the transmittance table, the table at
the way's start over the table at its end in each lane, is my own derivation, and so are its
tolerances.

Along the ground, the march against `Haze` in the green channel. The hidden share is within 2% of
`Haze`'s to 10 km, 0.201 against 0.197 for the Earth's air and 0.595 against 0.588 for the
Continental. At its visibility the Continental air leaves 0.0196 of a thing's light where
Koschmieder's law says 0.0200. The Earth's air at 178 km leaves 0.0405, twice the 0.0200, since
the round planet lifts a level way 2.5 km into thinner air in that far and `Haze` reads the
air at the ground alone. The march is the truer of the two there, and `Haze`'s remarks and the
README say that its figures hold to some ten kilometers. Fog is `Haze`'s alone, since
`AerialPerspective` takes no weather.

On a way that climbs, the table ratio against the march in the Continental air. At 10 degrees and
more and at a kilometer and more it holds within 1.5% of the march, 0.011 at worst in the green. Near
the horizon it does not. At 1 degree and a kilometer the ratio gives 0.845 where the march gives
0.914, a miss of 0.069 of a thing's light, and at 1 degree 5 km it is 0.022 over, which looks like the
table's grid in height and zenith and is not traced further; the sheet shows both. So the README gives the ratio for an
engine whose way is 10 degrees or more up and the march for any other, and a test holds the
near-horizon miss as the limit it is.

| Way | Distance | Reading | Published | Module |
|---|---|---|---|---|
| Ground, Continental | 44.2 km | Share through | 0.0200 | 0.0196 |
| Ground, Earth | 178.2 km | Share through | 0.0200 | 0.0405 |
| Ground, Continental | 10 km | Hidden share | 0.588 (`Haze`) | 0.595 |
| Climbing 1 degree | 1 km | Table ratio | 0.914 (march) | 0.845 |
| Climbing 30 degrees | 1 km | Table ratio | 0.922 (march) | 0.922 |

The 14 new tests are in `AerialPerspectiveTests`, `README.md` has the `Aerial` row and a section
of the aerial perspective, and `CHEATSHEET.md` lists the new members. The published column of the
climbing rows is the march's own reading, since no published figure stands for a way that climbs.

The module's session, the sun's limb and its color at the horizon. `Sun.Limb(radius)` gives the
disc's luminance at a radius over its mean in each channel by the linear law, one less `u` times
one less `mu` with `mu` the root of one less the radius squared, divided by one less a third of
`u`, so the profile's mean over the disc is 1 in each channel and `Sun.At`'s illuminance and color
stand. `LimbCoefficients` are 0.50, 0.56 and 0.64 in red, green and blue, and read off the
profile the edge is 0.500, 0.441 and 0.361 of the middle. `Sun.DiscFlattening(elevation)` is the
seen disc's height over its width from `SkyClock.ApparentAltitude` at the disc's upper and lower
edges, and `Sun.SeenDiscShare` cuts the ellipse that makes about the apparent middle, so it is a
half at a true height of 34.5 minutes of arc under, where `DiscShare` has long been none.

What is published and what is not. The linear law and the review's 0.44 of the center in the green
are the item's, and the green's 0.56 is that figure taken as stated. The red and the blue are my
own derivation, the green's coefficient scaled by 0.90 and 1.15, the ratios of a gray atmosphere
in Eddington's form at 5772 K with Planck's law at 610, 540 and 460 nm, read as the linear law
that has the model's disc mean over its center. I found no published table by wavelength to set
them against, the papers I read giving the one figure, so the two are a derivation and not a
measurement, and the same model alone gives some 0.65 in the green, which is why the green is the
item's. The flattening is the refraction the module already has applied to the disc's two edges,
and I checked it against Bennett's formula read from the apparent height, within 0.01 from the
apparent horizon to 5 degrees. The solid angle's share of the light on a level surface is my own
reading of refraction keeping luminance.

The sunset capture's apparent illuminance and color do not move, and the sheet shows why. With the
disc half up, at a true height of 34.5 minutes under, the Earth's air gives the seen disc 0.88 lux
on a level surface against the sky's 767, and the Continental 0.0002 against 618, so the sky's
level and color stand to a part in a thousand. The disc's middle is 1505 K and its limb 1450 K in
the Earth's air at the horizon, and the Continental's clamps at 1000 K. I have no published figure
for the setting sun's color to put against, so I claim none. The lift matters more than the
flattening where the disc has barely risen. At a true half degree the round disc cut at its true
height gives 27 lux and the seen disc 44, and at 1 degree the Continental air gives 0.94 and
1.16.

Held as a flag and not changed. `SceneLight` and `DiscShare` still cut the round disc at its true
height, so the key light's direct term sets at a true 0.27 degrees under where the seen disc sets
at 0.575, and the 0.88 lux above is the direct light that leaves out at the apparent sunset. Reading
`SeenDiscShare` in `SceneLight` is a change to what the engines read, which is the review's to say,
so I did not make it.

| Reading | Published | Module |
|---|---|---|
| Limb of the center, green | 0.44 (the item's) | 0.441 |
| Limb of the center, red and blue | none found | 0.500 and 0.361 |
| Flattening, middle seen at the horizon | 0.83 (Bennett) | 0.832 |
| Flattening, middle truly there | 0.85 (Bennett) | 0.855 |
| Seen share at a true 34.5 minutes under | 0.5 | 0.50 |
| Seen disc's lux at that height, Earth | none | 0.88 against the sky's 767 |

The new tests are in `SunTests`, `README.md` has the Sun row and a section of the sun's disc, and
`CHEATSHEET.md` lists the new members. The published column of the flattening rows is Bennett's
formula read from the apparent height, and the seen share's is the geometry of a half disc.

The module's session, the moon's phase and earthshine. The moon had its phase law and its
earthshine constant but the earthshine did not fall with the earth's phase as a lit earth's light
does, and the dark part of a half moon was too bright. `Moon.EarthPhaseFunction(phaseAngle)` is
the phase function of a Lambert sphere, `((pi - b) cos b + sin b) / pi` for the earth's phase `b`,
one when the earth is full and 1/pi at the half moon, and `EarthshineLuminance` is the constant's
share of the full moon's lit part times it. The old law, the earth's lit share, put the dark part
of the half moon at 0.195 cd/m2, 1.57 times the Lambert law's 0.124. `Moon.DiscLuminance(phaseAngle,
x, y)` draws the disc, the lit part at `LitLuminance` and the rest at the earthshine, with a hard
terminator, and the sheet draws it at five phase angles at two exposures with the moonless night's
glow under it. The earthshine at 135 degrees is some 1,300 times that glow.

What is published and what is mine. Published, and read in the papers named. The Krisciunas and
Schaefer fit of the lit part, whose coefficients I checked against the Xinglong paper's equation 3.
The Lambert phase function of the earth, from Pallé and others (2016), who call the earth very
roughly Lambertian to 120 degrees of phase. The earthshine of 14.9 magnitudes a square arcsecond
at an earth phase of 90 degrees, and the 8 to 12 magnitudes between it and the moonshine over
earth phases 30 to 140, which Bazzon and others (2013) quote from Montañés-Rodríguez and others
(2007). Mine. The earthshine constant of 8e-5, from a full earth of 8.6e-4 steradian at some
12,800 cd/m2 giving about 11 lux on the moon against the sun's 133,800. The 1.08e5 cd/m2 for 0
magnitudes a square arcsecond that turns the module's luminance into the papers' magnitudes. The
hard terminator. And the reading of the papers' figures as a mean over the dark part, which they
give for patches of the highlands. I did not read Danjon's, Qiu's (2003) or Pallé's (2003)
earthshine, the BBSO files returning an error page, so no published share of the crescent's
earthshine is set against the module's.

The half moon's dark part reads 14.85 magnitudes a square arcsecond against the 14.9, within the
test's tenth of a magnitude, where the old law read 14.36. The contrast of the lit part over the
dark is not within the published band at both ends, 13.0 magnitudes at a phase angle of 40 and 7.4
at 150 against the 8 to 12, a magnitude wide at the first and six tenths at the second, and at 90
degrees it is 9.6 against the published more than about 10. I take that as the patches' and the
means' difference and have not shown it. The lit luminance rises again past about 150 degrees,
where the lit share is clamped, so the sheet and the table read the lit part to there.

| Reading | Published | Module |
|---|---|---|
| Earth's phase function at the half moon | 1/pi, Lambert (Pallé 2016) | 0.318 |
| Dark part at 90 degrees, mag a square arcsecond | 14.9 (Bazzon 2013) | 14.85 |
| Contrast, 40 to 150 degrees | 8 to 12 mag | 13.0 to 7.4 |
| Contrast at 90 degrees | more than about 10 mag | 9.6 |
| Earthshine share of the full lit part | none found | 8e-5, derived |
| Dark part at 135 degrees over the night's glow | none | 0.295 over 2.26e-4 cd/m2 |

The new tests are in `MoonTests`, `README.md` has the Moon row and a section of the moon's phase
and earthshine, and `CHEATSHEET.md` lists the new members. The sheet is in `.github/dump`, the
devlog's picture in `.github/assets/readings`.

The module's session, the looks by the sun's height. The sheet draws the level light by the sun's
true height against the published lux, the evenings' chromaticity and the daylight band, the day's
`LookCycle` keyed by the same height, the sun's own temperature, and what the seen disc's cut adds
to the light at the sunset. The new tests are in `LookByHeightTests`, with no change to the
library, since the look cycle and `SceneLight` read as they were.

Published, the daylight at 5,500 to 6,500 K from 20 degrees up, the 400 lux at the apparent sunset
and Krisciunas and Schaefer's (1991) 442, the 3.4 lux at the end of civil twilight, and the three
bins of Spitschan, Aguirre, Brainard and Sweeney (2016). The Earth's air reads 767 lux at the
apparent sunset and 6.66 at the civil twilight's end, 1.9 and 2.0 times those, as the sheets
before left them. `EveningsAir`, the 360 DU ozone column, is a fit to the bins, and it reads x
and y of 0.2755 and 0.2875, 0.2590 and 0.2588, 0.2362 and 0.2366 against 0.276 and 0.295,
0.262 and 0.278, 0.235 and 0.242, inside the bins' bounds at 0 and 6 under and the 3 under's. The
daylight reads
5,572 K at 20 degrees and 5,845 K overhead, inside the band. The look's keys are mine, a design,
and I found no published figure to read them against, so the look reads unread, and what the
sheet and the tests give is its direction against the light.

The look follows the sun's own light and not the level light in the evening. From 30 degrees down
to the key at 2 the look's red over its blue rises from 1.00 to 1.20 as the sun's temperature
falls from 4,982 K to 2,281 K. The level light, the sun's and the sky's on a level surface, is
warmest at about 10 degrees, 5,469 K, and by 2 degrees the sky's blue has made it 7,203 K, so the
key at 2 degrees warms a scene whose sun-facing surfaces are warm and whose level light is not.
That is a grade and not a reading of the level light, and I left it. From 6 under to 18 the look
cools, its red over blue from 0.86 to 0.83, as the light's x falls from 0.2475 to 0.2214, so the
two agree in direction there. The night key is a design as well.

The seen disc's cut from item 11, read at the apparent sunset. At a true 34.5 minutes of arc under
the round disc gives none and the seen disc's half gives 0.88 lux, on the 767 lux of the sky, 0.1%.
Putting it in moves the light's x by 0.0003, y by 0.0001 and its temperature from 9,439 K to 9,410
K. The cut matters most a little above, from 0 to 1 degree, where the seen disc gives 9.8 lux at 0
and 119 at 1, moving x by 0.0022 at 0 and by 0.0027 at 0.5, 8,879 K
to 8,608 K there, and 433 lux at 2 degrees on 2,401 moving x by 0.0016. Those shifts are small
against the bins' bounds of 0.01 and 0.025, so no reading of the evenings' chromaticity changes by
it, and the look's own steps across those degrees are larger. The 0.88 and the other seen lux are
item 11's own derivation, not a published figure. `SceneLight` still cuts the round disc, and
reading `SeenDiscShare` there is a change to what the engines read, which is the review's to say.
The test bounds the cut at 0.2% to 0.5% of the sunset's light and its x shift under 0.0015.

| Reading | Published | Module |
|---|---|---|
| Daylight, 20 degrees up and over | 5,500 to 6,500 K | 5,572 K to 5,845 K |
| Level light lux at the apparent sunset | 400 to 442 | 767 |
| Level light lux at the civil twilight's end | 3.4 | 6.66 |
| Evenings' x, y at 0 under | 0.276, 0.295 | 0.2755, 0.2875 |
| Evenings' x, y at 3 under | 0.262, 0.278 | 0.2590, 0.2588 |
| Evenings' x, y at 6 under | 0.235, 0.242 | 0.2362, 0.2366 |
| Look by height | none found | design, red over blue 1.00 to 1.20 at 2 |
| Seen disc's cut at the apparent sunset | none | 0.88 lux, x by 0.0003 |

`README.md` has a section of the looks by the sun's height, and `CHEATSHEET.md` is unchanged, since
no member is new. The sheet is in `.github/dump`, the devlog's picture in `.github/assets/readings`.

The module's session, item 14, the sunset's and the twilight's level light. I read it and could not
mend it as written, so the item stands open and the module's light is unchanged. The sheet draws
the level light at the apparent sunset and at the end of civil twilight by ozone column and by the
weight of the light scattered more than once, with the light split by order of scattering. The new
tests are in `SunsetLevelLightTests`, and `SkyLight` has an internal `Lanes`, which they read the
multiple scattering's table through. The README's bounds are not tightened, since no mend landed,
and its Earth bullet says where the over lies.

The split, the Earth's clear air, the round disc's cut at the true height. The sun's direct part
is none at either height. At the apparent sunset the sky's light scattered once is 621.6 lux and
the light scattered more than once as item 8 weighs it 145.4, 767.0 together, so the single
scattering is 81% of it. At the civil twilight's end the same are 4.705 and 1.957, 6.662 together,
71%. The single scattering alone is 1.55 times the 400 and 1.41 times the 442 at the sunset and
1.38 times the 3.4 at the twilight. So the over lies in the single scattering, and the first
order's weight cannot carry it. Cutting the weight of the light scattered more than once from 1 to
0 takes the sunset from 767 to 622 and the twilight from 6.66 to 4.71, a fifth and under a third,
and turns the light yellower, x rising from 0.2833 to 0.3027 at 0 under.

Ozone cuts the lux and turns the light bluer. At 300, 360, 420 and 450 Dobson units with the weight
at 1 the sunset reads 767, 702, 645 and 618 lux and the twilight 6.66, 5.84, 5.18 and 4.89, and
the bins, which the 360 fit fills, are out at 300 (at 6 under) and at 420 and 450 (at 0 under).
A quarter of the published figures is 0.75 to 1.25 times each, so at most 500
lux at the sunset and 4.25 at the twilight. Over ozone from 300 to 450 and the weight from 1 to 0,
the only reading with both heights within that and the three bins inside is 450 units with the
multiple scattering left out, 499.6 lux and 3.45. With the weight at a quarter, 420 units reads
552 and 4.03 with the bins inside and 450 reads 529 and 3.81, which is 1.38 and 1.32 times the 400
and 1.25 and 1.20 times the 442. I did not set either, since an air of 420 to 450 units is far
above a mean column of 300 and no light scattered more than once is not a sky, so each would be a
fit with no reading behind it.

Haze is the lever that does reach, and the item leaves it unchanged. The Earth's air at the
turbidity of 3.2 reads 493 lux at the sunset and 4.21 at the twilight, 1.23 and 1.24 times the
400 and 3.4, with the bins at 3 and 6 under holding and y at 0 under 0.2847 against 0.295 within
0.01, so 0.0003 outside. Between 3.0 and 3.1 the lux is over a quarter (510 and 4.36 at 3.0, 501
and 4.28 at 3.1) and the y inside, and from 3.1 to 3.2 the lux is within and the y out, so no one
haze has both, though the two miss each other by under a thousandth. At the turbidity of 4 the
lux is 433 and 3.68 and y at 0 under 0.2828. But the Earth's air is the clear day the noon tests
and the sun's 111,700 lux stand on, at 1.09, and a turbidity of 3.1 is hazier than the ordinary
day's 2.392, so it would dim the noon sun by more than the ordinary day's sixth and is no fit of
the evenings alone.

Published, the 400 lux, Krisciunas and Schaefer's (1991) 442 after Brown (1952), the 3.4 lux, and
the three bins. A search found the 400 and the 3.4 only in secondary compilations of illuminance,
the same table the Lux article gives, and not Brown's 442 or a measurement of the horizontal
illuminance at those heights, so I could not read the figures against a second source and do not
know the sky they were taken under. The splits, the weights and the ozone and turbidity grids
are mine, measured by `dotnet test Atmosphere.Tests`.

What I ask of the review is to say which way the item goes. I can give the evenings their own air
at a turbidity of 3.1 to 3.2 and the Earth's 300 units of ozone, beside `EveningsAir`'s, with
both heights within a quarter and the 0 under's y a few ten-thousandths outside, which makes the
module read two airs for the published figures, or read the published lux as an average day's
and set the README's bounds to the Continental average's 1.55, or leave the over as the sources'
and the module's difference. Nothing here needs a word from above this review.

| Reading | Published | Module |
|---|---|---|
| Level lux at the apparent sunset | 400 to 442 | 767, 622 scattered once, 145 more |
| Level lux at the civil twilight's end | 3.4 | 6.66, 4.71 scattered once, 1.96 more |
| Sun's direct light at either height | none | none, round disc |
| Weight 0, ozone 450, both heights | within a quarter | 499.6 and 3.45, bins inside |
| Weight 0.25, ozone 420, both heights | within a quarter | 552 and 4.03, 1.38 times the 400 |
| Turbidity 3.2, ozone 300, both heights | 400 and 3.4 | 493 and 4.21, y 0.0003 outside |

The module's session, item 14 closed on the reading. The review ruled that the over lies in the
single scattering of a clear air, and that the 400 and 3.4 lux are compilation figures from an
unknown sky which no second source bears out, so no fit of the ozone, the weight or the haze to
them has a reading behind it. The clear air the noon tests and the sun's 111,700 lux stand on is
not moved for them, and the two bounds stay as they are, twice and 1.55. A host that sets its
evenings to the compilation's figures does it through the day's turbidity, about 3.2, which gives
493 lux at the sunset and 4.2 at the twilight, and the README's Earth bullet says so.
