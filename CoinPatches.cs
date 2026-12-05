using HarmonyLib;

namespace SoftCoinCap
{
    [HarmonyPatch(typeof(PlayerInventory), nameof(PlayerInventory.MaxCoins), MethodType.Getter)]
    internal static class MaxCoinsGetterPatch
    {
        private static void Postfix(ref int __result)
        {
            __result = int.MaxValue;
        }
    }

    [HarmonyPatch(typeof(PlayerInventory), "Start")]
    internal static class InventoryStartPatch
    {
        private static void Postfix(PlayerInventory __instance)
        {
            CoinCap.LiftCap(__instance);
        }
    }

    [HarmonyPatch(typeof(PlayerInventory), nameof(PlayerInventory.AddCoin))]
    internal static class AddCoinPatch
    {
        private static bool Prefix(PlayerInventory __instance, Coin coin)
        {
            if (CoinCap.Bypassed || coin == null)
            {
                return true;
            }

            if (CoinCap.ShouldKeep(__instance.TotalCoins))
            {
                return true;
            }

            CoinVanish.Begin(coin);
            return false;
        }
    }

    [HarmonyPatch(typeof(PlayerInventory), nameof(PlayerInventory.ApplyLoadedGameSession))]
    internal static class LoadedSessionPatch
    {
        private static void Prefix()
        {
            CoinCap.EnterBypass();
        }

        private static void Finalizer()
        {
            CoinCap.ExitBypass();
        }
    }

    [HarmonyPatch]
    internal static class CoinsFromAbovePatch
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(UIFeedbackManager), "SpawnCoinsFromAboveCorountine"));
        }

        private static void Prefix()
        {
            CoinCap.EnterBypass();
        }

        private static void Finalizer()
        {
            CoinCap.ExitBypass();
        }
    }
}
