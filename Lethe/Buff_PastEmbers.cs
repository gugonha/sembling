using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerraFX.Interop.Windows;
using static AbilityEffect_DamageBuffWithDisappear;

namespace GugoPilip
{
    internal class Buff_PastEmbers
    {
        public static BUFF_UNIQUE_KEYWORD Past_Embers = Lethe.Patches.CustomBuffs.ParseBuffUniqueKeyword("pastembersphil");

        [HarmonyPatch(typeof(BuffModel), nameof(BuffModel.OnRoundStart_After_Event))] // patching Class BuffModel, targeting the specific method GetMinSpeedAdder
        [HarmonyPostfix]
        private static void Lose10SPRoundStart(BattleUnitModel unit, BATTLE_EVENT_TIMING timing, BuffModel __instance)
        {
            if (__instance.GetMainKeyword() != Past_Embers) { return; }
            int SP = unit.Mp;
            int room = Math.Min(15, SP - (-40));
            unit.TakeMpDamage(null, room, timing, DAMAGE_SOURCE_TYPE.BUFF, out int _);
        }

        [HarmonyPatch(typeof(BuffModel), nameof(BuffModel.GetMinSpeedAdder))] // patching Class BuffModel, targeting the specific method GetMinSpeedAdder
        [HarmonyPostfix]
        private static void IncreaseMinSpeed(BattleUnitModel unit, ref int __result, BuffModel __instance)
        {
            if (__instance.GetMainKeyword() != Past_Embers) { return; }
            __result += 2;
        }

        [HarmonyPatch(typeof(BuffModel), nameof(BuffModel.GetAttackDmgMultiplier))] // patching Class BuffModel, targeting the specific method GetAttackDmgMultiplier
        [HarmonyPostfix]
        private static void IncreaseDamageMul(BattleActionModel action, ref float __result, BuffModel __instance)
        {
            if (__instance.GetMainKeyword() != Past_Embers) { return; }
            if (!action.Model.HasSkillAsDefaultSkill(action.Skill)) { return; }
            __result += 5 * 0.01f; 
        }

        [HarmonyPatch(typeof(BuffModel), nameof(BuffModel.GetAttackLevelAdder))] // patching Class BuffModel, targeting the specific method GetAttackLevelAdder
        [HarmonyPostfix]
        private static void IncreaseOffenseLevel(ref int __result, BuffModel __instance) // NOTE: test this one more in game for me gugo, i'm not sure if this is exactly offense level up? it should be, but its diff from v1 decompile
        {
            if (__instance.GetMainKeyword() != Past_Embers) { return; }
            __result += 2; 
        }

        public static bool hasInstance = false;

       

    }
}
