# Delete Dialog Fix

Pressing Delete on anything in the Project window makes Unity read every `.mat` in your project before the "are you sure" prompt shows up. With a pile of BOOTH outfits imported that's 10+ seconds of staring at nothing. This skips the scan unless you're deleting a material.

## Why it's slow

Before the prompt, `ProjectWindowUtil.DeleteAssets` checks whether a material you're deleting has material variant children. The check that's supposed to limit this to `.mat` files is:

```csharp
containsMaterial &= AnyTargetMaterialHasChildren(paths);
```

`&=` evaluates the right side even when `containsMaterial` is already false, so the scan runs on every delete, for every file type.

Unity fixed it in 2022.3.63f1 and 6000.1 ([issue](https://issuetracker.unity3d.com/issues/significant-time-is-taken-by-the-anytargetmaterialhaschildren-method-when-a-large-non-material-asset-is-deleted)). VRChat is pinned to 2022.3.22f1 and 6000.0 never got the fix, so here we are.

On my avatar project (about 5,500 materials) the scan for deleting one texture took 18.8 s the first time and 1.4 s after that. With this package it takes under a millisecond.

## What it changes

- Deleting anything that isn't a `.mat`: the prompt shows up right away.
- Deleting a `.mat`: same as before. Unity still scans so variant children get re-parented.
- On Unity versions that already have the fix it changes nothing.

It's a Harmony patch, using the Harmony that the VRChat SDK (`com.vrchat.base`) already ships.

## Install

Add the [VPM listing](https://vpm.nyako.cat) to ALCOM (or VCC i guess if you still use that)

https://vpm.nyako.cat
