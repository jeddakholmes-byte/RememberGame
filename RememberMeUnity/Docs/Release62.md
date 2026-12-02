# v62: doorways, room calibration and team delivery

English · [简体中文](Release62.zh-CN.md)

## Artwork check

The parlor return door is painted into matching day/night backgrounds. Its separate overlay is removed. Both doors share brushwork, wood, frame scale and wall baseline. Curtains, window, furnishing positions and exit geometry are preserved; the night floor has no sunlight patches. Built-in imagegen edited the original painting; Art62.json retains prompts and generated paths.

Runtime review covers day/night parlor, cemetery, twelve rooms, 24 doorway ends, waking/returning to bed and Dad's bedside pose. Existing character art and expressions preserve identity and painterly style.

## Door interaction check

Painted openings, sills and safe standing marks have separate coordinates. Objective cues identify the opening and threshold light sits at the sill; lateral entrances use lateral light. Standing marks leave foot-collision clearance, the reachable opening accepts normal approaches, and distant floor cannot activate a door.

Both directions, arrival facing and occlusion were checked for the parlor, hall, foyer, bedrooms, dining room and remaining connections. Each of 24 doorway ends checks clear standing space, activation at the mark, activation from the inner approach, and rejection from distant floor, with runtime captures.

## Proportion check

The cemetery camera changes from 3.38 to 2.9, about 16.6% closer. House reference heights are 84.48 logical pixels for Grace, 98.88 for Grandma and 104.64 for Dad. Figure and camera multipliers account for the painting scale: hall 1.6, foyer 2, inner room 1.35, porch 1.4, kitchen 1.15, other rooms 1. Grace remains about 16.56% of screen height while her relative dimensions are checked against doors, beds, tables, chairs, cabinets and sofas. A fully visible foyer stays centered; scrollable rooms follow Grace.

## Story flow check

The Windows full route covers the prologue, funeral/argument, keepsake, baking, delivery, wrong door, extended house-shift regression, both pursuit resolutions, two contacts with progress retained, garden continuation, both epilogues, save/load, sound controls and low-frame-rate garden movement. Existing soundtrack and effects policy is retained.

The browser full route and normal player startup are verified separately, with final evidence in the release record. [CompleteStory.md](CompleteStory.md) brings the entire plot and walkthrough into one reading copy.

## Packaging and cleanup check

Delivery contains distinct Windows, WebGL and UnityProject ZIPs, the story Markdown and SHA-256 checksums. Source includes artwork, characters, audio, scripts and project settings without Library, Temp, Logs or obsolete players.

The current GitHub branch removes 302 obsolete build files and redirects historical play entries to v62. Commits, tags and Releases retain history; Pages carries only the v62 payload. The empty duplicate release draft and local superseded outputs are cleared after delivery validation. Cleanup manifests record exact paths and outcomes.
