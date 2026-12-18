namespace Vigil.Core
{
    /// <summary>
    /// The rule of the game patch "Summoned roots don't hit players". Every attack carries a value
    /// that says whether it may hit the attacker's own side. Solid Hitboxes sets it on every attack
    /// and takes the damage away again only for tamed attackers and between monsters; the Staff of
    /// the Wild's roots are on the players' side and not tamed, so their hits on players stay. For
    /// such an attacker the patch puts back the value the game's own attack came with.
    /// </summary>
    internal static class SummonHits
    {
        /// <summary>
        /// Whether an attack may hit the attacker's own side: <paramref name="own"/> is the attack's
        /// value before any mod's step, <paramref name="now"/> the value after them.
        /// </summary>
        public static bool HitsFriends(bool on, bool playersSide, bool isPlayer, bool own, bool now) =>
            on && playersSide && !isPlayer ? own : now;

        public static string StateLine(bool on, bool found, string version, string problem)
        {
            if (!on) return "off: the server's switch (Patches.SummonedRootsSpareFriends)";
            if (!found) return "not needed: Solid Hitboxes is not installed";
            if (problem != null) return "stepped aside: " + problem;
            return "working · Solid Hitboxes " + version + " · the roots this game runs pass players by";
        }

        /// <summary>
        /// The self-test's verdict on one attack started as a root and one as a monster, each with the
        /// switch off and on; every value says whether that attack may hit its own side.
        /// </summary>
        public static SelfTestReport.Check SwingCheck(string area, bool rootOff, bool rootOn, bool monsterOff, bool monsterOn)
        {
            const string what = "game patch: summoned roots don't hit players, measured";
            if (rootOn)
                return new SelfTestReport.Check(area, what, SelfTestReport.Result.Fail, "with the patch on, a root's attack may still hit players");
            if (monsterOff != monsterOn)
                return new SelfTestReport.Check(area, what, SelfTestReport.Result.Fail, "the patch changed a monster's attack, which it must leave alone");
            if (!rootOff)
                return new SelfTestReport.Check(area, what, SelfTestReport.Result.Info, "a root's attack passes players by without the patch too");
            return new SelfTestReport.Check(area, what, SelfTestReport.Result.Pass, "a root's attack may hit players with the patch off and not with it on; a monster's is unchanged");
        }
    }
}
