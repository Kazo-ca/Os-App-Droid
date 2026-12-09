> [Version française](../fr/README.md)

# Kazo Droid: documentation

Kazo Droid (`ca.kazo.droid`) runs Android inside Kazo OS. The full plan, its decisions A1 to A8 and
ADRs 0001 to 0004 are in the Os-x86 repository:
[Android plan](https://github.com/Kazo-ca/Os-x86/blob/android/base/docs/en/android-plan.md).
This repository only does the "app" part. The unkernel engine, the image import, the network and the
screen session are in Os-x86 (work items 2 to 5).

## Decisions that touch this repository (2026-12-08)

| Decision | Content |
| --- | --- |
| A1 | unkernel is a second engine of Os-x86; Kazo Droid is a separate app that goes through `Ix86`. |
| A3 | Kazo hosts nothing. The app gives the download link, and the user picks the file at first start. |
| A4 | The wasm kernel and the GL renderer are in the Os-x86 Feature. The Android pack only holds `android.erofs` and its manifest. |
| A5 | A snapshot is kept after the first start. |
| A7 | Name "Kazo Droid", identifier `ca.kazo.droid`, repository `Kazo-ca/Os-App-Droid`. |
| A8 | This repository's CI builds the Android pack and publishes it in its GitHub releases, with the sources. |

## Work items of this repository (series `droid/base`)

| # | Work item | Branch | Content | Done when |
| --- | --- | --- | --- | --- |
| 6 | Setup | `droid/1-setup` | `Kazo.Droid` solution, `ca.kazo.droid` manifest, placeholder window, Store listing, Kazo OS 3.6.1 | CI green |
| 7 | Android pack | to come | CI that builds `android.erofs` from the pinned wasmdroid project (Linux, root, loop mounts), publishes the `.x86pack` pack and the GPL sources | Pack published and checkable |
| 8 | Kazo Droid app | to come | First-start assistant, screen, touch, buttons, sound, `.apk` by double-click, message in unsupported browsers | Android up to the home screen; an APK installed |
| 9 | Snapshot | to come | With Os-x86: resume the snapshot at start | Second start in a few seconds |
| 10 | Store | to come | Final listing, screenshots, publication | App in the Store |

Work items 7 to 10 wait for Os-x86 work items 2, 3 and 5.

## Good to know

- The placeholder window does not declare its dependency on Os-x86 yet. Os-x86 is not in the Store: a
  mandatory dependency would make the development host and the CI's short test on the trimmed Kazo OS
  refuse the app (Kazo ADR 0248). Work item 8, which calls `Ix86`, adds the mandatory dependency on
  `ca.kazo.x86`, the `external/Os-x86` submodule (on `android/base`, same Kazo OS) and a development
  host with the Feature, as BoxedWine does.
