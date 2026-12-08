using HarmonyLib;
using UnityEngine;

namespace IronPilot;

internal static class Player {
    public static bool Owns(Component component) {
        var scene = FlightSceneManager.instance;
        var player = scene ? scene.playerActor : null;
        return player && component.transform.IsChildOf(player.transform);
    }
}

// BlackoutEffect turns sustained G into gAccum (the black/red screen fade) and kills the pilot when
// instantaneous G exceeds instantaneousGDeath. gAccum only drives the visual/audio fade.
[HarmonyPatch(typeof(BlackoutEffect), nameof(BlackoutEffect.FixedUpdate))]
internal static class BlackoutPatch {
    private static void Prefix(BlackoutEffect __instance) {
        if (Main.Settings.NoGDeath && Player.Owns(__instance))
            __instance.instantaneousGDeath = float.PositiveInfinity; // also covers the LateUpdate check
    }

    private static void Postfix(BlackoutEffect __instance) {
        if (Main.Settings.NoBlackout && !__instance.accelDied && Player.Owns(__instance))
            __instance.gAccum = 0f;
    }
}

// All damage goes through Health.Damage. Overstress is VehiclePart's G routine, its only caller
// with the "G-Force Damage" message. Health.Kill (scripted kills, mission events) is left alone.
[HarmonyPatch(typeof(Health), nameof(Health.Damage))]
internal static class DamagePatch {
    private const string GForceDamage = "G-Force Damage";

    private static bool Prefix(Health __instance, string message) {
        var settings = Main.Settings;
        if (!settings.Invincible && !(settings.NoOverstress && message == GForceDamage))
            return true;
        return !Player.Owns(__instance);
    }
}
