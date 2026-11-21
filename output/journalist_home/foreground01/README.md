# Foreground01 source slot

Current saved JournalistHome captured in Unity6000.3.8f1 at960x540. Main Unity Editor was closed when checked; framing uses the owner's saved ortho2, tilt12, current camera pose. No reset/rebuild. See current960.png (existing Foreground) and clean960.png (only experimental foreground renderers temporarily hidden for reference).

Preferred: ONE cropped wardrobe/cabinet side at the RIGHT edge. Use slot_contract.json: final canvas256x1024, pivot(.5,0), PPU426.666667, world size0.6x2.4m, foot anchor(3.73,0,-4.5), rotationX12. Keep all alpha within this canvas, so its leftmost possible contour is worldX3.43. It is deliberately clipped at right/bottom; do not shift inward to reveal the whole furniture item. This protects hero/feet and exit at all current camera limits. No left counterweight needed. Current cabinet and carton are placement experiments; no rectangle is final art.

Use opaque dark plum/brown form with a lightly feathered alpha contour and restrained cabinet structure. No lit rim, foggy translucent interior, symmetric frame, global blur or room/hero repaint. Supply a versioned RGBA export, exact source/mask recipe, registration and READY/HANDOFF under output/art/journalist_home_foreground01/. Programmer handles Unity placement/private unlit material. Original assets remain untouched.

Camera travel is onlyâ‰ˆ0.249m at this wider owner view. Orthographic world anchoring supplies the appropriate tiny apparent shift; no fabricated parallax is required. UI stays above the silhouette.

Completed: designer READY HOME_FOREGROUND_01 imported, ceiling and boundary integrated. See verification.json and after/ for actual Unity results. Before captures show retained owner experiments; final scene disables those sources without deleting them. Camera/player blocks match the latest owner save.
