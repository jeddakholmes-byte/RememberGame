**English** · [简体中文](Story65-Art.zh-CN.md)

# Remember Me v65 art and route notes

## Proportions

- Preserve the original Grace drawing and her bed, night lighting and floor. Eight new inbetweens are registered to the pillow, mattress and walking marks. The return repeats those poses in reverse. The additional reach pose is registered to the new Dad hand mark.
- Four separate paintings replace the deformed bedside mesh, from standing to kneeling beside the bed. The front shoe is the common support point. The last pose puts Dad’s hand against Grace’s hand while his knee and shoes stay outside the bed.
- The foyer uses a room figure multiplier of 1.66. The door remains aligned with its painted frame and passage. The console, plant, basket and umbrella stand were resized with their ground footprints.
- The flashback door closes inside its painted casing. The opening and casing use pixels from the same scene master and share the same sill. Grace is .88 world units tall in this room. Dad and Grandma are 1.09 and 1.03. Mom’s idle and stride are calibrated against the height measured in the painted hand-holding sequence.
- The five new happy portraits are cropped at their soles and drawn at each guest’s original activity height. Each holds the pastry that was ordered. The greenhouse goodbye is a separate composition, with Grandma seated on the bench and the box resting on her lap.

## Style continuity

Use the original oil-like brush texture, hair shapes, dark period clothes, warm wood and subdued paper colours. Keep cool blue night light in the bedroom, the rainy floral wallpaper in the flashback, and amber window light in the kitchen. Only the glasshouse has warm dawn behind wet glass after the maze collapses.

Final art assets are under `Assets/Resources/Story65`, with the composited door in `Assets/Art/Props` and matching master in `Assets/Resources/RoomLayers59/MemoryHall65.png`. The final images and isolated animation poses were generated with the built-in ImageGen tool. Original source art remained available for continuity comparisons.

## Final Windows frame checks

- Bedroom. Compare the rising poses with the mattress edge and the planted standing pose. At the comfort beat, the bed stays in the shot with Dad kneeling on the floor and meeting Grace’s hand at the mattress edge.
- Foyer. Dad and Mom stand beside the exit with Grace in front and below them in the frame. The door, console, plants and basket fit in the same view, and the route to the marked door is visible.
- Flashback. Mom and Grace remain together in frame from approach to escort. The final Windows build checks Mom’s stride height against the hand-holding pose within .04 world units. The leaf sits within the casing when closed. Opening reveals the doorway painted into the wall.
- Act II and baking. The title reveals the rainy walk home. On the warm bakery set, Grace is 169 logical pixels tall and the adults are 203–218. The five supplied reaction drawings preserve each guest’s set height and show the corresponding pastry.
- Farewell. The corridor fragments fade into the dark, followed by a wider warm glasshouse composition with Eleanor alone on the bench and holding the box. The waking scene uses the original rainy bedroom before the family’s real-world conversation.

## Maze design

Disoriented connections use six crossings through the real house thresholds with varied arrival doors. The stand-still gold light in the maze indicates the next turn toward a missing musical fragment. R gives the same direction as text and plays the box motif. The grid is 33 × 25 tiles, about 29 × 22 world units. The cemetery is 22 × 15. The maze contains 398 connected walkable cells and three optional care traces off the main route.

The choice to anchor exploration in hints found in the world was informed by the developer's discussion of making the player's next destination follow their discoveries. [Mobius Digital, The Intentionality of Wandering](https://www.mobiusdigitalgames.com/news/the-intentionality-of-wandering)

## ImageGen production prompts

### Grace bed sequence

> Create a transparent Unity sprite atlas with exactly 4 columns × 2 rows of eight replacement INTERMEDIATE keyframes based on the provided Grace costume sprite atlas. Same character, dress, shoes, brown bob, little ivory flower, existing chibi painted realism, same lens and side facing right. Separate all poses. Row 1 in reading order: from lying diagonally curled on her side with head upper left and boots lower right, (1) slightly opens eyes and lifts head just barely; (2) plants one elbow then lifts shoulders halfway to sitting, legs still extended diagonally; (3) supported by left palm, torso three quarters upright and knees halfway tucked; (4) upright seated knees bent still on mattress, turns pelvis to edge. Row 2 (5) seated pushes on mattress with hands, both boots lowering; (6) seated three-quarter side, feet planted and shoulders inclining forward; (7) mid-rise, knees flexed and hips starting to clear the bed, balance over toes; (8) nearly standing with feet flat, gently straightening. Same head size all cells, no pose duplicates. Entire body visible per cell with safe margins, no bed, no props, genuine alpha, no labels. Painterly soft material, detailed outlines and reference-accurate identity. Even 4x2 grid.


### Grace rising and hand reach

> Two isolated transparent character sprites, equal 2-column single row, exact Lucy/Grace from supplied original Unity sprite atlas: short brown bob, small ivory daisy hairpin, dark brown period dress with brass buttons and brown shoes, keep authentic proportions and richly textured game art. Left cell is a truly new inbetween not shown in source: diagonal side-reclining to sitting transition, her back and head at clear 45 degree diagonal angle, her left elbow lightly planted, one hand planted on mattress, both knees halfway curled under her, boots together. Right cell: same child rests diagonally on her side with head at upper left, feet lower right, eyes closed; her lower arm reaches gently right toward bed edge with relaxed open palm and is clearly long enough to meet a nearby kneeling parent. Whole body isolated no background, no ground or bed or Dad, same viewing angle and warm painterly vintage rendering. Safe margins and clean transparency.


### Dad at the bedside

> Transparent game sprite atlas, single row of FOUR equal cells with broad transparent margins. Draw Dad from the supplied Remember Me screen faithfully with dark neatly tailored charcoal jacket and trousers, tousled brown hairstyle, pale chibi painterly face, and black shoes, profile toward the LEFT. Replace the unrealistic stretched pose seen in the screen, use NEW independently drawn full-body poses with consistent head and body anatomy: (1) stands by the bed, close to it, turns his eyes left/down; (2) bends both knees and lowers into a natural half squat while lifting left palm (3) one knee comes down, other foot remains planted, arm reaches forward at chest level, gently proffering hand left beside bed; (4) same kneeling height and proffered hand slightly lowered in a resting handhold, compassionate expression. Anatomical body proportions, every whole pose isolated, no bed or child or background and no text, genuine alpha. Keep planted shoe around x=62% of each cell. Match European illustrated storybook RPG existing rendering and exact identity.


### Additional ingredient icons

> Expand this original vintage 2D Unity ingredient sheet with six new distinct pantry ingredients in identical detailed handpainted storybook material realism. 3 equally separated columns and 2 rows, on genuine full transparency, no cell lines or lettering. Objects centered with plentiful safe margins and individual silhouettes, 30-degree top-front view. Row 1 left to right: a brown egg and an egg cut in half in a humble tiny dish; three pieces of dark brown chocolate; a small heap of pale oat flakes and a sprig of oats. Row 2: a lemon wedge and small whole bright golden lemon with leaf; a little glass honey pot with wooden honey spoon; an opened walnut and some kernels. Match reference brush grain, contrast and palette. Landscape.


### Family receives their pastries

> Transparent game sprite atlas for Unity, exactly 5 equal columns in ONE row, all whole-body sprites have separate safe transparent margins. Redraw the five adult customers of the provided setup with their exact stature, outfits, faces, age, hairstyles and storybook supporting art and period suits. Exclude Grace and Grandma. From left to right only Mom, Dad, Grandpa, Aunt, Uncle James. Subtle genuine happy expressions, raised cheeks and warm smiles. Each acknowledges the pastry Grace just served by holding an ivory ceramic pastry plate in both hands, held waist height. Character IDs: Mom brown chin length bob and dark navy dress and jacket; Dad messy warm dark brown hair and gray tailored suit; Grandpa balding grey sides, darker suit and thin eyebrows; Aunt brown wavy bob with bangs and navy charcoal dress; uncle James dark high swept pompadour and dark suit. Exact game chibi style, deeply textured brush coloring, head/body and proportional scale matching screenshot. No words, background, shadows outside, watermarks, no floor. Keep heels same vertical level relative to each cell.


### Matching the served pastry art

> Precise edit of this wide transparent five-character sprite sheet, same grid and characters. Keep all body sprites and poses, location, size, faces, clothes, expression, plates and transparency as close as possible to the supplied image. Change ONLY pastry on the plates of the second character (Dad, right of Mom) to a single large golden triangular BLUEBERRY SCONE with visible dark blueberries, and the third and fifth characters (Grandpa and Uncle James) to small golden brown LATTICE apple hand pies. First and fourth still hold strawberry tarts. Align all plate sizes, feet, and character identities exactly. Genuine transparency outside cutouts, no lettering, crop or group movement.


### Greenhouse goodbye

> Final cutscene illustration for original Unity game Remember Me. Quiet after a dream collapses, only Grandma Eleanor sits alone on a wooden bench in the center of her family's antique glasshouse, holding a small rich walnut music box gently on her lap with both hands. Seen from modest distance at eye level, full-body seated and grounded feet, soft rain on the antique greenhouse glass with warm dawn beyond, climbing plants and white flowers around edges, ghostly soft desaturated memory flecks beyond the glass. Elderly round warm face, short silver gray waved bob, olive green knitted cardigan with little buttons, light ivory shirt and brown long pleated skirt, dark small brown shoes. Faithfully match the eponymous grandma in the attached game capture and richly textured warm European storybook RPG imagery. A small blank space lower right for game dialogue overlay, wide scenic 16:9. No other people, no text or watermark.
