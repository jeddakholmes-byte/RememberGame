**English** · [简体中文](README.zh-CN.md)

# Remember Me Unity project

This is the v71 Unity project. Add this directory in Unity Hub, use Unity 6000.6.1f1, and open Assets/Scenes/RememberMeAct1.unity. Install Windows or WebGL support for the build target you need.

[v71 handoff](../docs/HANDOFF.md) · [Story and controls](Docs/CompleteStory.md) · [Art and scene acceptance](Docs/VisualContinuity.md)

Assets/Editor/Act1Builder.cs assembles scenes; put lasting layout changes in the builder. KitchenPrototype and its partial files own Act II. RoomLayout59 owns figure/scene calibration, furniture collision and painted thresholds; HouseRooms owns connections and safe standing marks.

Art: Assets/Art and Assets/Resources. Audio: Assets/Resources/Soundtrack. Assets, Packages and ProjectSettings are required to open the project. Unity regenerates Library, Temp, Logs and Build; omit them from source delivery.

## Build and verify

Use `RememberMe.Editor.BakeryBuild64.Windows` or `RememberMe.Editor.BakeryBuild64.Web` for batch builds. Set `-customBuildPath` to choose an output path. Run the Windows player with `-remember-smoke -with-kitchen` for the current story or `-kitchen-check -spatial-check` for room and doorway checks. The logs should show `V71_MAZE_SIX_MEMORIES_PASS` and `KITCHEN_ROUTE_PASS` for the story and `V62_ALL_DOOR_GEOMETRY_PASS` and `V59_SPATIAL_PASS` for the spatial check. Review runtime captures after art changes. [Interaction conventions](Docs/Interaction.md)
