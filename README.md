# AntreasKouloumis UTK

Reusable Unity toolkit used across my projects.

- **Animations**: animation handlers (move, rotate, scale, fade, colour) driven by `AnimationData`
- **Collections**: cache, catalog and index ScriptableObject collections with custom inspectors
- **Extensions / Utilities**: general extension and utility libraries
- **Gui**: horizontal and vertical 3D layout groups driven by `LayoutData`
- **Attributes**: `[Button]` and `[ReadOnly]` inspector attributes
- **Editor**: folder colour coding, collection editors, live-edit switch for this package
- **Sprites**: gradients, nine-slices, resolution and transparency helpers

## Install

Requires UniTask in the project (Unity packages cannot declare git dependencies):

```
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.11",
"com.antreaskouloumis.utk": "https://github.com/AntreasKouloumis/AntreasKouloumisUTK.git#v1.0.0"
```

## Data

Toolkit components load their data through `DataProvider`. Each project registers its own loader once at startup:

```csharp
DataProvider.Register(new MyDataProvider()); // implements IDataProvider
```

## Editing the toolkit from a project

Click the **UTK** button in the main toolbar (next to Play), or use **Tools > AntreasKouloumis UTK**.

- **UTK: v1.x.x** means the project uses the released version from GitHub.
- **UTK: LIVE** means the project uses your local clone (default: a folder named `AntreasKouloumisUTK` next to the project), so edits apply immediately.

To release changes: commit in the UTK folder, bump `version` in `package.json`, then

```
git tag v1.1.0
git push origin main --tags
```

and click the button to switch the project back to the released version.
