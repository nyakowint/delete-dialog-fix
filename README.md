### Non-material Delete Fix

Patches the Editor to stop checking EVERY MATERIAL when deleting a non-material. Unity moment indeed :p

In vrchat's supported unity versions pressing Delete on anything in the Project tab makes Unity check every material in your project before the delete confirmation shows up. 
This is really mfing annoying if you have a lot of materials (BOOTH outfits or whatever)

## Changed behavio(u)r

- A non material (anything that isn't `.mat`): Delete confirmation should show up faster or instantly
- Deleting a material file (.mat): Behavior is unchanged so unity can reparent your material variants children or whatnot. for now maybe
- It's fixed in 6.1 and newer so it won't have any effect in your non vrchat u6 projects

## Install

Add the [VPM listing](https://vpm.nyako.cat) to ALCOM (or VCC i guess if you still use that)

https://vpm.nyako.cat


## Bug evaluation (ft. clanker)

Before prompting you `ProjectWindowUtil.DeleteAssets` checks whether a material you're deleting has material variant children. It's supposed to limit this to only materials but it has a bug:

```csharp
containsMaterial &= AnyTargetMaterialHasChildren(paths);
```

`&=` evaluates the right side even when `containsMaterial` is already false, so the scan runs on every delete, for every file type.

Unity fixed it in 2022.3.63f1 and 6000.1 ([issue tracker link](https://issuetracker.unity3d.com/issues/significant-time-is-taken-by-the-anytargetmaterialhaschildren-method-when-a-large-non-material-asset-is-deleted)). 
VRChat is pinned to 2022.3.22f1 and 6000.0 never got the fix, so here we are.

On my avatar project w/ about 5,500 materials the scan for deleting one texture took 18.8 s the first time and 1.4 s after that. With this package it takes under a millisecond according to claudius claudington.
