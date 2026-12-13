# Art and audio

An animated adventure in sunlit cat ruins. Chunky shapes and detailed fur carry the portrait into side view. Gold light enters from the upper left, with cyan mist between the cliffs. The playable edge is always bright grass on dark stone.

| Role | Color |
| --- | --- |
| Shadows and UI | `#1B1842` |
| Distance | `#53CAF5` |
| Highlights | `#FFFADF` |
| Paw coins and stars | `#FFD42E` |
| Sandstone and button bevels | `#E65E0D` |
| Bella and checkpoints | `#F6243E` |
| Grass and leaf particles | `#B4E849` |

The source references in [concept-art](../concept-art) are unchanged. The built-in image generator supplied the following original renderings. Sheets are stored intact. `ArtImporter` prepares textures and `Art` defines regions and pivots. The UI uses [Lilita One by Juan Montoreano](https://github.com/google/fonts/tree/main/ofl/lilitaone) under the [SIL Open Font License](../SuperBella/Assets/LilitaOne-OFL.txt). The soundtrack and effects are synthesized locally in `Soundtrack.cs`.

## Generation prompts

### [bella](../SuperBella/Assets/Resources/Art/bella.png)

Reference image was SuperBella.png.

Professional animation sprite atlas of the exact superhero kitten from reference for a side scrolling platform game. Transparent background. EXACTLY 8 evenly spaced, equally sized complete full-body renderings of the same cute kitten, arranged in a strict FOUR COLUMN by TWO ROW grid. Wide landscape sheet 2:1. All poses face RIGHT, slight three-quarter profile, looking right. Cat has big fluffy gray head, white blaze and muzzle, green eyes, bold RED SQUARE glasses, red boots and red gloves, small red SB badge, flowing red cape to LEFT, gray and white tail. Keep adorable oversized head with short body, cinematic brightly lit high-end 3D animated film style and beautiful fur as in reference. ALL must have identical head size, outfit, proportions.
Top row: four distinct phases of a running cycle. 1 full stride run, nearest leg forward, back leg behind, 2 passing pose running, near foot on ground, far knee raises, 3 opposite long bounding stride with nearest leg stretched back, far leg kicks forward, 4 running with near knee up and far foot under body.
Bottom row: 1 standing still smiling confidently at rest, 2 joyful high jump with one fist raised, 3 gliding in the air arms out cape lifted flying backwards, 4 fierce forward horizontal superhero punch with an enlarged red fist reaching right in front and feet trailing left.
Isolate all eight figures within their own square cell with plenty of transparent margin between and around each, nothing touching, no cropping. No floor, NO cast shadows, NO panels, NO grid lines, labels or writing except badge. No motion blur or effects.

### [victory](../SuperBella/Assets/Resources/Art/victory.png)

The existing Bella sprite sheet supplied the character reference. Three equal cells show her superhero landing, proud stance and raised paw with a wink. The jump uses the original airborne sprite. The impact, shockwave, twinkle and confetti use pooled sprites and the game palette. A short victory tune replaces the course music until replay or return to title.

Create a NEW 2D platform game sprite atlas using the supplied sprite sheet as strict character and art direction reference. Exactly THREE full body Super Bella kitten poses in ONE horizontal row, wide 3:1 canvas. Three equal square cells, each isolated and centered, generous COMPLETELY transparent padding on all sides of each character, no overlap, no panels. Match this exact little kitten's high-end animated movie 3D rendering, identical head proportions, luminous green eyes, chunky red square glasses, grey fur and white blaze, white tummy, red gloves and boots, small red square SB chest badge, windblown red SB cape billowing toward the left, grey white-tipped tail, warm sunny rim light. Consistent head sizes and foot baseline.
LEFT THIRD pose 1: dynamic three-point superhero landing facing three quarters to the right, on one bent knee, one red gloved paw planted firmly on the ground between feet, the other fist swept backwards, head low, looking determined, cape flying up behind her. CENTER THIRD pose 2: standing proudly full height facing the viewer with BOTH paws on hips, boots apart, chest out, both eyes open, happy confident smile. RIGHT THIRD pose 3: same standing pose facing viewer now raising one red paw triumphantly high beside her head, other paw still on hip, giving a big joyful smile and an unmistakable cute WINK with one eye closed and the other green eye wide open. No prop, floor, scenery, motion effects, background glow, shadow, writing outside SB badges or extra characters. Transparent alpha background.

### [bugs](../SuperBella/Assets/Resources/Art/bugs.png)

Reference images were Enemies01.png and Enemies02.png.

Create a wide 2:1 game sprite sheet, transparent background. EXACTLY 6 separate full-body cute yet menacing robot bug enemies in three columns and two rows. Match polished angular painted 3D style, glowing round eyes, side-facing three-quarter view from reference 1. Use reference 2 for anatomy. ALL facing LEFT, with same size and same design down each column.
Left column: red and black ladybug robot, chunky shell with black spots, black stubby segmented legs, glowing red eyes. Middle column: Yellow and black buzzy wasp robot with two translucent wings, glowing red eyes. Right column: armored purple and navy scarab tank robot with yellow curved horn, fierce amber glowing eyes.
Top row: ladybug legs left stride, wasp wings fully up, scarab legs left stride.
Bottom row same bugs same positions as top, second animation frames: legs alternate right stride and wasp wings flapped down toward horizontal.
All facing LEFT. Very clean, sharp edges and strong colorful highlights. Generous whitespace around and between EACH individual bug, no touching, no cropping, no other objects, no divider lines panels text labels, no floor or cast shadows. Transparent outside the bugs.

### [valley](../SuperBella/Assets/Resources/Art/valley.png)

Reference image was SuperBella.png.

Create a beautiful polished, ultra wide landscape panoramic 2.4:1 game environment illustration for the FAR BACKGROUND parallax layer of an original side-scrolling platformer. The supplied image is style and environment inspiration only. EMPTY landscape, remove ALL characters. View from high up in the air across an enormous magical, sunny, blue-misted tropical valley. In the middle distance, at 65% across the canvas and halfway down, a distinctive monumental weathered cream sandstone arch carved like the face of a smiling cat with little triangular ears, leafy vines and 2 teeth (as in reference), a little red pennant on top, an aqueduct stretched over a gorge, slender waterfalls cascading down to turquoise mist. Numerous layered soaring verdant rock pillars, distant pale blue peaks, small umbrella shaped trees. Gorgeous crisp puffy sculpted cream clouds in luminous rich cyan gradient sky in upper half. Soft shafts of golden sunlight through mist from upper left. High-end hand-painted, stylized 3D animated adventure movie matte painting with beautiful soft atmospheric perspective, warm gold rim light, cool aqua shadows. Composition airy, serene and expansive, leave breathing room of glowing open pale sky and mist, especially in center left, top and both outer edges. Low contrast distant layers for gameplay readability. No near foreground, no framing, no ground, no close foliage, no platforms, no hero, no animals or bugs, no UI, no text, no border.

### [terrain](../SuperBella/Assets/Resources/Art/terrain.png)

Reference image was SuperBella.png.

Create a 2D game terrain sprite sheet, square, with transparent background for a premium original jungle ruins platform game. Use the supplied image ONLY as environment style inspiration. No characters. Stylized lush high-end animated film 3D painted look, golden sunlight from top left, deep rich shadows, vivid green foliage, warm sandstone rock. Show TWO ISOLATED game asset cutouts with wide transparent gap between, vertically stacked.
UPPER 65% OF CANVAS: One large rectangular wide mass of solid earth and ancient broken stone blocks, a horizontal platform cliff section, flat straight grassy top from left to right, 100% side view, orthographic front elevation, absolutely no perspective. Crisp lush bright lime green thick grass lip with a few tiny white and golden flowers, warm ochre stone bricks immediately below, gnarled roots and some cascading ivy and fern leaves along sides, further down fades to very deep shadowed indigo mossy blocks of rock. Two vertical sides and solid flat base. One big solid block, NOT a floating island tapering down. Width 95% of canvas.
LOWER 25% OF CANVAS: one long thin floating ledge sprite, a separate horizontal slab of chunky ancient sandstone blocks topped in lush thick lime grass with trailing short vines dangling beneath. Flat and level across top, width 80% of canvas.
Full objects, no clipping, deep rich colors. NO sky or scenery or other objects, no characters or text, no cast shadows on background. Real alpha transparent outside silhouettes.

### [props](../SuperBella/Assets/Resources/Art/props.png)

Reference image was SuperBella.png.

Create a premium 3D animated movie style platform game sprite atlas of exactly SIX isolated icons/props in TWO ROWS and THREE COLUMNS. Transparent background. Wide landscape 3:2 grid. Equal sized square cells. Generous transparent margin between all objects, no grid lines. Use reference as inspiration for a tropical ruins kingdom, no characters. Very lush, bright vibrant colors, hand painted soft shading, sunlight highlights from the upper left.
Top row left: large ancient sandstone arch carved into a smiling cat face with ears and fangs and vines like background in reference, open transparent through doorway. Top row middle: a beautiful full single jungle tree, curved gnarled twisting trunk with hanging vines and lush jungle canopy, glorious spreading branches, fern at base. Top row right: a lush clump of tropical understory foliage with orange hibiscus flowers and vibrant broad banana leaves, ferns.
Bottom row left: single checkpoint wooden pole with a fluttering RED pennant with white paw print, gold finial and small stones at base. Bottom row center: a shiny chunky bright GOLD COIN with a raised cat paw print in center and dark caramel-orange bevel outline, front facing circular. Bottom row right: glossy ruby pink heart, plump vivid red highlight dark crimson bevel. Crisp edges like mobile game icons. No writing, no text, no cats or characters, no background, no ground shadows. All objects fully visible and separated from one another.

### [relics](../SuperBella/Assets/Resources/Art/relics.png)

Reference image was SuperBella.png.

Game sprite atlas, wide 3:1 aspect, exactly 3 separated objects in a single horizontal row, same size, spacious transparent margins, no touching, no clipping. Transparent background, no sky. Use reference for lush sunny high-end 3D adventure game style and gold rim lighting only. Left: a single spectacular collectible glossy, rounded five-point yellow golden STAR with a bright amber beveled edge, a tiny paw print embossed in its middle, smooth shining, a small twinkle. Center: side view of single orange-red tropical springboard flower with flat, chunky round yellow pollen center like a trampoline, large red petals pointing outward and two green leaves, no stalk. Right: A tall midground floating tapered island of moss-covered sandstone jungle temple ruins with tiny trees, little trailing vines and two vertical short narrow waterfalls turning to mist below. Vivid atmospheric turquoise blue shadows. Cute chunky 3D animated feature film fantasy, crisp strong silhouettes and beautiful detail. No characters, no text, no ground shadows.

### [logo](../SuperBella/Assets/Resources/Art/logo.png)

Reference image was SuperBella.png.

Create an extraordinarily polished official game logo reading exactly "SUPER BELLA" in 2 stacked lines for the cute superhero kitten adventure platformer. Transparent background isolated wordmark. Compact horizontal landscape 1.7:1. Bold bouncy slightly tilted 3D chunky rounded cartoon lettering with dimensional dark midnight indigo border and fine cream keyline. Upper slightly smaller word SUPER in bright creamy white and ice blue extruded letters with short gold wing-like speed stripes at either side. Bottom much larger BELLA in bold glossy warm sunny yellow with deep orange extruded sides shaded richly. A vivid red flowing cape like a ribbon curls under the letters and flies out to left. Two tiny golden sparkle stars. A hint of red cat ears at top. Like her red cape and glasses. Text is the focus. Readable even at tiny size. Do NOT include any characters, cat face, background, subtitles, trademark symbols, plaques or other words. All outer edges fully visible. Cinematic polished animated film look.

### [icon](../SuperBella/Assets/BellaIcon.png)

Reference image was SuperBella.png.

Square icon art for a premium platform game, designed to read well even as a tiny app icon. Tight close-up of the joyful, smiling gray and white superhero kitten from this reference, her face centered looking out at us, brilliant green eyes, square chunky bright red eyeglasses, pink triangle nose, fluffy white cheeks, pointed ears visible, her red cape peeking in at lower left. High fidelity stylized animated CGI as in the reference. Centered on clean vibrant bright cyan blue sky with a very subtle white radial sunburst coming from behind her. Saturated vivid colorful glossy, golden sunlit fur rim. Face fills 85% of the canvas. Full bleed square artwork, no border, no letters, no text.
