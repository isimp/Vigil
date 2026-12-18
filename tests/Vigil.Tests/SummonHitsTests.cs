using Vigil.Core;
using Xunit;

namespace Vigil.Tests
{
    /// <summary>
    /// The patch "Summoned roots don't hit players": Solid Hitboxes lets every attack hit the
    /// attacker's own side, and then takes the damage away only for tamed attackers and between
    /// monsters. The Staff of the Wild's roots are on the players' side without being tamed, so they
    /// hurt the players beside them. A player wants the roots to pass friends by, as in the game
    /// without mods, and Solid Hitboxes to go on working for monsters.
    /// </summary>
    public sealed class SummonHitsTests
    {
        private const string Area = "Recorder";

        [Fact]
        public void A_root_on_the_players_side_passes_friends_by_again()
        {
            Assert.False(SummonHits.HitsFriends(on: true, playersSide: true, isPlayer: false, own: false, now: true));
        }

        [Fact]
        public void A_monsters_attack_still_lands_on_its_allies()
        {
            Assert.True(SummonHits.HitsFriends(on: true, playersSide: false, isPlayer: false, own: false, now: true));
        }

        [Fact]
        public void A_players_own_attack_is_left_as_the_other_mods_set_it()
        {
            Assert.True(SummonHits.HitsFriends(on: true, playersSide: true, isPlayer: true, own: false, now: true));
            Assert.False(SummonHits.HitsFriends(on: true, playersSide: true, isPlayer: true, own: true, now: false));
        }

        [Fact]
        public void With_the_switch_off_nothing_changes()
        {
            Assert.True(SummonHits.HitsFriends(on: false, playersSide: true, isPlayer: false, own: false, now: true));
            Assert.False(SummonHits.HitsFriends(on: false, playersSide: true, isPlayer: false, own: true, now: false));
        }

        [Fact]
        public void A_summon_whose_attack_the_game_itself_lets_hit_friends_keeps_doing_so()
        {
            Assert.True(SummonHits.HitsFriends(on: true, playersSide: true, isPlayer: false, own: true, now: true));
        }

        [Fact]
        public void The_state_line_says_whether_it_works_and_why_not()
        {
            Assert.StartsWith("off: the server's switch (Patches.SummonedRootsSpareFriends)", SummonHits.StateLine(false, true, "1.0.8", null));
            Assert.StartsWith("not needed", SummonHits.StateLine(true, false, null, null));
            Assert.Equal("stepped aside: the game changed", SummonHits.StateLine(true, true, "1.0.8", "the game changed"));
            string working = SummonHits.StateLine(true, true, "1.0.8", null);
            Assert.StartsWith("working", working);
            Assert.Contains("Solid Hitboxes 1.0.8", working);
        }

        [Fact]
        public void The_self_test_passes_when_the_root_spares_friends_and_the_monster_is_untouched()
        {
            var check = SummonHits.SwingCheck(Area, rootOff: true, rootOn: false, monsterOff: true, monsterOn: true);
            Assert.Equal(SelfTestReport.Result.Pass, check.Outcome);
        }

        [Fact]
        public void The_self_test_fails_when_the_root_would_still_hit_friends()
        {
            Assert.Equal(SelfTestReport.Result.Fail, SummonHits.SwingCheck(Area, true, true, true, true).Outcome);
            Assert.Equal(SelfTestReport.Result.Fail, SummonHits.SwingCheck(Area, false, true, true, true).Outcome);
        }

        [Fact]
        public void The_self_test_fails_when_the_patch_changes_a_monsters_attack()
        {
            Assert.Equal(SelfTestReport.Result.Fail, SummonHits.SwingCheck(Area, true, false, true, false).Outcome);
            Assert.Equal(SelfTestReport.Result.Fail, SummonHits.SwingCheck(Area, true, false, false, true).Outcome);
        }

        [Fact]
        public void The_self_test_says_so_when_the_roots_spare_friends_without_the_patch()
        {
            // A later Solid Hitboxes may leave the roots alone itself: nothing is wrong, and the patch did nothing.
            Assert.Equal(SelfTestReport.Result.Info, SummonHits.SwingCheck(Area, false, false, true, true).Outcome);
        }
    }
}
