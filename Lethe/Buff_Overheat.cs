using HarmonyLib;

namespace GugoPilip
{
    internal class Buff_Overheat
    {
        public static BUFF_UNIQUE_KEYWORD Overheat = Lethe.Patches.CustomBuffs.ParseBuffUniqueKeyword("overheatphil");

        [HarmonyPatch(typeof(BuffModel), nameof(BuffModel.GetAttackDmgMultiplier))]
        [HarmonyPostfix]
        private static void IncreaseDamageMul(BattleActionModel action, ref float __result, BuffModel __instance)
        {
            if (__instance.GetMainKeyword() != Overheat) { return; }
            __result += 30 * 0.01f;
        }

        [HarmonyPatch(typeof(SkillModel), nameof(SkillModel.GetAttackDmgMultiplier))] // patching Class SkillModel, targeting the specific method GetAttackDmgMultiplier
        [HarmonyPrefix]
        private static void IncreaseDamageTaken(BattleActionModel action, CoinModel coin, BattleUnitModel target, ref float __result, SkillModel __instance)
        {
            if (target.GetActivatedBuf(Overheat) == null) { return; }
            __result += 40 * 0.01f;
        }
    }
}
