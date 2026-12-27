# Gesture Manager Pro icon

Edit [icon.svg](../docs/assets/icon.svg) on its 256 × 256 canvas. The localized READMEs display this SVG directly. Unity uses the [generated PNG](../Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png) for the component and prefab.

Use Node.js 22 or newer. Run `npm ci --ignore-scripts` in this directory, then use one of these commands.

- `npm run build` exports the PNG if it has changed.
- `npm run watch` exports on save until you press Ctrl+C.
- `npm run check` verifies the committed PNG without writing files.

Commit the SVG and PNG together. Keep the PNG's Unity `.meta` file and GUID unchanged.
