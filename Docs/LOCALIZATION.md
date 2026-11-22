# English/Russian localization — current home

Use Unity's Localization Tables window and the existing **Prototype** String Table Collection under `Assets/_Game/Localization/Tables/`. Add a stable key and both en/ru values; edit the existing EvidenceDefinition assets under Data/Prologue and HomeDefinition through their Inspector keys/page arrays. Never localize IDs, flags, filenames or class names. No code edits are needed for new text/pages.

F1 then1/2 switches EN/RU; locale preference key is `89.4.locale`. The current company/product identity is89.4. The home controls key is `home.ui.controls`, with no radio/Shift hint. Historical strings may remain inside the shared table; the old seed/scene installers are archived and must not be used to recreate the home. String Tables are authoritative.

TMP uses `Assets/_Game/Localization/Fonts/PrototypeCyrillic SDF.asset` and its retained source font. Keep Cyrillic including Ё/ё and punctuation in the atlas; Font Asset Creator can add needed glyphs. Verify fonts and both locales in Unity, document overflow and missing glyph warnings. Core localization, IDs and table GUIDs are preserved.
