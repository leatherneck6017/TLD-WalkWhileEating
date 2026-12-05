using Il2Cpp;
using Il2CppInterop.Runtime;
using MelonLoader;
using UnityEngine;

namespace WalkWhileEating
{
    public class WalkWhileEatingMod : MelonMod
    {
        // true from the moment an eat/drink bar is launched until it's gone
        internal static bool Active;
        private static int s_startFrame, s_barSeenFrame;

        public override void OnUpdate()
        {
            if (!Active)
                return;
            if (InterfaceManager.IsPanelEnabled(Il2CppType.Of<Panel_GenericProgressBar>()))
                s_barSeenFrame = Time.frameCount;
            // End once the bar has been gone for a few frames; the panel lingers a moment after the eat/drink
            // callback and the overlay flag lags a frame behind it, which caused a short stop at the end.
            else if (Time.frameCount - s_startFrame > 10 && Time.frameCount - s_barSeenFrame > 3)
                Active = false;
        }

        internal static void Begin()
        {
            if (Active)
                return;
            Active = true;
            s_startFrame = s_barSeenFrame = Time.frameCount;
        }
    }
}
