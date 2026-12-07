using System.Collections.Generic;
using Vigil.Core;
using Xunit;

namespace Vigil.Tests
{
    /// <summary>
    /// The two buttons at the top of the panel beside AdjustablePortals' map: "Last ported from",
    /// which goes back to the portal the player's last trip started from, and "Favourite this
    /// portal", which marks the portal the player stands at. AdjustablePortals leaves that portal
    /// out of its list, so the list cannot mark it, and keeps no memory of where a trip began.
    /// </summary>
    public sealed class PortalPanelButtonsTests
    {
        private static readonly VehicleId Home = new VehicleId(111L, 1u), Camp = new VehicleId(-222L, 3u), Dock = new VehicleId(111L, 9u);

        [Fact]
        public void The_portal_a_trip_started_from_is_kept_with_the_character_and_read_back()
        {
            var data = new Dictionary<string, string>();
            PortalFavourites.WriteLast(data, Camp);
            Assert.Equal("-222:3", data[PortalFavourites.LastKey]);
            Assert.Equal(Camp, PortalFavourites.ReadLast(data));
        }

        [Fact]
        public void A_later_trip_replaces_the_portal_that_was_kept()
        {
            var data = new Dictionary<string, string>();
            PortalFavourites.WriteLast(data, Camp);
            PortalFavourites.WriteLast(data, Home);
            Assert.Equal(Home, PortalFavourites.ReadLast(data));
        }

        [Fact]
        public void A_character_that_has_made_no_trip_has_no_portal_to_go_back_to()
        {
            Assert.Null(PortalFavourites.ReadLast(new Dictionary<string, string>()));
        }

        [Theory]
        [InlineData("")]
        [InlineData("nonsense")]
        [InlineData(":5")]
        [InlineData("7:")]
        [InlineData("8:-1")]
        public void An_unreadable_kept_portal_counts_as_no_trip(string kept)
        {
            Assert.Null(PortalFavourites.ReadLast(new Dictionary<string, string> { [PortalFavourites.LastKey] = kept }));
        }

        [Fact]
        public void The_kept_portal_does_not_touch_the_favourites_kept_beside_it()
        {
            var data = new Dictionary<string, string> { [PortalFavourites.BookKey] = "111:1" };
            PortalFavourites.WriteLast(data, Camp);
            Assert.Equal("111:1", data[PortalFavourites.BookKey]);
            Assert.NotEqual(PortalFavourites.BookKey, PortalFavourites.LastKey);
        }

        [Fact]
        public void A_portal_the_list_offers_is_one_click_away_whatever_its_place_in_the_list()
        {
            var back = PortalFavourites.BackButton(Camp, Home, new[] { Dock, Camp });
            Assert.Equal(PortalFavourites.BackState.Ready, back.State);
            Assert.Equal(1, back.Index);
        }

        [Fact]
        public void With_no_trip_made_there_is_nowhere_to_go_back_to()
        {
            Assert.Equal(PortalFavourites.BackState.NoTripYet, PortalFavourites.BackButton(null, Home, new[] { Camp }).State);
        }

        [Fact]
        public void Standing_at_the_portal_the_last_trip_started_from_there_is_nowhere_to_go_back_to()
        {
            // Walked back on foot: the list never offers the portal you stand at.
            Assert.Equal(PortalFavourites.BackState.HereAlready, PortalFavourites.BackButton(Home, Home, new[] { Camp }).State);
        }

        [Fact]
        public void A_portal_torn_down_or_not_listed_now_cannot_be_gone_back_to()
        {
            Assert.Equal(PortalFavourites.BackState.NotOffered, PortalFavourites.BackButton(Camp, Home, new[] { Dock }).State);
            Assert.Equal(PortalFavourites.BackState.NotOffered, PortalFavourites.BackButton(Camp, Home, new VehicleId[0]).State);
        }

        [Fact]
        public void A_rebuilt_portal_is_not_the_one_the_trip_started_from()
        {
            // Same user, new world id.
            Assert.Equal(PortalFavourites.BackState.NotOffered, PortalFavourites.BackButton(new VehicleId(111L, 2u), Home, new[] { Home }).State);
        }

        [Fact]
        public void The_back_button_names_the_portal_it_goes_back_to()
        {
            Assert.Equal("Swamp camp", PortalFavourites.BackLabel(PortalFavourites.BackState.Ready, "Swamp camp"));
        }

        [Theory]
        [InlineData("NoTripYet", "No trip yet")]
        [InlineData("HereAlready", "You are at it")]
        [InlineData("NotOffered", "Not available")]
        public void Without_a_portal_to_go_back_to_the_button_says_why_in_a_few_words(string state, string words)
        {
            // The state is named by text: the type is internal and a test method must be public.
            var named = (PortalFavourites.BackState)System.Enum.Parse(typeof(PortalFavourites.BackState), state);
            Assert.Equal(words, PortalFavourites.BackLabel(named, "Swamp camp"));
        }

        [Fact]
        public void The_whole_wording_of_the_back_button_says_what_it_is_for_and_why_it_cannot_be_used()
        {
            Assert.Equal("Last ported from: Swamp camp", PortalFavourites.BackHover(PortalFavourites.BackState.Ready, "Swamp camp"));
            Assert.Equal("Last ported from: no trip made yet", PortalFavourites.BackHover(PortalFavourites.BackState.NoTripYet, "Swamp camp"));
            Assert.Equal("Last ported from: this is that portal", PortalFavourites.BackHover(PortalFavourites.BackState.HereAlready, "Swamp camp"));
            Assert.Equal("Last ported from: not listed now, torn down or locked", PortalFavourites.BackHover(PortalFavourites.BackState.NotOffered, "Swamp camp"));
        }

        [Fact]
        public void The_favourite_button_says_whether_it_marks_or_unmarks_the_portal_you_stand_at()
        {
            Assert.Equal("Favourite this portal", PortalFavourites.FavouriteLabel(false));
            Assert.Equal("Unfavourite this portal", PortalFavourites.FavouriteLabel(true));
        }

        [Fact]
        public void The_portal_you_stand_at_is_marked_and_unmarked_like_any_other()
        {
            var favourites = new List<VehicleId> { Camp };
            Assert.True(PortalFavourites.Toggle(favourites, Home));
            Assert.Equal(new[] { Camp, Home }, favourites);
            Assert.False(PortalFavourites.Toggle(favourites, Home));
            Assert.Equal(new[] { Camp }, favourites);
        }

        [Fact]
        public void The_two_buttons_share_the_panels_width_with_the_favourite_button_wider()
        {
            var (favourite, back) = PortalFavourites.ButtonWidths(300f, 6f, backShown: true);
            Assert.Equal(300f, favourite + 6f + back, 3);
            Assert.True(favourite > back);
            Assert.True(back > 0f);
        }

        [Fact]
        public void Without_the_back_button_the_favourite_button_takes_the_whole_width()
        {
            var (favourite, back) = PortalFavourites.ButtonWidths(300f, 6f, backShown: false);
            Assert.Equal(300f, favourite);
            Assert.Equal(0f, back);
        }

        [Fact]
        public void The_panel_says_when_last_ported_from_stepped_aside_while_the_rest_works()
        {
            Assert.Equal("working · 3 favourites marked or unmarked · 2 trips from the list beside the map · last ported from stepped aside: its trip code changed",
                PortalFavourites.Line(true, true, null, 3, 2, "its trip code changed"));
        }

        [Fact]
        public void The_panel_leaves_the_trip_note_out_while_last_ported_from_works()
        {
            Assert.Equal("working · 3 favourites marked or unmarked · 2 trips from the list beside the map", PortalFavourites.Line(true, true, null, 3, 2, null));
        }
    }
}
