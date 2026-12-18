using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;
using HarmonyLib;
using Vigil.Core;

namespace Vigil.Recorder
{
    /// <summary>
    /// The game patch "Summoned roots don't hit players" (<see cref="SummonHits"/>). Solid Hitboxes
    /// sets <c>Attack.m_hitFriendly</c> in a prefix on <c>Attack.Start</c>. The game copies a weapon's
    /// attack for every swing, so a prefix that runs before every other one sees the game's own value;
    /// a postfix that runs after every other one puts it back where the rule says so, before the swing
    /// looks for what it hits. The attack starts on the game that owns the attacker, so that game needs
    /// the patch. It relies on nothing inside Solid Hitboxes, so an update of it needs no check. The
    /// switch is the server's, passed on by ServerSync.
    /// </summary>
    internal static class SummonHitsPatch
    {
        private const string HarmonyId = "isimp.Vigil.patches.summonhits";
        private const string HitboxesGuid = "org.bepinex.plugins.solid-hitboxes";
        private const string RootPrefab = "staff_greenroots_tentaroot";
        private const string MonsterPrefab = "Greydwarf";

        /// <summary>The server's switch, kept current by the config entry.</summary>
        public static bool On;

        public static bool Found { get; private set; }
        public static string HitboxesVersion { get; private set; }

        /// <summary>Why the patch stepped aside; null while it is in (or Solid Hitboxes is absent).</summary>
        public static string Problem { get; private set; }

        public static string State => SummonHits.StateLine(On, Found, HitboxesVersion, Problem);

        public static void Hook(Action<string> log)
        {
            var hitboxes = Chainloader.PluginInfos.Values.FirstOrDefault(p => p.Metadata.GUID == HitboxesGuid);
            Found = hitboxes?.Instance != null;
            HitboxesVersion = hitboxes?.Metadata.Version.ToString();
            if (!Found) return;
            try
            {
                var start = AccessTools.DeclaredMethod(typeof(Attack), nameof(Attack.Start));
                if (start == null)
                {
                    Problem = "the game's attack start was not found (a game update changed it)";
                    return;
                }
                new Harmony(HarmonyId).Patch(start,
                    prefix: new HarmonyMethod(typeof(SummonHitsPatch), nameof(BeforeStart)) { priority = int.MaxValue },
                    postfix: new HarmonyMethod(typeof(SummonHitsPatch), nameof(AfterStart)) { priority = int.MinValue });
                log?.Invoke("Vigil: the patch keeping summoned roots from hitting players is in, beside Solid Hitboxes " + HitboxesVersion + ".");
            }
            catch (Exception e) { Problem = "the game's attack start could not be hooked: " + e.GetType().Name + " " + e.Message; }
        }

        /// <summary>Notes the value the game's own attack came with.</summary>
        private static void BeforeStart(Attack __instance, out bool __state) => __state = __instance.m_hitFriendly;

        private static void AfterStart(Attack __instance, Humanoid __0, bool __state)
        {
            if (!On || __0 is null) return;
            __instance.m_hitFriendly = SummonHits.HitsFriends(true, __0.m_faction == Character.Faction.Players, __0.IsPlayer(), __state, __instance.m_hitFriendly);
        }

        /// <summary>
        /// The self-test on this game, whatever the server's switch: an attack with no animation is
        /// started as the staff's root and as a monster, with the switch off and on. The game's own
        /// start ends at once on such an attack, so nothing swings and nothing is hit, while every
        /// mod's steps around it run as for a real one.
        /// </summary>
        public static void SelfTest(string area, List<SelfTestReport.Check> checks)
        {
            const string what = "game patch: summoned roots don't hit players, measured";
            if (!Found || Problem != null)
            {
                checks.Add(new SelfTestReport.Check(area, what, SelfTestReport.Result.Info, "not tested: " + State));
                return;
            }
            var root = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(RootPrefab)?.GetComponent<Humanoid>() : null;
            var monster = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(MonsterPrefab)?.GetComponent<Humanoid>() : null;
            if (root == null || monster == null)
            {
                checks.Add(new SelfTestReport.Check(area, what, SelfTestReport.Result.Info, "not tested: no world is loaded, or it has no " + RootPrefab + " or " + MonsterPrefab));
                return;
            }
            bool was = On;
            try
            {
                On = false;
                bool rootOff = MayHitFriends(root), monsterOff = MayHitFriends(monster);
                On = true;
                bool rootOn = MayHitFriends(root), monsterOn = MayHitFriends(monster);
                checks.Add(SummonHits.SwingCheck(area, rootOff, rootOn, monsterOff, monsterOn));
            }
            catch (Exception e)
            {
                checks.Add(new SelfTestReport.Check(area, what, SelfTestReport.Result.Fail, "the measurement failed: " + e.GetType().Name + " " + e.Message));
            }
            finally { On = was; }
        }

        private static bool MayHitFriends(Humanoid attacker)
        {
            var attack = new Attack { m_attackAnimation = "", m_hitFriendly = false };
            attack.Start(attacker, null, null, null, null, null, null, 0f, 0f);
            return attack.m_hitFriendly;
        }
    }
}
