# Remember Me · The family café

[简体中文](FamilyCafe63.zh-CN.md)

Start a new game from the title. Grace is seven. The funeral, the argument she remembers and the photograph she brings to Dad are part of her waking life. The family did play shop together. This particular afternoon with everyone gathered at the table takes place in a dream.

## The night and the box

A storm wakes Grace. You can explore the house before counting outside Eleanor's door. Push it open a crack, listen to the parents, then open it. In the morning Mom sets tea by an empty chair. Grace opens the front door for Dad. At the cemetery the white flowers on the right mark Eleanor's grave. The four old graves, Uncle James, Auntie and Grandpa have their own conversations. Grandpa remembers paying for biscuits with a coat button.

Stand with Dad after reading the headstone. A bent corner of his childhood photograph brings Grace back to the hall during the argument. You can visit Mom, look at the muddy boots photograph and the little coat, or speak to Eleanor. Going to the front door moves the scene on. Dad closes it when he sees the wet steps. Grace can ask Mom why Eleanor wants to go home, tell her that Dad scared her, or move closer. Back by the grave, Dad gives Grace the parcel with her name on it. Walk through the empty house, look through the back-room window, then leave that memory. At home a star stamp with flour in the grooves makes Grace want to wind the box.

## Grace's first customers

Put up a sign and choose the shop name. Grandma offers to work for biscuits. Make a tray of your own at the kitchen worktop, with one large crooked star for Dad. You can rework a piece before placing it, leave the worktop and come back. When someone interrupts, the next lump of dough, a picture card or a few words can help the two bakers pick up where they left off.

Open the garden café. Grandpa wants part of his biscuit to take home. Try the bag and look at the edges. A tin, two smaller parcels or eating part at the table can settle his order. Grandma knows how to fold the paper. Work out the jobs together. Choose a spot for the buttons. Mom arrives with her hands full and can help with the order. When rain starts, get the biscuits, the sign and cloth, and the chairs under cover. Choose where the spare chair will stay. Walk with Eleanor to the dining room. She goes to fetch the tea cosy. Grace takes Dad's biscuit to the desk on its blue-rimmed plate and asks him to save time for tea.

## Which door did we come through?

Walk back toward the dining room. The starred parlor door can lead to Dad's desk. Grace knows the plate because she just left it there. Look and listen at the frame. The sound has a written cue. Crossing back keeps the connection. Closing the starred door fully changes the far side. Verify the dining room and steady the door with a wedge. You can also go by the normal hall and light well. The table and sign are where you agreed to meet. Eleanor has done her errand but has not come back.

The cupboard, the tea cosy at the window and the empty coat hook tell successive parts of the story. You can check any of them, speak to Mom, or go straight to the chair you placed. Eleanor has brought a little coat and saved some biscuits for the schoolboy she fears will get wet. Dad's quick footsteps are his own response to the rain. You can let him pass, stop him to talk, or ask Mom. Grace can correct him, explain what she saw, or say his voice frightened her. He apologizes to his mother and gives her time to answer.

## A table for everyone

Check one safe stretch at a time, or bring the shop to Eleanor's chair. The adults carry the table and hot tea. Retrieve the biscuits and the sign or cloth, and let Eleanor finish setting up. Dad brings back the original plate and sits down. Close the shop when you are ready. Rain gives way to a walk under the pear tree. If you looked at the bench photograph, you can line it up at the birdbath.

At the bench Grace writes a large G for Eleanor to copy. The music box has the same lettering that was on the parcel at the grave. Hold her hand or lean on her, listen to the whole tune, and decide when to walk away. The other photographs stay with Dad. The baking photograph is under the blue cloth when Grace wakes. She tells Dad about the dream. He makes room on the sofa. Whisper “One” or sit quietly with him. Both choices lead to the same invitation to reflect and the optional family communication guide.

## Playing and saving

Use WASD or the arrow keys to walk, Shift to run, C to crouch, E/Enter/Space or the on-screen action to interact, M for the house plan, I for the bag, and Esc to pause or step back. Slot one is the autosave. The other three are manual slots. The café uses a versioned set of slots and can read earlier slots. Old kitchen and chase saves resume at a corresponding stable place, with an explanation. Their original slot data stays available in the older game. Player choices are not scored.

## Editing and rebuilding

Open `RememberMeUnity` in Unity Hub with Editor `6000.6.1f1`. Start in `Assets/Scenes/RememberMeAct1.unity`; the other build scene is `Kitchen.unity`. Both existing serialized scenes and regenerated scenes create the new interactions from the same room coordinates.

| Area | Source |
| --- | --- |
| Funeral and first memory | `Act1OpenMemory63` defines four optional interactions and the door. `Act1Game` stages the actors, camera, falling prints and escort. `Act1Story` preserves legacy stage numbers. |
| Orders and biscuits | `CafeOrders63` owns the order state, `CafeWorkbench63` handles dough and reversible jobs, `CafeService63` handles guests, packing and delivery, and `CafeObjects63` loads their artwork. |
| Door, search and reunion | `CafeHouse63` owns the shared facts, `CafeFold63` the chalk-star door and service passage, `CafeSearch63` the evidence and family, and `CafeReopen63` the escort and the tea table. |
| Saves and ending | `KitchenInventory` migrates saves and restores props, `GameSaveSlots` manages independent slot namespaces, and `KitchenV3`, `KitchenFullStory57` and `KitchenStory41` lead from the pear tree to the photograph, sofa and care card. |
| Verification | `Act1CafeRouteCheck63` and `CafeRouteCheck63` exercise player interactions. `CafeSlotCheck63` separately checks save fixtures across player processes. |

A licensed Unity 6 installation with Windows or WebGL build support can rebuild the corresponding player. Supply absolute paths for `-projectPath` and `-customBuildPath` and choose a new output directory. Use `-batchmode -quit -buildTarget Win64 -executeMethod RememberMe.Editor.RoomBuild59.Windows` for Windows. For the browser, use `-batchmode -quit -buildTarget WebGL -executeMethod RememberMe.Editor.RoomBuild59.Web`. This assembles both scenes and includes the shipped typeface license. Serve the browser output over HTTP and test reloading a save in a regular tab.

### First-time playtest

Start at New Game with an empty slot. Record elapsed time, packages tried, the first place the player got stuck and whether they asked for help. After they finish, ask where Eleanor went and why, how she helped Grace, why the player chose that package, and how they recognized the wrong door. Keep the player's own words. The target time is 40–60 minutes. Record automated runs, independent first-time play and a care professional’s review separately.
