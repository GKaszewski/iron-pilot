global using static IronPilot.Logger;
using HarmonyLib;
using ModLoader.Framework;
using ModLoader.Framework.Attributes;
using ModLoader.Framework.Settings;

namespace IronPilot;

[ItemId("gabrielkaszewski.IronPilot")] // Harmony ID for your mod, make sure this is unique
public class Main : VtolMod {
    public static IronPilotSettings Settings { get; private set; }

    private Harmony harmony;

    private void Awake() {
        Settings = BaseSettings.New<IronPilotSettings>(this);
        Settings.Save(); // writes the file on first run so the toggles are easy to find and edit
        harmony = new Harmony("gabrielkaszewski.IronPilot");
        harmony.PatchAll(typeof(Main).Assembly);
        Log($"Loaded. NoBlackout: {Settings.NoBlackout}, NoGDeath: {Settings.NoGDeath}, " +
            $"NoOverstress: {Settings.NoOverstress}, Invincible: {Settings.Invincible}");
    }

    public override void UnLoad() {
        harmony?.UnpatchSelf();
    }
}
