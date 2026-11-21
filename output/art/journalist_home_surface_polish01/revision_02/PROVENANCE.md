# R02 provenance and limits

This is the owner's bounded clarification to the current home surface task: larger boards/plaster and quieter detail, with one preferred package. Original home Stucco_Quiet/Wood_Quiet, HOME_SURFACES_01 exports and all earlier dependencies remain unchanged.

Existing photographic material provenance is retained from the current home: Poly Haven CC0 white_stucco_02 (Dimitrios Savva) and old_wooden_floor_02 (Charlotte Baglioni / Jenelle van Heerden). Their historical source files/license chain remain in place; source/TextureProvenance.json and TextureLicense.txt are copied references. No new photos, purchases, library search, furniture art or character generation.

Two built-in image_gen edits reworked the existing material identities. Wood was constrained by an explicitly authored8-course/staggered-joint layout; plaster by larger soft trowel forms. Current R10 room screenshot was a style/detail reference only. Exact prompts and untouched1254² outputs are retained. No whole room was generated or cropped to obtain textures. Model version is not exposed. Accepted rasters, rather than stochastic regeneration, are pinned as the art source.

C#/System.Drawing uniformly resamples accepted flat art to2048, controls local contrast, sets declared neutral pigment means, pair-matches the outer24px edges and adds a thin repeat-boundary board seam. It does not stretch the old source pattern, globally blur a photo, add random grain or bake room lighting. Larger physical dimensions follow the documented8-course construction and separate floor/lower-wall shader UV settings; this intentionally supersedes R01's unchanged-size pattern constraint under the newer owner instruction.

The editable master is the accepted **flat raster + construction guide + parameterized recipe**, not a layered painting. Existing R10, furniture and prop files are read only for projection/masks and never rewritten. All external paths used for masks are recorded with hashes; preserve their dependencies.

Room references are actual current-R10 Unity captures from output/journalist_home/camera_surface_polish/final/. Warm after and dim ambient after are **offline UV-ratio mockups**, not new engine evidence. Scene-derived foreground masks and a conservative captured-R10 safety contour protect fixed art. Current direct light can still turn the fixed hero orange; no character or light recolour is hidden in the surface exports. Unit-neutral material charts are computed separately; dim ambient is not called neutral-lit. Real imported R02 views remain programmer-owned.
