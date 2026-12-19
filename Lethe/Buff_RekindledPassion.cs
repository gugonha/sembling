using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerraFX.Interop.Windows;

namespace GugoPilip
{
    internal class Buff_RekindledPassion
    {
        public static BUFF_UNIQUE_KEYWORD Rekindled_Passion = Lethe.Patches.CustomBuffs.ParseBuffUniqueKeyword("bluerekindledpassion");

        public static bool Verify_PilipRekindled(BattleUnitModel __instance)
        {
            if (__instance.GetUnitID() != Passive_AbladeAblaze.pilipUnitId) { return false; }
            if (__instance.GetActivatedBuf(Rekindled_Passion) == null) { return false; }
            return true;
        }


        [HarmonyPatch(typeof(BuffModel), nameof(BuffModel.GetAttackLevelAdder))]
        [HarmonyPostfix]
        private static void IncreaseOffenseLevelByBurn(BattleUnitModel unit, BuffModel __instance, ref int __result)
        {
            if (__instance.GetMainKeyword() != Rekindled_Passion) { return; }
            BuffInfo a = unit.GetActivatedBuf(BUFF_UNIQUE_KEYWORD.Combustion);
            if (a == null) { return; }
            int stack = a.GetStack();
            int adder = stack / 10;
            if (adder > 3) { adder = 3; }
            __result += adder;
        }

        [HarmonyPatch(typeof(BattleUnitModel), nameof(BattleUnitModel.OnRoundStart_After_Event))]
        [HarmonyPostfix]
        private static void SpendScorchfield(BATTLE_EVENT_TIMING timing, BattleUnitModel __instance)
        {
            if (!Verify_PilipRekindled(__instance)) { return; }
            BattleUnitBuffManager bufManager = Singleton<BattleUnitBuffManager>.Instance;
            if (bufManager == null)
            {
                Main.log.LogError("BufManager was null, stopping Rekindled scorchfield consume");
                return;
            }

            StageBuffManager stageBufManager = bufManager._stageBuffManager;
            if (stageBufManager == null || stageBufManager._stageBuffDictionary == null)
            {
                Main.log.LogError("StageBuffManager or dictionary was null.");
                return;
            }

            if (!stageBufManager._stageBuffDictionary.TryGetValue(BUFF_UNIQUE_KEYWORD.FireField, out StageBuffModel scorchfield)
                || scorchfield == null)
            {
                Main.log.LogError("Couldn't find scorchfield.");
                return;
            }

            int a = stageBufManager.GetCurrentStack(BUFF_UNIQUE_KEYWORD.FireField);
            if (a >= 20)
            {
                scorchfield.SubStack(20, timing, __instance);
                __instance.AddBuff_Giver(BUFF_UNIQUE_KEYWORD.AttackUp, 2, __instance, timing, 0, 0, ABILITY_SOURCE_TYPE.BUFF, null, out _, out _, out _, out _);
                __instance.AddBuff_Giver(BUFF_UNIQUE_KEYWORD.DefenseUp, 2, __instance, timing, 0, 0, ABILITY_SOURCE_TYPE.BUFF, null, out _, out _, out _, out _);
            }
            else if (a >= 10)
            {
                scorchfield.SubStack(10, timing, __instance);
                __instance.AddBuff_Giver(BUFF_UNIQUE_KEYWORD.AttackUp, 1, __instance, timing, 0, 0, ABILITY_SOURCE_TYPE.BUFF, null, out _, out _, out _, out _);
                __instance.AddBuff_Giver(BUFF_UNIQUE_KEYWORD.DefenseUp, 1, __instance, timing, 0, 0, ABILITY_SOURCE_TYPE.BUFF, null, out _, out _, out _, out _);
            }
        }

       
    }
}
