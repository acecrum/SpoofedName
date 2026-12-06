using HarmonyLib;

namespace SpoofedName;

[HarmonyLib.HarmonyPatch(typeof(NicknameSync), nameof(NicknameSync.MyNick), MethodType.Setter)]
public class HarmonyPatch
{
    public static void Prefix(NicknameSync __instance, ref string? value)
    {
        if (__instance == null) return;
        
        var hub = __instance.gameObject.GetComponent<ReferenceHub>();

        if (hub == null || hub.isLocalPlayer || hub.authManager == null) return;

        var userId = hub.authManager.UserId;
        if (userId == null) return;
        
        if (SpoofPlugin._jsonSaving != null && SpoofPlugin._jsonSaving.TryGet(userId, out var spoofName) && !string.IsNullOrWhiteSpace(spoofName))
        {
            value = spoofName;
        }
    }
}