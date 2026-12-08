using HarmonyLib;

namespace StealthMod.Main;

internal static class Player
{
    public static bool Is(Actor actor)
    {
        var scene = FlightSceneManager.instance;
        return actor != null && scene != null && actor == scene.playerActor;
    }
}

// Every radar (search, TWS, STT, radar-missile seekers) gets its return signal from
// Actor.GetRadarCrossSection. Zero RCS means zero signal, which is always below threshold.
[HarmonyPatch(typeof(Actor), nameof(Actor.GetRadarCrossSection))]
internal static class RadarStealthPatch
{
    private static void Postfix(Actor __instance, ref float __result)
    {
        if (Player.Is(__instance))
            __result = 0f;
    }
}

// Every HeatSeeker tracks only emitters in its visibleEmitters list, which this method fills.
// Dropping the player's emitters blinds IR missiles and IR seekers in all modes, hard lock included.
[HarmonyPatch(typeof(HeatSeeker), nameof(HeatSeeker.RecalculateVisibility))]
internal static class IrStealthPatch
{
    private static void Postfix(HeatSeeker __instance)
    {
        if (!Main.Settings.IrStealth)
            return;

        var list = __instance.visibleEmitters;
        var kept = 0;
        for (var i = 0; i < __instance.visEmittersCount; i++)
        {
            var emitter = list[i];
            if (emitter && Player.Is(emitter.actor))
                continue;
            list[kept++] = emitter;
        }
        __instance.visEmittersCount = kept;
    }
}

// Every RWR (player, AI, AWACS datalink, anti-radiation missile seekers, MP remote pings) learns
// about radar emissions through ModuleRWR.OnPing. Dropping pings sourced from the player's aircraft
// makes its radar undetectable: no RWR spikes, no lock warnings, nothing for ARMs to home on.
[HarmonyPatch(typeof(ModuleRWR), nameof(ModuleRWR.OnPing))]
internal static class SilentRadarPatch
{
    private static bool Prefix(ModuleRWR __instance, Actor sourceActor)
    {
        return !Player.Is(sourceActor) || Player.Is(__instance.myActor);
    }
}
