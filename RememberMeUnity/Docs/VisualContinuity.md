**English** · [简体中文](VisualContinuity.zh-CN.md)

# Character and scene acceptance standard

These requirements were reiterated by the owner during v61 repair and apply to later changes, asset replacements and packaging.

- Keep each character's identity, face, hair, clothes, head/body proportions and painterly style consistent. Prefer existing artwork. Compare any new artwork with adjacent gameplay captures.
- Keep character sizes stable across rooms, memories, save/load and scripted poses. Preserve adult/child proportions. Use the cemetery as the exploration framing reference and move the other scenes slightly closer.
- Compare people beside beds, doors, chairs, sofas, tables and cabinets. Correct relative dimensions directly; camera zoom alone does not fix furniture scale.
- Ground feet on the floor, align bed actions to the mattress, keep joined hands in contact and leave bedside feet outside the bed. Preserve correct occlusion.
- Align visible doors, hinges, interaction points, collisions and arrivals. Leave walkable space at entrances and check narrow gaps and furniture escape.
- Match dialogue portraits and body actions to waking, surprise, confusion, arguments, reassurance, mourning and reconciliation. Check the actual story context.
- Preserve time of day and weather across connected rooms. Night floors contain no daytime sunlight. Rain falls downward, stays inside measured glass/exterior masks and preserves frames and walls.
- Keep cemetery Part 1, family memory Part 2, and return-to-cemetery Part 1. Door impact, surprise and released photos start together. Preserve independent music-box/BGM behavior.
- Review runtime captures and continuous motion after automated playthroughs. Check reused later scenes, both pursuit routes, both endings and save/load. Retain failed evidence and rebuild delivery artifacts from the verified source.
- Deliver local Windows, WebGL and Unity packages with verification records. Follow the owner's current publication instruction after the affected checks pass.


## Room calibration and artwork gate (v62)

The cemetery camera uses 2.9 world units. House figure/camera multipliers share RoomLayout59.FigureScale: hall 1.6, foyer 2, inner room 1.35, porch 1.4, kitchen 1.15, other rooms 1. The child reference height is 84.48 logical pixels; Grandma is 98.88 and Dad 104.64 before room calibration. Increase actor and camera scale together to keep screen height steady while matching the painted furniture and doors. A fixed screen-height assertion alone does not establish correct scene scale.

For every new or replaced illustration, retain the input/reference and prompt, inspect the output, compare the adjacent runtime room and character, and record identity, brushwork, light/weather, scene scale, adult/child ratio, grounded feet, occlusion, collision and story fit. Rebuild changed game assets; review both directions of each changed door, scripted poses, both routes, both endings and save restoration before packaging. DoorArt and DoorSill describe the visible opening; passage coordinates describe safe standing positions.
