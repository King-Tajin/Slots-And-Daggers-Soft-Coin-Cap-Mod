using System;
using System.Reflection;
using BepInEx.Logging;

namespace SoftCoinCap
{
    internal static class CoinCap
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static readonly FieldInfo MaxCoinsField = typeof(PlayerInventory).GetField("maxCoins", Flags);

        private static ManualLogSource log;
        private static int bypassDepth;

        internal static bool Bypassed
        {
            get { return bypassDepth > 0; }
        }

        internal static void Initialize(ManualLogSource logger)
        {
            log = logger;

            if (MaxCoinsField == null)
            {
                log.LogWarning("Could not find the max coins field. Only the property override will remove the hard cap.");
            }
        }

        internal static void EnterBypass()
        {
            bypassDepth++;
        }

        internal static void ExitBypass()
        {
            bypassDepth = Math.Max(0, bypassDepth - 1);
        }

        internal static void LiftCap(PlayerInventory inventory)
        {
            try
            {
                if (MaxCoinsField != null && inventory != null)
                {
                    MaxCoinsField.SetValue(inventory, int.MaxValue);
                }
            }
            catch (Exception e)
            {
                log.LogError(e);
            }
        }

        internal static bool ShouldKeep(int coinsHeld)
        {
            try
            {
                double chance = ChanceFor(coinsHeld);
                return chance >= 1.0 || UnityEngine.Random.value < chance;
            }
            catch (Exception e)
            {
                log.LogError(e);
                return true;
            }
        }

        internal static double ChanceFor(int coinsHeld)
        {
            int over = coinsHeld - Plugin.Threshold.Value;
            if (over <= 0)
            {
                return 1.0;
            }

            double drop = Plugin.Acceleration.Value * Math.Pow(over, Plugin.Exponent.Value);
            return 1.0 / (1.0 + drop);
        }
    }
}
