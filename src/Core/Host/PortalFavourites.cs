using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Vigil.Core
{
    /// <summary>
    /// The game patch "AdjustablePortals: favourite portals". AdjustablePortals (0.7.0 to 0.8.1) lets
    /// a player choose where a portal sends them, from a list or on the map, and has no favourites.
    /// The player's favourite portals are kept by each portal's world id in the character's data, so
    /// a renamed or moved portal stays a favourite; a portal torn down and built again is a new one.
    /// In the list they come first under their own heading, in the list's own order; beside the map
    /// they stand in a list of their own, by name.
    /// </summary>
    internal static class PortalFavourites
    {
        public const string AdjustablePortalsGuid = "MidnightsFX.AdjustablePortals";

        /// <summary>The character's data entry holding the favourites.</summary>
        public const string BookKey = "Vigil AdjustablePortals favourite portals";

        /// <summary>The character's data entry holding the portal the last trip started from and the world it stands on (<see cref="WriteLast"/>).</summary>
        public const string LastKey = "Vigil AdjustablePortals last ported from";

        /// <summary>Vigil's own book of TargetPortal favourites by world id, and TargetPortal's list of them by place.</summary>
        public const string TargetPortalBookKey = "Vigil TargetPortal favourite portals", TargetPortalFavouritesKey = "TargetPortal Favorites";

        /// <summary>Marks a portal as a favourite, at the end of the favourites, or unmarks one that was; true when it is one now.</summary>
        public static bool Toggle(List<VehicleId> favourites, VehicleId portal)
        {
            if (favourites.Remove(portal)) return false;
            favourites.Add(portal);
            return true;
        }

        /// <summary>
        /// Moves a favourite to stand just before <paramref name="before"/>, or last for none, as a
        /// favourite dragged in the list is dropped; dropped on its own place, or just before the
        /// one after it, it stays.
        /// </summary>
        public static void MoveBefore(List<VehicleId> favourites, VehicleId moved, VehicleId? before)
        {
            if (before.HasValue && before.Value.Equals(moved)) return;
            if (!favourites.Remove(moved)) return;
            int at = before.HasValue ? favourites.IndexOf(before.Value) : -1;
            if (at < 0) favourites.Add(moved);
            else favourites.Insert(at, moved);
        }

        /// <summary>Rows one wheel notch scrolls the list beside the map.</summary>
        public const int RowsPerNotch = 3;

        /// <summary>
        /// Where the list beside the map scrolls to (pixels from its top) on a wheel turn of
        /// <paramref name="wheel"/>: <see cref="RowsPerNotch"/> rows each notch, by its sign only, as
        /// the size the input reports per notch differs; never past either end.
        /// </summary>
        public static float ScrollTo(float current, float wheel, float contentHeight, float viewHeight, float rowHeight)
        {
            float max = Math.Max(0f, contentHeight - viewHeight);
            float next = current - Math.Sign(wheel) * RowsPerNotch * rowHeight;
            return Math.Min(max, Math.Max(0f, next));
        }

        /// <summary>Whether the map's own wheel zoom gets the wheel: not while the pointer is over the list beside it.</summary>
        public static bool MapTakesWheel(bool pointerOverPanel) => !pointerOverPanel;

        /// <summary>Where a dragged row drops: before the first row whose middle lies below the pointer, counted down from the list's top.</summary>
        public static int InsertAt(IReadOnlyList<float> rowMiddles, float pointer)
        {
            int at = 0;
            while (at < rowMiddles.Count && rowMiddles[at] <= pointer) at++;
            return at;
        }

        /// <summary>The favourites as text for the character's data: "user:id" joined by '|', in the player's order.</summary>
        public static string FormatBook(IEnumerable<VehicleId> favourites) =>
            string.Join("|", favourites.Select(v => v.ToString()).ToArray());

        /// <summary>Reads <see cref="FormatBook"/>'s text in its order; unreadable and repeated entries are left out.</summary>
        public static List<VehicleId> ParseBook(string text)
        {
            var favourites = new List<VehicleId>();
            if (string.IsNullOrEmpty(text)) return favourites;
            foreach (string part in text.Split('|'))
            {
                int colon = part.IndexOf(':');
                if (colon <= 0 || colon == part.Length - 1) continue;
                if (!long.TryParse(part.Substring(0, colon), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long user)) continue;
                if (!uint.TryParse(part.Substring(colon + 1), NumberStyles.None, CultureInfo.InvariantCulture, out uint id)) continue;
                var portal = new VehicleId(user, id);
                if (!favourites.Contains(portal)) favourites.Add(portal);
            }
            return favourites;
        }

        /// <summary>
        /// Keeps the portal a trip started from, as "world@user:id": a character's data goes with it to
        /// every world, and a portal's id means something only on its own. A later trip replaces it.
        /// </summary>
        public static void WriteLast(IDictionary<string, string> data, long world, VehicleId portal) =>
            data[LastKey] = world.ToString(CultureInfo.InvariantCulture) + "@" + FormatBook(new[] { portal });

        /// <summary>The portal the last trip on <paramref name="world"/> started from; none without a trip kept there or with an unreadable entry.</summary>
        public static VehicleId? ReadLast(IDictionary<string, string> data, long world)
        {
            if (!data.TryGetValue(LastKey, out string text) || string.IsNullOrEmpty(text)) return null;
            int at = text.IndexOf('@');
            if (at <= 0 || !long.TryParse(text.Substring(0, at), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long kept) || kept != world) return null;
            var portal = ParseBook(text.Substring(at + 1));
            return portal.Count > 0 ? portal[0] : (VehicleId?)null;
        }

        /// <summary>Whether the button "Last ported from" can be used, and if not why.</summary>
        public enum BackState
        {
            /// <summary>The portal is offered: one click goes there.</summary>
            Ready,
            /// <summary>No trip on this world has been noted: none made with this patch on, or the last was on another world.</summary>
            NoTripYet,
            /// <summary>The player stands at that portal, which AdjustablePortals never offers.</summary>
            HereAlready,
            /// <summary>AdjustablePortals does not offer it now: it was torn down, or it does not meet the activation requirements.</summary>
            NotOffered,
        }

        /// <summary>
        /// The state of the button "Last ported from" and, when ready, the place in
        /// <paramref name="offered"/> of the portal it goes to. A portal torn down and built again
        /// has a new world id, so it is not the portal the trip started from.
        /// </summary>
        public static (BackState State, int Index) BackButton(VehicleId? last, VehicleId source, IReadOnlyList<VehicleId> offered)
        {
            if (!last.HasValue) return (BackState.NoTripYet, -1);
            if (last.Value.Equals(source)) return (BackState.HereAlready, -1);
            for (int i = 0; i < offered.Count; i++)
                if (offered[i].Equals(last.Value)) return (BackState.Ready, i);
            return (BackState.NotOffered, -1);
        }

        /// <summary>What the button "Last ported from" shows: the portal's name, or a few words on why there is none.</summary>
        public static string BackLabel(BackState state, string name)
        {
            switch (state)
            {
                case BackState.Ready: return name;
                case BackState.NoTripYet: return "No trip yet";
                case BackState.HereAlready: return "You are at it";
                default: return "Not available";
            }
        }

        /// <summary>What the button "Last ported from" says while the pointer is over it, whole.</summary>
        public static string BackHover(BackState state, string name)
        {
            switch (state)
            {
                case BackState.Ready: return "Last ported from: " + name;
                case BackState.NoTripYet: return "Last ported from: no trip noted yet on this world";
                case BackState.HereAlready: return "Last ported from: this is that portal";
                default: return "Last ported from: not listed now, torn down or locked";
            }
        }

        /// <summary>The button that marks the portal the player stands at: it unmarks one that is marked.</summary>
        public static string FavouriteLabel(bool favourite) => favourite ? "Unfavourite this portal" : "Favourite this portal";

        /// <summary>Share of the buttons' row the back button takes: its name is the shorter text, and the full wording shows on hover.</summary>
        private const float BackShare = 0.44f;

        /// <summary>
        /// The widths of the two buttons in a row of <paramref name="total"/> with <paramref name="gap"/>
        /// between them: the favourite button the wider; with no back button the favourite button has the row.
        /// </summary>
        public static (float Favourite, float Back) ButtonWidths(float total, float gap, bool backShown)
        {
            if (!backShown) return (total, 0f);
            float back = (total - gap) * BackShare;
            return (total - gap - back, back);
        }

        /// <summary>
        /// The first favourites of a character that has none kept yet: TargetPortal's, by the world
        /// ids in Vigil's book of them (<paramref name="targetPortalBook"/>), then by the places in
        /// TargetPortal's own list (<paramref name="targetPortalFavourites"/>) matched with the
        /// <paramref name="destinations"/>' places as the game writes a place out.
        /// </summary>
        public static List<VehicleId> Seed(string targetPortalBook, string targetPortalFavourites, IEnumerable<(VehicleId Id, string Place)> destinations)
        {
            var seeded = new List<VehicleId>(PinFollowRules.ParseFavouriteBook(targetPortalBook).Keys);
            if (string.IsNullOrEmpty(targetPortalFavourites)) return seeded;
            var places = new HashSet<string>(targetPortalFavourites.Split('|'), StringComparer.Ordinal);
            foreach (var (id, place) in destinations)
                if (place != null && places.Contains(place) && !seeded.Contains(id)) seeded.Add(id);
            return seeded;
        }

        /// <summary>The list with its favourites first in their own order (<paramref name="rank"/>, -1 for none), the rest in the list's order.</summary>
        public static List<T> FavouritesFirst<T>(IReadOnlyList<T> list, Func<T, int> rank)
        {
            var ordered = new List<T>(list.Count);
            ordered.AddRange(list.Where(item => rank(item) >= 0).OrderBy(rank));
            ordered.AddRange(list.Where(item => rank(item) < 0));
            return ordered;
        }

        /// <summary>
        /// Where the list's two headings go, by the shown rows (favourites first): before the first
        /// favourite row, and before the first other row when a favourite row stands above it; -1
        /// for a heading not shown. With no favourite shown the list has no headings.
        /// </summary>
        public static (int Favourites, int Others) HeadingsAt(IReadOnlyList<bool> favouriteRows)
        {
            if (favouriteRows.Count == 0 || !favouriteRows[0]) return (-1, -1);
            for (int i = 1; i < favouriteRows.Count; i++)
                if (!favouriteRows[i]) return (0, i);
            return (0, -1);
        }

        /// <summary>
        /// A dictionary's entries, key and value, read without its types. A generic dictionary
        /// lists itself as KeyValuePair items through IEnumerable, so only its own
        /// IDictionaryEnumerator gives DictionaryEntry items.
        /// </summary>
        public static List<(object Key, object Value)> Entries(System.Collections.IDictionary dictionary)
        {
            var entries = new List<(object, object)>(dictionary.Count);
            var e = dictionary.GetEnumerator();
            while (e.MoveNext()) entries.Add((e.Key, e.Value));
            return entries;
        }

        /// <summary>The point nearest to (x, z) within <paramref name="radius"/>, as AdjustablePortals picks a portal on its map; -1 for none.</summary>
        public static int NearestWithin(IReadOnlyList<(float X, float Z)> points, float x, float z, float radius)
        {
            int best = -1;
            float bestSq = radius * radius;
            for (int i = 0; i < points.Count; i++)
            {
                float dx = points[i].X - x, dz = points[i].Z - z, sq = dx * dx + dz * dz;
                if (sq < bestSq)
                {
                    bestSq = sq;
                    best = i;
                }
            }
            return best;
        }

        /// <summary>What the list beside the map shows: favourites, then all other portals, and how many did not fit.</summary>
        public sealed class SideListing
        {
            public readonly List<int> Favourites = new List<int>(), Others = new List<int>();
            public int More;
        }

        /// <summary>
        /// The list beside AdjustablePortals' map: the portals whose name holds <paramref name="filter"/>
        /// (ignoring case; all for none), the favourites first in the player's order
        /// (<paramref name="rank"/>, -1 for none), then all other portals by name and among one name
        /// nearest first, as AdjustablePortals orders its own list; at most <paramref name="max"/> rows,
        /// favourites kept first, the rest counted.
        /// </summary>
        public static SideListing SideList(IReadOnlyList<string> names, IReadOnlyList<int> rank, IReadOnlyList<float> distance, string filter, int max)
        {
            var shown = new List<int>();
            for (int i = 0; i < names.Count; i++)
                if (string.IsNullOrEmpty(filter) || (names[i] ?? "").IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0) shown.Add(i);
            shown.Sort((a, b) =>
            {
                int byName = string.Compare(names[a], names[b], StringComparison.OrdinalIgnoreCase);
                return byName != 0 ? byName : distance[a].CompareTo(distance[b]);
            });
            var listing = new SideListing();
            listing.Favourites.AddRange(shown.Where(i => rank[i] >= 0).OrderBy(i => rank[i]));
            listing.Others.AddRange(shown.Where(i => rank[i] < 0));
            int total = listing.Favourites.Count + listing.Others.Count;
            listing.More = Math.Max(0, total - max);
            int cut = listing.More;
            int fromOthers = Math.Min(cut, listing.Others.Count);
            listing.Others.RemoveRange(listing.Others.Count - fromOthers, fromOthers);
            cut -= fromOthers;
            if (cut > 0) listing.Favourites.RemoveRange(listing.Favourites.Count - cut, cut);
            return listing;
        }

        /// <summary>
        /// Whether a map pin shows under the game patch "AdjustablePortals' map shows only the
        /// portals": while its map of portals is open (<paramref name="pickerOpen"/>), only the pins
        /// it put on the portals to pick (<paramref name="offered"/>); otherwise every pin.
        /// </summary>
        public static bool PinShown(bool pickerOpen, bool offered) => !pickerOpen || offered;

        /// <summary>What "AdjustablePortals' map shows only the portals" does on this game, in words.</summary>
        public static string OnlyPortalsLine(bool on, bool found, string problem, long maps)
        {
            if (!on) return "off: this game's switch (Patches.AdjustablePortalsOnlyPortals)";
            if (!found) return "not needed: AdjustablePortals is not installed";
            if (problem != null) return "stepped aside: " + problem;
            return string.Format(CultureInfo.InvariantCulture, "working · {0} portal maps shown with only their portals", maps);
        }

        /// <summary>What "AdjustablePortals: favourite portals" does on this game, in words.</summary>
        public static string Line(bool on, bool found, string problem, long toggled, long trips)
        {
            if (!on) return "off: this game's switch (Patches.AdjustablePortalsFavourites)";
            if (!found) return "not needed: AdjustablePortals is not installed";
            if (problem != null) return "stepped aside: " + problem;
            return string.Format(CultureInfo.InvariantCulture, "working · {0} favourites marked or unmarked · {1} trips from the list beside the map", toggled, trips);
        }

        /// <summary>
        /// What the button "Last ported from" does on this game, in words, on a line of its own: it
        /// can step aside (<paramref name="tripProblem"/>) while the rest of the patch works, and the
        /// self-test and the Patches tab judge a line by its first words.
        /// </summary>
        public static string LastFromLine(bool on, bool found, string problem, string tripProblem, long noted)
        {
            if (!on) return "off: this game's switch (Patches.AdjustablePortalsFavourites)";
            if (!found) return "not needed: AdjustablePortals is not installed";
            if (problem != null) return "stepped aside: " + problem;
            if (tripProblem != null) return "stepped aside: " + tripProblem;
            return string.Format(CultureInfo.InvariantCulture, "working · {0} trips noted", noted);
        }
    }
}
