using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace SoftCoinCap
{
    [BepInPlugin("com.king_tajin.softcoincap", "Soft Coin Cap", "0.4.0")]
    [BepInProcess("Slots and Daggers.exe")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ConfigEntry<int> Threshold;
        internal static ConfigEntry<float> Acceleration;
        internal static ConfigEntry<float> Exponent;
        internal static ConfigEntry<float> VanishSpeed;

        private void Awake()
        {
            Threshold = Config.Bind("Coins", "Threshold", 90, new ConfigDescription("Coins you can hold before each new coin has a chance to not be kept", new AcceptableValueRange<int>(0, 1000)));
            Acceleration = Config.Bind("Coins", "Acceleration", 0.00044181f, new ConfigDescription("Scales how quickly the chance of keeping a coin drops. With k coins above the threshold the chance is 1 / (1 + this value x k ^ Exponent). Use 0 for no drop at all", new AcceptableValueRange<float>(0f, 1f)));
            Exponent = Config.Bind("Coins", "Exponent", 3.6236f, new ConfigDescription("How sharply the chance falls. Low values decline gradually, high values stay near 100% and then drop off quickly", new AcceptableValueRange<float>(1f, 10f)));

            VanishSpeed = Config.Bind("Visuals", "VanishSpeed", 0.16f, new ConfigDescription("How fast a lost coin spins, shrinks and rises away. Lower is slower and floatier, higher is faster", new AcceptableValueRange<float>(0.05f, 5f)));

            CoinCap.Initialize(Logger);

            Harmony harmony = new Harmony("com.king_tajin.softcoincap");
            foreach (Type patch in new[] { typeof(MaxCoinsGetterPatch), typeof(InventoryStartPatch), typeof(AddCoinPatch), typeof(LoadedSessionPatch), typeof(CoinsFromAbovePatch) })
            {
                try
                {
                    harmony.PatchAll(patch);
                }
                catch (Exception e)
                {
                    Logger.LogError(e);
                }
            }

            Logger.LogInfo("Soft Coin Cap loaded");
        }
    }
}
