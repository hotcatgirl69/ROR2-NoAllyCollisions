using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using RoR2;
using UnityEngine;

namespace NoAllyCollisions
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [BepInDependency(RiskOfOptionsCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "SeveredEnvy.NoAllyCollisions";
        public const string NAME = "NoAllyCollisions";
        public const string VERSION = "1.1.0";

        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<bool> Players;
        internal static ConfigEntry<bool> Minions;

        private void Awake()
        {
            Enabled = Config.Bind("General", "Enabled", true,
                "Turns the whole mod on or off.");
            Players = Config.Bind("General", "Players", true,
                "Players pass through each other.");
            Minions = Config.Bind("General", "Minions", true,
                "Drones, turrets and other minions pass through players and each other.");

            Enabled.SettingChanged += (_, _) => ReapplyAll();
            Players.SettingChanged += (_, _) => ReapplyAll();
            Minions.SettingChanged += (_, _) => ReapplyAll();

            if (Chainloader.PluginInfos.ContainsKey(RiskOfOptionsCompat.GUID))
                RiskOfOptionsCompat.Init(Info.Location);

            CharacterBody.onBodyStartGlobal += IgnoreRigidbodyCollisions;
            new Harmony(GUID).PatchAll();
        }

        internal static bool ShouldPass(CharacterBody a, CharacterBody b)
        {
            if (!Enabled.Value || !a || !b || a == b)
                return false;
            if (a.teamComponent.teamIndex != TeamIndex.Player || b.teamComponent.teamIndex != TeamIndex.Player)
                return false;
            if (a.isPlayerControlled && b.isPlayerControlled)
                return Players.Value;
            return Minions.Value;
        }

        // Flying drones use real physics instead of CharacterMotor, so their pairs are set
        // when a body spawns, and again for everyone when a setting changes.
        private static void IgnoreRigidbodyCollisions(CharacterBody body)
        {
            if (!body.TryGetComponent(out Collider collider))
                return;
            foreach (CharacterBody other in CharacterBody.readOnlyInstancesList)
            {
                if (other != body && other.TryGetComponent(out Collider otherCollider))
                    Physics.IgnoreCollision(collider, otherCollider, ShouldPass(body, other));
            }
        }

        private static void ReapplyAll()
        {
            foreach (CharacterBody body in CharacterBody.readOnlyInstancesList)
                if (body)
                    IgnoreRigidbodyCollisions(body);
        }
    }

    // Walking characters ask this before treating a collider as solid; say no for allies.
    [HarmonyPatch(typeof(CharacterMotor), nameof(CharacterMotor.IsColliderValidForCollisions))]
    internal static class MotorPatch
    {
        private static void Postfix(CharacterMotor __instance, Collider coll, ref bool __result)
        {
            if (__result && coll.TryGetComponent(out CharacterBody other)
                && __instance.TryGetComponent(out CharacterBody self)
                && Plugin.ShouldPass(self, other))
                __result = false;
        }
    }
}
