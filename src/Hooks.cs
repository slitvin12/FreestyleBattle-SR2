using System;
using HarmonyLib;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Damage;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using Il2CppSystem.Collections.Generic;
using MelonLoader;
using UnityEngine;

namespace FreestyleBattle
{
    public static class Hooks
    {
        public static void ApplyAll(HarmonyLib.Harmony harmony)
        {
            if (harmony == null) return;
            try
            {
                harmony.PatchAll(typeof(Hooks).Assembly);
                MelonLogger.Msg("[FreestyleBattle] Harmony patches applied.");
            }
            catch (Exception e)
            {
                MelonLogger.Error("[FreestyleBattle] Harmony PatchAll failed: " + e);
            }
        }

        // Primary vac interception: runs on VacuumItem.Consume(inVac) BEFORE CanCapture() or CreateJoint()
        // can skip an undefeated slime, while leaving plorts/food/chickens/crates completely untouched.
        [HarmonyPatch(typeof(VacuumItem), nameof(VacuumItem.Consume))]
        private static class Patch_Vac_ConsumeAll
        {
            private static bool Prefix(VacuumItem __instance, HashSet<GameObject> inVac)
            {
                if (!Cfg.Enabled || !Cfg.Current.AutoChallengeOnVac) return true;
                if (__instance == null || inVac == null) return true;
                if (__instance._vacMode != VacuumItem.VacMode.VAC) return true;
                if (BattleManager.IsActive) return false;

                try
                {
                    GameObject target = BattleManager.FindVacChallengeTarget(__instance, inVac);
                    if (target != null)
                    {
                        BattleManager.InterceptVac(__instance, target);
                        if (BattleManager.IsActive)
                            return false;
                    }
                }
                catch { }
                return true;
            }
        }

        [HarmonyPatch(typeof(VacuumItem), nameof(VacuumItem.ConsumeVacuumable))]
        private static class Patch_Vac_ConsumeVacuumable
        {
            private static bool Prefix(VacuumItem __instance, GameObject gameObj)
            {
                if (!Cfg.Enabled || gameObj == null) return true;
                if (BattleManager.InterceptVac(__instance, gameObj))
                    return false;
                return true;
            }
        }

        [HarmonyPatch(typeof(VacuumItem), nameof(VacuumItem.CreateJoint))]
        private static class Patch_Vac_CreateJoint
        {
            private static bool Prefix(VacuumItem __instance, Vacuumable vacuumable, ref Joint __result)
            {
                if (!Cfg.Enabled || vacuumable == null) return true;
                if (BattleManager.InterceptVac(__instance, vacuumable.gameObject))
                {
                    __result = null;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(VacuumItem), nameof(VacuumItem.ForceJoint))]
        private static class Patch_Vac_ForceJoint
        {
            private static bool Prefix(VacuumItem __instance, Vacuumable vacuumable)
            {
                if (!Cfg.Enabled || vacuumable == null) return true;
                if (BattleManager.InterceptVac(__instance, vacuumable.gameObject))
                    return false;
                return true;
            }
        }

        [HarmonyPatch(typeof(Vacuumable), nameof(Vacuumable.CanCapture))]
        private static class Patch_Vacuumable_CanCapture
        {
            private static bool Prefix(Vacuumable __instance, ref bool __result)
            {
                if (!Cfg.Enabled || __instance == null) return true;
                if (BattleManager.ShouldBlockCapture(__instance.gameObject))
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        // Auto-unlock slimes shot/expelled from Beatrix's own vacpack so ranch management isn't disrupted.
        // Patches Vacuumable.Launch(LaunchSource) directly (plain enum, no Nullable<T>).
        [HarmonyPatch(typeof(Vacuumable), nameof(Vacuumable.Launch))]
        private static class Patch_Vacuumable_Launch
        {
            private static void Postfix(Vacuumable __instance, Vacuumable.LaunchSource source)
            {
                if (!Cfg.Enabled || __instance == null) return;
                if (source == Vacuumable.LaunchSource.PLAYER)
                {
                    BattleManager.UnlockForVac(__instance.gameObject);
                }
            }
        }

        [HarmonyPatch(typeof(AttackPlayer), nameof(AttackPlayer.DoDamage))]
        private static class Patch_AttackPlayer_DoDamage
        {
            private static bool Prefix(AttackPlayer __instance, GameObject other)
            {
                if (!Cfg.Enabled || __instance == null) return true;
                if (BattleManager.IsActive && BattleManager.IsPlayerObject(other))
                    return false;
                if (BattleManager.InterceptHostileAttack(__instance.gameObject, other))
                    return false;
                return true;
            }
        }

        [HarmonyPatch(typeof(Damager), nameof(Damager.TryToDamage), new[] { typeof(GameObject) })]
        private static class Patch_Damager_TryToDamage
        {
            private static bool Prefix(Damager __instance, GameObject gameObj)
            {
                if (!Cfg.Enabled || __instance == null || gameObj == null) return true;
                if (!BattleManager.IsPlayerObject(gameObj)) return true;
                if (BattleManager.IsActive) return false;
                if (BattleManager.InterceptHostileAttack(__instance.gameObject, gameObj))
                    return false;
                return true;
            }
        }
    }
}
