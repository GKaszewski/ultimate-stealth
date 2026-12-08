global using static StealthMod.Logger;
using HarmonyLib;
using ModLoader.Framework;
using ModLoader.Framework.Attributes;
using ModLoader.Framework.Settings;

namespace StealthMod;

[ItemId("gabrielkaszewski.StealthMod")] // Harmony ID for your mod, make sure this is unique
public class Main : VtolMod {
    public static StealthSettings Settings { get; private set; }

    private Harmony harmony;

    private void Awake() {
        Settings = BaseSettings.New<StealthSettings>(this);
        Settings.Save(); // writes the file on first run so the toggle is easy to find and edit
        harmony = new Harmony("gabrielkaszewski.StealthMod");
        harmony.PatchAll(typeof(Main).Assembly);
        Log($"Loaded. Radar stealth + silent radar: on, IR stealth: {(Settings.IrStealth ? "on" : "off")}");
    }

    public override void UnLoad() {
        harmony?.UnpatchSelf();
    }
}
