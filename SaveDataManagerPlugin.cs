using Bep = BepInEx;
using HL = HarmonyLib;
using UE = UnityEngine;
using CG = System.Collections.Generic;
using IO = System.IO;
using Json = Newtonsoft.Json;

namespace Silksong.SaveDataManager;

[Bep.BepInAutoPlugin(id: "silk.song.savedatamanager", "SaveDataManager", "1.0.0")]
public partial class SaveDataManagerPlugin : Bep.BaseUnityPlugin
{
    internal static SaveDataManagerPlugin? Instance;

    internal CG.List<(string GUID, IOnceSaveDataMod Mod)> onceSaveDataMods = new();

    private void Start()
    {
        Instance = this;
        foreach (var (_, mod) in Bep.Bootstrap.Chainloader.PluginInfos)
        {
            if (mod.Instance is IOnceSaveDataMod modInstance)
            {
                Logger.LogInfo($"{mod.Metadata.GUID} is a save data mod");
                onceSaveDataMods.Add((mod.Metadata.GUID, modInstance));
            }
            else
            {
                Logger.LogInfo($"{mod.Metadata.GUID} is not a save data mod");
            }
        }
        new HL.Harmony("silk.song.savedatamanager").PatchAll();
    }

    private static Json.JsonSerializerSettings jsonSettings = new()
    {
        TypeNameHandling = Json.TypeNameHandling.Auto
    };

    [HL.HarmonyPatch(typeof(GameManager), nameof(GameManager.SetLoadedGameData), typeof(SaveGameData), typeof(int))]
    private static class OnceLoadHook
    {
        private static void Postfix(int saveSlot)
        {
            var mods = Instance!.onceSaveDataMods;

            if (saveSlot == 0)
            {
                foreach (var (_, mod) in mods)
                {
                    mod.UntypedOnceSaveData = null;
                }
                return;
            }

            // Other platforms are not relevant for modding.
            var platform = (DesktopPlatform)Platform.Current;

            var saveDir = IO.Path.Combine(platform.saveDirPath, "Modded", saveSlot.ToString());

            foreach (var (guid, mod) in mods)
            {
                var saveFileName = IO.Path.Combine(saveDir, guid + ".json");
                try
                {
                    using var file = IO.File.OpenText(saveFileName);
                    using var reader = new Json.JsonTextReader(file);
                    var ser = Json.JsonSerializer.CreateDefault(jsonSettings);
                    var obj = ser.Deserialize(reader, mod.OnceSaveDataType);
                    mod.UntypedOnceSaveData = obj;
                    Instance!.Logger.LogInfo($"Loaded save data for mod {guid}, slot {saveSlot}");
                }
                catch (IO.FileNotFoundException)
                {
                    mod.UntypedOnceSaveData = null;
                }
                catch (System.Exception err)
                {
                    mod.UntypedOnceSaveData = null;
                    Instance!.Logger.LogError($"Error loading save data for mod {guid}, slot {saveSlot}: {err}");
                }
            }
        }
    }

    [HL.HarmonyPatch(typeof(GameManager), nameof(GameManager.StartNewGame))]
    private static class SetupHook
    {
        private static void Postfix(GameManager __instance)
        {
            var saveSlot = __instance.profileID;
            if (saveSlot == 0)
            {
                return;
            }

            var mods = Instance!.onceSaveDataMods;
            var platform = (DesktopPlatform)Platform.Current;
            var saveDir = IO.Path.Combine(platform.saveDirPath, "Modded", saveSlot.ToString());

            IO.Directory.CreateDirectory(saveDir);

            foreach (var (guid, mod) in mods)
            {
                var data = mod.UntypedOnceSaveData;
                if (data == null)
                {
                    continue;
                }

                var saveFileName = IO.Path.Combine(saveDir, guid + ".json");
                try
                {
                    using var file = IO.File.CreateText(saveFileName);
                    using var writer = new Json.JsonTextWriter(file);
                    var ser = Json.JsonSerializer.CreateDefault(jsonSettings);
                    ser.Serialize(writer, data);
                    Instance!.Logger.LogInfo($"Saved save data for mod {guid}, slot {saveSlot}");
                }
                catch (System.Exception err)
                {
                    Instance!.Logger.LogError($"Error saving data for mod {guid}, slot {saveSlot}: {err}");
                }
            }
        }
    }
}
