# Home window glass

The existing V02 window has two transparent mesh panes under:
`Props/Window_SeparateFrameAndCurtains_MISSING_ART/WindowFrame_Artwork_V02/WindowGlass`.

Select either `Pane_Left` or `Pane_Right` and expand its **WindowGlass** material in the Inspector:

- **Glass tint**: RGB changes the tint; alpha controls opacity (default 0.09).
- **Reflection**: RGB changes highlight colour; alpha controls strength (default 0.14).
- **Reflection width** and **Reflection position** control the soft diagonal highlight.

Both panes share `Assets/_Game/Data/JournalistHome/WindowGlass/WindowGlass.mat`.
Their transforms remain editable. Disable the `WindowGlass` parent to compare without glass.
They inherit the existing frame transform, draw one sorting step behind it, have no collider,
write no depth and are not V2 light blockers. Window light and the existing centre divider
are unchanged. No textures, new art sources, runtime scripts or dependencies are added.

This is an inexpensive artistic glass cue: transparent tint and a static soft reflection.
It does not simulate refraction, reflective scene geometry, dirt or physical light transmission.

The explicit **89.4 > Home Lighting > Add Window Glass** command adds it to the loaded
JournalistHome outside Play mode and saves the scene without reloading. Repeating the command
selects the existing glass, preserving edits. It never runs automatically when opening/playing.

Verification: `HomeWindowGlassTests` loads the saved scene and captures matching glass-off/on
960px game frames. It checks supported shader, pane count, transparency, sorting behind frame
and absence of pane colliders/blockers. Manual review: frame/curtains in front, exterior visible,
and hero/UI unobstructed. No standalone build validation is implied.
