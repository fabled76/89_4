from pathlib import Path
import shutil
R=Path(__file__).resolve().parents[1];P=R.parent
for d in ('source/masters/profile','source/masters/three_quarter','runtime/character','runtime/contact','runtime/silhouette','previews'):(R/d).mkdir(parents=True,exist_ok=True)
for view,old in [('profile',P/'revision_03_walk/source'),('three_quarter',P/'revision_05_walk/three_quarter/source')]:
    for name in ('rig_atlas_generated.png','profile_authority.png','part_torso.png','part_arm.png','part_leg.png'):
        source=old/name
        if not source.exists() and name=='profile_authority.png':source=old/'profile_authority.png'
        shutil.copy2(source,R/'source/masters'/view/name)
    # Static far-side patches were not originally exported individually; extract once.
    from PIL import Image
    if view=='three_quarter':
        atlas=Image.open(old/'rig_atlas_generated.png').convert('RGBA')
        arm=atlas.crop((840,90,1005,840)).resize((59,240),Image.Resampling.LANCZOS)
        leg=atlas.crop((1450,70,1700,885)).resize((90,342),Image.Resampling.LANCZOS)
        adjusted=Image.new('RGBA',leg.size);adjusted.alpha_composite(leg,(0,7));leg=adjusted
    else:
        arm=Image.open(old/'part_arm.png');leg=Image.open(old/'part_leg.png')
    arm.save(R/'source/masters'/view/'part_arm_far.png');leg.save(R/'source/masters'/view/'part_leg_far.png')
shutil.copy2(P/'source/owner_selected_working_reference.png',R/'source/owner_selected_unchanged.png')
shutil.copy2(P/'revision_05_walk/three_quarter/source/room_reference.png',R/'source/room_reference.png')
shutil.copy2(P/'revision_05_walk/three_quarter/runtime/character/settled.png',R/'source/R05_settled.png')
