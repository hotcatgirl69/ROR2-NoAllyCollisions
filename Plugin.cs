using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using RoR2;
using UnityEngine;

namespace NoAllyCollisions
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "SeveredEnvy.NoAllyCollisions";
        public const string NAME = "NoAllyCollisions";
        public const string VERSION = "1.0.0";

        internal static ConfigEntry<bool> Players;
        internal static ConfigEntry<bool> Minions;

        private void Awake()
        {
            Players = Config.Bind("General", "Players", true,
                "Players pass through each other.");
            Minions = Config.Bind("General", "Minions", true,
                "Drones, turrets and other minions pass through players and each other.");

            CharacterBody.onBodyStartGlobal += IgnoreRigidbodyCollisions;
            new Harmony(GUID).PatchAll();
        }

        internal static bool ShouldPass(CharacterBody a, CharacterBody b)
        {
            if (!a || !b || a == b)
                return false;
            if (a.teamComponent.teamIndex != TeamIndex.Player || b.teamComponent.teamIndex != TeamIndex.Player)
                return false;
            if (a.isPlayerControlled && b.isPlayerControlled)
                return Players.Value;
            return Minions.Value;
        }

        // Flying drones use real physics instead of CharacterMotor, so their pairs are set here.
        // Read when a body spawns, so changes only affect new characters.
        private static void IgnoreRigidbodyCollisions(CharacterBody body)
        {
            if (!body.TryGetComponent(out Collider collider))
                return;
            foreach (CharacterBody other in CharacterBody.readOnlyInstancesList)
            {
                if (other.TryGetComponent(out Collider otherCollider))
                    Physics.IgnoreCollision(collider, otherCollider, ShouldPass(body, other));
            }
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
