This is a Silksong mod that manages save slot-specific data on behalf of other mods.

# How to use

In your mod's plugin class, implement the `IOnceSaveDataMod<T>` interface, setting T to a class
that stores your mod's save data:

```csharp
using BepInEx;
using Silksong.SaveDataManager;

public class ExamplePlugin : BaseUnityPlugin, IOnceSaveDataMod<SaveData>
{
    public SaveData? OnceSaveData { get; set; }
}
```

When the game creates a new save file (specifically, at the end of GameManager.StartNewGame),SaveDataManager will read and store the value of the OnceSaveData property; each time the player loads
an existing file, it will read back the stored value and write it to that same property.

You may leave OnceSaveData null to indicate that no data is to be stored for your mod (for example
if its functionality is disabled). SaveDataManager itself will set the property to null whenever the
player goes to the title screen or there is otherwise no save data in a slot for your mod.

# Storage location

Modded save data files are stored in a `Modded` directory alongside the vanilla save files.
For mods that use once-save data, these data are stored in `Modded/OncePerSave/N/GUID.json.dat`, where N
is the number of the slot and GUID is the GUID of the mod.
