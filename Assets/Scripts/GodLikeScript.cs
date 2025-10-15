// ======= Notes.txt =======
/*
Prototype explained (in-editor):


1) Create BuildingData assets via 'Create->Colony->BuildingData'.
- Set icon (use any sprite), width/height, buildTimeHours.


2) Create a TileGrid GameObject in scene, set width/height and tileSize.


3) Create ConstructionQueue and ConstructionManager singletons in scene and link TileGrid and Camera.


4) Prepare a small previewPrefab: a GameObject with SpriteRenderer - used as placement silhouette.


5) Create a Canvas with SimpleConstructionMenu, assign BuildingData[] and a Button prefab.


6) Play the scene. Click menu to pick building, place with left-click (snaps to tiles), cancel with right-click or Esc.


Limitations for rapid prototype:
- No resource system implemented (assumes enough resources).
- No pipe placement yet (conceptually same as building but snapping to borders).
- No tooltip UI; use Unity's Debug.Log for prototype feedback.
- Queue is enqueued but under-construction automatically progresses; mechs are not simulated yet.


Next iterative steps (we can implement now if you want):
- Resource checks at placement time and red-highlight unavailable list entries.
- Pipe construction mode with border-snapping and multi-place drag.
- Construction queue worker (mech) simulation with interruptions, pause/resume, and priority.
- Dismantling orders, refunds, upgrade-on-top logic.
*/