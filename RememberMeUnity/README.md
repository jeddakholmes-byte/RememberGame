**English** · [简体中文](README.zh-CN.md)

# Remember Me Unity project

This local project contains v63, the family café revision. Add this directory in Unity Hub, use Unity 6000.6.1f1, and open Assets/Scenes/RememberMeAct1.unity. Install Windows and WebGL support for the respective targets.

[Family café story, controls and source guide](Docs/FamilyCafe63.md) · [Art and scene acceptance](Docs/VisualContinuity.md) · [Historical v62 release](Docs/Release62.md)

Assets/Editor/Act1Builder.cs assembles scenes; put lasting layout changes in the builder. KitchenPrototype and its partial files own Act II. RoomLayout59 owns figure/scene calibration, furniture collision and painted thresholds; HouseRooms owns connections and safe standing marks.

Art: Assets/Art and Assets/Resources. Audio: Assets/Resources/Soundtrack. Assets, Packages and ProjectSettings are required to open the project. Unity regenerates Library, Temp, Logs and Build; omit them from source delivery.

## Build and verify

Unity batch entry points: RememberMe.Editor.RoomBuild59.Windows / RememberMe.Editor.RoomBuild59.Web, with -customBuildPath for the output. Read Docs/Interaction.md first. After building Windows, run QA/VerifyNative.ps1 -GameFolder <Windows output directory> for spatial/full-story checks. Logs must include V62_ALL_DOOR_GEOMETRY_PASS, V59_SPATIAL_PASS and KITCHEN_ROUTE_PASS. Inspect the runtime art captures before delivery.
