using HarmonyLib;
using Il2Cpp;

namespace WalkWhileEating
{
    [HarmonyPatch(typeof(PlayerManager), "UseFoodInventoryItem")]
    internal static class UseFoodPatch
    {
        private static void Postfix(bool __result)
        {
            if (__result)
                WalkWhileEatingMod.Begin();
        }
    }

    // canned food: the bar only launches after the can is opened
    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.OpenAndUseFoodInventoryItem))]
    internal static class OpenAndUseFoodPatch
    {
        private static void Postfix() => WalkWhileEatingMod.Begin();
    }

    [HarmonyPatch(typeof(PlayerManager), "DrinkFromWaterSupply")]
    internal static class DrinkPatch
    {
        private static void Postfix(bool __result)
        {
            if (__result)
                WalkWhileEatingMod.Begin();
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.PlayerCanSprint))]
    internal static class SprintPatch
    {
        private static void Postfix(ref bool __result)
        {
            if (WalkWhileEatingMod.Active)
                __result = false;
        }
    }

    // The progress bar panel counts as a full-screen overlay (InterfaceManager.s_IsOverlayActive), and the movement,
    // look and freeze code all bail out when it's set. Clear it for just those calls while only the bar is open;
    // the game recomputes the flag every LateUpdate anyway.
    internal static class OverlayMask
    {
        private static int s_cacheFrame = -1;
        private static bool s_otherOverlay;

        internal static bool Enter()
        {
            if (!WalkWhileEatingMod.Active || !InterfaceManager.s_IsOverlayActive || OtherOverlayOpen())
                return false;
            InterfaceManager.s_IsOverlayActive = false;
            return true;
        }

        internal static void Exit(bool masked)
        {
            if (masked)
                InterfaceManager.s_IsOverlayActive = true;
        }

        private static bool OtherOverlayOpen()
        {
            int frame = UnityEngine.Time.frameCount;
            if (frame == s_cacheFrame)
                return s_otherOverlay;
            s_cacheFrame = frame;
            s_otherOverlay = false;
            foreach (var panel in InterfaceManager.GetInstance().m_PanelCache.Values)
                if (panel.IsEnabled() && panel.IsOverlayPanel() && panel.TryCast<Panel_GenericProgressBar>() == null)
                {
                    s_otherOverlay = true;
                    break;
                }
            return s_otherOverlay;
        }
    }

    // reads the move input (InputWalk); skipped entirely while the overlay flag is set
    [HarmonyPatch(typeof(vp_FPSPlayer), "Update")]
    internal static class PlayerUpdatePatch
    {
        private static void Prefix(out bool __state) => __state = OverlayMask.Enter();
        private static void Postfix(bool __state) => OverlayMask.Exit(__state);
    }

    // mouse look
    [HarmonyPatch(typeof(vp_FPSCamera), "Update")]
    internal static class CameraUpdatePatch
    {
        private static void Prefix(out bool __state) => __state = OverlayMask.Enter();
        private static void Postfix(bool __state) => OverlayMask.Exit(__state);
    }

    [HarmonyPatch(typeof(vp_FPSCamera), "FixedUpdateInternal")]
    internal static class CameraFixedUpdatePatch
    {
        private static void Prefix(out bool __state) => __state = OverlayMask.Enter();
        private static void Postfix(bool __state) => OverlayMask.Exit(__state);
    }

    // zeroes the move vector; the other freeze conditions (shelter, fade, vehicle, m_FreezeMovement) stay intact
    [HarmonyPatch(typeof(vp_FPSController), "ShouldFreezeMovement")]
    internal static class FreezePatch
    {
        private static void Prefix(out bool __state) => __state = OverlayMask.Enter();
        private static void Postfix(bool __state) => OverlayMask.Exit(__state);
    }
}
