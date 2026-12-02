using System.Collections.Generic;
using Vigil.Core;
using Xunit;

namespace Vigil.Tests
{
    /// <summary>
    /// Adventure Backpacks 2.4.9 looks for Harmony patches on the shared Vapok code inside it and
    /// unloads every Vapok mod when it finds one, which drops every backpack from inventories on
    /// the next save. Vigil's per-mod timers must leave that code alone, and the self-test must
    /// show whether a Vigil hook sits there anyway.
    /// </summary>
    public sealed class HandsOffTests
    {
        // Every class Adventure Backpacks 2.4.9 reads for patches before it unloads (ModSplashManager,
        // SplashStartupRunner, LogManager and TelemetryManager all run the same scan).
        [Theory]
        [InlineData("Vapok.Common.Managers.Splash.ModSplashManager")]
        [InlineData("Vapok.Common.Managers.Splash.SplashStartupRunner")]
        [InlineData("Vapok.Common.Managers.Splash.SplashStartupRunner+<WaitForStartupAndShow>d__1")]
        [InlineData("Vapok.Common.Managers.Splash.SplashModalComponent")]
        [InlineData("Vapok.Common.Managers.Telemetry.TelemetryManager")]
        public void EveryClassAdventureBackpacksGuardsIsLeftUntimed(string type)
        {
            Assert.NotNull(HandsOff.Reason(type));
        }

        [Fact]
        public void TheOtherVapokCallbacksAreLeftAloneToo()
        {
            // Not in 2.4.9's list, but in the same shared library a later version may guard.
            Assert.NotNull(HandsOff.Reason("Vapok.Common.Managers.Telemetry.TelemetryRunner"));
            Assert.NotNull(HandsOff.Reason("Vapok.Common.Managers.Splash.CyberButton"));
        }

        [Fact]
        public void TheReasonNamesTheModsThatWouldUnload()
        {
            Assert.Contains("Adventure Backpacks", HandsOff.Reason("Vapok.Common.Managers.Splash.SplashModalComponent"));
        }

        [Theory]
        [InlineData("AdventureBackpacks.Components.BackpackComponent")]
        [InlineData("Vapok.CommonTools.Thing")]
        [InlineData("SomeMod.Vapok.Common.Thing")]
        [InlineData("Jotunn.GUI.GUIManager")]
        [InlineData("")]
        [InlineData(null)]
        public void EveryOtherModCallbackIsStillTimed(string type)
        {
            Assert.Null(HandsOff.Reason(type));
        }

        private static HandsOff.Patched On(string type, string method, params string[] owners) =>
            new HandsOff.Patched(type, method, owners);

        [Fact]
        public void TheSelfTestFailsWhenAVigilHookSitsOnGuardedCode()
        {
            var verdict = HandsOff.Judge(new List<HandsOff.Patched>
            {
                On("Vapok.Common.Managers.Splash.SplashModalComponent", "Update", "isimp.Vigil.timing"),
            }, guardedTypesLoaded: 3);
            Assert.False(verdict.Ok);
            Assert.Contains("SplashModalComponent.Update", verdict.Text);
            Assert.DoesNotContain("Vapok.Common.Managers.Splash.SplashModalComponent", verdict.Text);
            Assert.Contains("isimp.Vigil.timing", verdict.Text);
        }

        [Fact]
        public void TheSelfTestFailsForVigilsDeepAndOwnTimersAlike()
        {
            foreach (var owner in new[] { "isimp.Vigil.deep", "isimp.Vigil.selftime", "isimp.Vigil" })
                Assert.False(HandsOff.Judge(new List<HandsOff.Patched>
                {
                    On("Vapok.Common.Managers.Telemetry.TelemetryManager", "SendEventsAsync", owner),
                }, guardedTypesLoaded: 1).Ok);
        }

        [Fact]
        public void AnotherModsHookOnGuardedCodeIsNotVigilsFault()
        {
            var verdict = HandsOff.Judge(new List<HandsOff.Patched>
            {
                On("Vapok.Common.Managers.Splash.SplashModalComponent", "Update", "someone.else"),
            }, guardedTypesLoaded: 3);
            Assert.True(verdict.Ok);
            Assert.Contains("someone.else", verdict.Text);
        }

        [Fact]
        public void VigilHooksElsewhereDoNotCount()
        {
            var verdict = HandsOff.Judge(new List<HandsOff.Patched>
            {
                On("AdventureBackpacks.Components.BackpackComponent", "Update", "isimp.Vigil.timing"),
                On("Player", "UpdateModifiers", "isimp.Vigil"),
            }, guardedTypesLoaded: 3);
            Assert.True(verdict.Ok);
            Assert.Contains("3", verdict.Text);
        }

        [Fact]
        public void WithoutVapokModsThereIsNothingToCheck()
        {
            var verdict = HandsOff.Judge(new List<HandsOff.Patched>(), guardedTypesLoaded: 0);
            Assert.True(verdict.Ok);
            Assert.True(verdict.NothingToCheck);
        }
    }
}
