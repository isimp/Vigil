# Changelog

## 0.50.0

A new patch, off until the server switches it on: *Summoned roots don't hit players* (`Patches.SummonedRootsSpareFriends`). With Solid Hitboxes installed, the roots of the Staff of the Wild hurt every player in their swing. On, they pass players by again, and monsters keep hitting each other as Solid Hitboxes is set. The server and every player need this version.

## 0.49.0

*AdjustablePortals: favourite portals*: the panel beside the map gets two buttons at its top. *Favourite this portal* marks the portal you stand at, which AdjustablePortals leaves out of its list, so it could not be starred there. The other button is named for the portal your last trip on this world started from and takes you back there; with no trip yet, or when that portal is gone or not offered, it says so in a few words, and with the pointer over it the panel's last line says why. Trips are noted from this version on, with AdjustablePortals 0.8.0 or later; with 0.7.0 only the favourite button shows, and the Patches tab and the self-test say so.

## 0.48.3

Works with Adventure Backpacks 2.4.9. That version unloads itself, and with it Shield Me Bruh, when another mod hooks its start-up code, and Vigil's timers on every mod's per-frame work did. Your backpacks then went missing from your inventory on the next save. Vigil now leaves that code untimed, and the self-test checks that no Vigil hook sits there.

## 0.48.2

*AdjustablePortals: favourite portals* and *AdjustablePortals' map shows only the portals* work with AdjustablePortals 0.8.1, whose glowing portal pins had made them step aside.

## 0.48.1

Works with Valheim 1.0.30. On that game version earlier Vigil versions could stop your game from sending world objects to the server while recording.

*The build menu sets up its navigation a frame later* follows the build menu of Valheim 1.0.30: moving right past the end of a row goes on to the next row, moving down from above a short last row reaches its last button, and the search field keeps its links.

## 0.48.0

A new patch, off until the server switches it on: *Adventure Backpacks' buffs never stack* (`Patches.AdventureBackpacksBuffsOnce`). With Extra Slots giving backpacks their own slot, a cape can be worn beside a pack, and some packs carry a cape's buffs: the Cinderward Pack has the Ashen cape's cheaper blocking and attacks, the Frostbound Haversack the Deep North cape's cheaper running and attacks. Wearing both counted those buffs twice. On, a pack's buffs do not count while you wear any cape, and a Frostbound Haversack's adrenaline bar and its full-bar effect do not count while you wear a trinket. Without a cape or trinket a pack works as before, and its slower walk always counts. It works with Extra Slots Custom Slots 1.0.23 and leaves other versions alone.

The self-test checks this on your own character, even before the server switches it on: wear a pack with a cape or trinket and it shows each total before and after, such as block stamina going from -40 % back to -20 %.

## 0.47.1

*AdjustablePortals: favourite portals*: a portal name too long for its row in the panel beside the map shows in full while the pointer is over its row, in the row itself: the distance steps aside, and a very long name is drawn smaller.

## 0.47.0

A new patch, off until switched on: *AdjustablePortals: favourite portals* (`Patches.AdjustablePortalsFavourites`). AdjustablePortals lets you pick where a portal sends you from a list or on the map, but has no favourites. On, a star on each row of its list marks a portal as a favourite, and your favourites come first under their own heading. On its map, right click a portal to mark it; favourites carry a star, and a panel you can move lists every portal with a filter, your favourites first in the order you drag them into, a click there travelling and a button centring the map on a portal. Favourites stay with your character, also when a portal is renamed or moved, and your TargetPortal favourites are taken over the first time. It works with AdjustablePortals 0.7.0 and 0.8.0 and leaves other versions alone.

A new patch, off until switched on: *AdjustablePortals' map shows only the portals* (`Patches.AdjustablePortalsOnlyPortals`). AdjustablePortals' map of portals put its own pin on each portal beside HUDCompass's portal marker, so every portal showed two icons, and all your other pins stayed. On, while that map is open it shows only the portals to pick; everything else comes back when it closes.

## 0.46.1

A new patch, off until switched on: *OdinOnDemand's stream cannot crash the game* (`Patches.OdinOnDemandSafeStream`). While a radio streamed, the game could crash outright, mostly when it was running slowly, because OdinOnDemand asked Unity where the stream was from a part of the game that must not ask. On, the game notes each stream's play position once a frame and OdinOnDemand works from that note instead. The sound stays the same. It works with OdinOnDemand 1.3.0 and leaves other versions alone.

## 0.46.0

*Server password for wards* now reaches you wherever a ward keeps you out. Before, it asked only at the ward stone and at doors, so a ward you never saw could lock you out with no way to type the password, for example another base's ward reaching over your own. Now Shift+E asks for that ward's password at anything it keeps you from, such as a chest, a station, an item stand, a portal or a bed, and the hover says so. Fires, tames, saddles and graves keep their own Shift+E.

For building, or when you cannot point at anything, type `/vigil ward` in chat or press *Ward password here* in the panel's *Patches* tab. It asks for the nearest ward that keeps you out where you stand. Wards that cover the same spot usually share access, so one password opens them all; if one there does not share it, you are told to ask again.

## 0.45.1

*The compass follows Cartur's map* and *Cartur's map search and hide key cover HUDCompass's pins* work with Cartur's Map Pins 2.5.0. Both stepped aside on it because the code they check changed: 2.5.0 now moves a group of pins close together to the group's middle on the large map. Colours, hiding and the search work as before, so the patches do too. HUDCompass's carts, ships and portals are not grouped with Cartur's pins.

## 0.45.0

A new patch, off until switched on: *Summon Commander: the next summon from a radial* (`Patches.SummonCommanderRadial`). No staff has a secondary attack, so with the Dead Raiser or the Spirit Caller in hand that button now opens the game's radial menu to pick your next summon: sword and shield, bow or any weapon for skeletons, wolf, boar, moose, bear or any species for spirits. The pick goes into Summon Commander's settings and stays until the next pick; for skeletons it fills every team slot with that weapon, which replaces a mixed team set there before. It needs Summon Commander 1.0.1 and leaves other versions alone.

## 0.44.6

*EasyRelocate: quicker, and a move always ends* now also mends the stand-in build table EasyRelocate hands you for every move. Once that table lost its selection slots, which other mods can do, no move could be placed again until the game was restarted: every click was refused although the spot was fine. With the switch on, the table gets its slots back on every grab and during a move, and the game's log notes each time it happened.

## 0.44.5

*Cartur's map search and hide key cover HUDCompass's pins* follows the label key of Cartur's Map Pins 2.1.1 (Shift+H). While it has the names off, HUDCompass's carts, ships and portals lose their names on the map too and keep their pins. Cartur shows the name of the pin under the pointer while names are off; HUDCompass's pins are not among those it points at, so their names stay off.

## 0.44.4

A new patch, off until switched on: *OdinOnDemand fades the game's music by where it plays* (`Patches.OdinOnDemandMusicFade`). OdinOnDemand lowers the game's music the nearer you stand to a playing radio, measured to the radio itself, so next to a far linked speaker the game's music played at full beside the stream. On, the distance is to the nearest place the radio's sound comes from: each speaker and the radio while it plays from each speaker, the middle of its speakers otherwise. OdinOnDemand's own fade curve and its Lowest Fade Volume DB stay. It works with OdinOnDemand 1.3.0 and leaves other versions alone.

## 0.44.3

A new patch, off until switched on: *OdinOnDemand plays from where its speakers stand* (`Patches.OdinOnDemandSpeakersFollow`). An OdinOnDemand radio keeps each linked speaker's place from the moment it was linked and plays from there, so a speaker moved with EasyRelocate went on sounding at its old place, and the remote's link lines showed it there. On, the radio plays from where each linked speaker stands while it is loaded, places its sound again right after an EasyRelocate move and when a speaker loads somewhere else, and the game that holds the radio's data saves the new places there. A moved radio places its sound again too, and each player's own volume for it moves with it on the games that have it loaded. It works with OdinOnDemand 1.3.0 and leaves other versions alone; without EasyRelocate 1.1.1 a moved speaker is followed when it loads.

## 0.44.2

*Cartur's map search and hide key cover HUDCompass's pins* works with Cartur's Map Pins 2.1.0. Its hide key now steps through all pins, only your own, only auto pins and none. Carts, ships and portals from HUDCompass count as auto pins: they stay with only auto pins shown and are hidden with only your own or none. The patch stepped aside on 2.1.0 because that code changed. *The compass follows Cartur's map* keeps working and follows the new steps too; 2.1.0's new setting that hides emptied chests on the map does not reach the compass.

## 0.44.1

*HUDCompass keeps its pin icons* stepped aside on 0.44.0 although HUDCompass had not changed: the new code check wrote decimal numbers as text, and the game's runtime writes some of them differently. Numbers are now compared by their exact value, the same on every runtime.

## 0.44.0

The patches on HUDCompass, Cartur's Map Pins and TargetPortal check the other mod's code in a new way. They compared its compiled bytes, which change whenever the mod gains new parts anywhere, even in code that stays the same, so Cartur's 2.0.1 update switched two patches off for nothing. They now compare what the code does: each step, and the names of what it calls, reads and writes. An update that leaves that code alone keeps the patches working; one that changes it still makes them step aside. Nothing else changes.

## 0.43.23

*The compass follows Cartur's map* and *Cartur's map search and hide key cover HUDCompass's pins* work with Cartur's Map Pins 2.0.1 as well. Both stepped aside after its update because the compiled code they check differed. The code of what they use is the same as in 2.0.0; 2.0.1 added new parts, which renumbers references inside the old code. Cartur's new default opacity per kind is part of a pin's colour, so the compass shows it too.

## 0.43.22

*TargetPortal's pins follow their portal* now keeps a favourite with its portal also when the portal is moved while TargetPortal shows no pins, which is most of the time: it drops its pins on leaving a portal unless its icons are shown. Vigil remembers each favourite portal by the portal's id in the world, which a move does not change, in its own entry of the character's data, and once a second rewrites the favourite of a portal that stands somewhere else. TargetPortal's own favourites keep their form, so switching the patch off leaves them as they are.

## 0.43.21

Two new patches, off until switched on.

*HUDCompass's pins follow their portal, cart or ship* (`Patches.HudCompassPinsFollow`). The game redraws its map pins only when something asks for it, such as walking or zooming the map, and HUDCompass writes a pin's name and colour only when it makes the pin. So a portal moved, renamed or linked while you stood near kept its old place, name and colour on the map until the pins were hidden once, as entering a portal with TargetPortal does. On, the pins are compared with their portal, cart or ship four times a second, a redraw is asked for when one differs, and a pin with an old name or colour is made again. It works with HUDCompass 1.2.1 and leaves other versions alone.

*TargetPortal's pins follow their portal* (`Patches.TargetPortalPinsFollow`). TargetPortal names its portal pins once, so a renamed portal kept its old name on the map and in the favourites list, and it keeps favourites by the place a portal had, so a moved portal lost its favourite. On, the pins take the portal's current name and favourites move with their portal. It works with TargetPortal 1.2.7 and leaves other versions alone.

*Carts, ships and portals where they really are* now also sends a changed portal whole to every player. A player's game otherwise hears of a far portal only when it is built or on joining, so TargetPortal listed a far portal under its old name and teleported to the place it had before it was moved. This needs the server on 0.43.21 with the switch on.

## 0.43.20

New patch, off until switched on: *Cartur's map search and hide key cover HUDCompass's pins* (`Patches.HudCompassCarturMap`). Cartur's Map Pins fades the map pins that do not match its search and steps its pins through shown, all hidden and auto pins hidden with its hide key, but HUDCompass draws its cart, ship and portal pins itself, so they stayed shown. On, those pins follow both: while the hide key hides all pins or auto pins they are hidden too (a mod makes them, not a hand), and while a search runs, one whose name does not match (a portal's tag, a cart's or ship's name or type) is faded and loses its label. It works with HUDCompass 1.2.1 and Cartur's Map Pins 2.0.0 and leaves other versions alone.

## 0.43.19

New patch, set on the server, off until switched on: *Carts, ships and portals where they really are* (`Patches.VehiclePinsFromServer`). A player's game hears only of objects near it and keeps a far one at the spot it last saw, so HUDCompass's pins for far carts, ships and portals that were moved or built after joining were missing or in their old place. On, the server's Vigil keeps every cart, ship and portal of the world, tells each player the whole list on joining and every 5 seconds what was added, moved, renamed or removed. Each player's Vigil adds and removes HUDCompass's pins by it and draws a far one at the server's place, a loaded one where the game has it. It needs Vigil on the server and works with HUDCompass 1.2.1. The *Patches* tab says how many objects the server keeps and how many far ones were drawn at its place.

The patch *HUDCompass leaves your carts and boats to Cartur* from 0.43.18 is gone: Cartur's pins for carts and boats are kept only for what you have been near, so they are not the ones to keep.

## 0.43.18

New patch for HUDCompass with Cartur's Map Pins, off until switched on: *The compass follows Cartur's map* (`Patches.HudCompassFollowsCartur`, needs `HudCompassPins` on). The compass leaves out the pins Cartur hides on the map, by its hidden names or its hide key, and gives pins Cartur's colours: the colour set in its editor, its ore and berry tints, looted chests at half strength. It works with Cartur's Map Pins 2.0.0 and leaves other versions alone. The *Patches* tab says what it did.

## 0.43.17

New patch, off until switched on: *HUDCompass keeps its pin icons* (`Patches.HudCompassPins`). Every frame HUDCompass puts the map's pins on its compass and, to find each pin's icon, writes the pin's position out as text, looks the icon up by that name and crosses the name off a list, for every pin of a shown type on the whole map, near or far, so each pin costs more the more pins there are. A pin that moves gets a new icon each time. On, Vigil does that frame's work by HUDCompass's own rules: each icon stays with its position without any text, and an icon whose pin is gone is kept aside for the next new one. The compass looks the same. It works with HUDCompass 1.2.1 and leaves any other version alone. The *Patches* tab shows what a frame of pins costs, and with the switch off what HUDCompass's own takes.

## 0.43.16

New patch, off until switched on: *ComfortMe clears its hover highlight only when one is lit* (`Patches.ComfortMeHighlight`). Outside its comfort tab ComfortMe switches off the hover highlight on every piece button of the build menu on every frame, hammer out or not, looking each button's highlight up again each time. On, it does that only after a highlight was lit or the menu's buttons were rebuilt; with nothing lit there is nothing to switch off. The highlight looks the same. The *Patches* tab counts the clearings skipped and what one costs when it runs.

## 0.43.15

New patch, off until switched on: *The build menu sets up its navigation a frame later* (`Patches.BuildMenuNavigationLater`). After every open and every change of the search text the build menu links its buttons for the arrow keys and a controller, and before linking it forces every canvas to update twice and lays the whole button grid out again. With the patch on, the linking waits for the next frame, when the screen layout has placed the buttons anyway, and follows the game's rules without forcing anything. For that one frame the arrow keys and a controller still follow the links of before; the mouse is not affected. Each open's line in `Vigil-events.tsv` says what the linking took, and every search of the menu now has a line of its own: the search's time, the buttons it left shown, a rebuild of the buttons in it and its navigation setup.

## 0.43.14

A close line in `Vigil-events.tsv` that came from picking a piece says when the game handled the click at the start of the next frame, before Vigil's frame starts, and counts the pick's time in that frame, where it ran. The rebuilt parts are named by type and by whether they are hidden, nine names deep, and a close's own frame says what its screen layout rebuilt too.

## 0.43.13

Each close of the build menu in `Vigil-events.tsv` also splits the frame after it: its largest timed work, drawing, the physics engine and the untimed rest, and what its screen layout rebuilt, timed for Unity's UI and for TextMeshPro, with the rebuilt parts counted by where they sit. A pick of the piece already selected says the game kept its placement ghost. That frame often takes twice an ordinary one after a pick, and the line shows what fills it.

## 0.43.12

Pressing EasyRelocate's grab key with a build tool in hand shows a short message naming the tool, such as "Relocate: put the Hammer away first", instead of doing nothing.

## 0.43.11

*EasyRelocate: quicker, and a move always ends* also ends a move when a hammer, hoe, cultivator or any other build tool is taken in hand, and with one in hand no piece is grabbed and the hover line offering the grab is left out. Equipping such a tool during a move handed the game the tool's build pieces in place of the moving piece.

## 0.43.10

With mods that add repair tools of their own, the build menu's repair corner keeps the game's own repair hammer (`piece_repair`) instead of the last repair tool the game happened to pick, and the game treats it as its repair button. The mods' repair tools then have no button in the menu. Without the game's own repair piece in the list, the last one stays, as the game does it.

## 0.43.9

*The build menu opens faster* also clears the stray repair buttons. The game makes a repair button for every repair or remove piece but keeps, and later removes, only the last one, so with mods that add their own repair tools two or more were left behind on every rebuild of the menu and piled up over a session. After each refresh of the buttons every repair button but the game's own is removed; the *Patches* tab counts them.

## 0.43.8

*The build menu opens faster* keeps the buttons when the list holds several repair or remove pieces, as with mods that add their own repair tools: the game makes a repair button for each and keeps the last as its repair button, and that one is now compared. Before, such a list rebuilt the buttons on every open.

## 0.43.7

*The build menu opens faster* now says why it rebuilt the buttons: its line in the *Patches* tab names the last reason, and the game's log gets each reason once a session with what differed, such as the piece at a button or the repair pieces in the list.

## 0.43.6

Every patch a player switches for their own game is now off until switched on: *Jotunn's config sync with one copy of the keys*, *The wheel scrolls a chest grid with a bar*, *Wide containers fit the frame*, both EasyRelocate patches, *The build menu opens faster* and *ComfortMe redraws its badges only on a change*. A config that already has a patch's line keeps its value, so a profile's owner switches them in their own config and Gale's profile sync carries that to everyone on the profile.

## 0.43.5

A new patch for ComfortMe, *ComfortMe redraws its badges only on a change* (`Patches.ComfortMeBadges`, each player's own switch, off until switched on). ComfortMe redrew the comfort badge on every piece button of the build menu on every frame the menu was open, over a thousand on the *All* tab. Now it redraws them only when what they show can have changed: a new comfort snapshot (ComfortMe makes one at least every 0.2 s, and when you move), another player, the menu opening or closing, its buttons rebuilt, or one of ComfortMe's settings changed. The badges look the same. The *Patches* tab and the self-test say how many redraws were skipped and what one costs when it runs.

## 0.43.4

A new patch, *The build menu opens faster* (`Patches.BuildMenuFaster`, each player's own switch, off until switched on). Opening the build menu rebuilt one button per piece, over a thousand on the *All* tab with the piece mods, and set up the menu's arrow-key and controller navigation while it was still hidden, where that only forced every canvas to update. Now, when the menu would show the same pieces in the same order, its buttons stay and only their material colours and favourite stars are refreshed, and the navigation is set up once the menu is shown. Nothing in the menu changes. Each open's line in `Vigil-events.tsv` now says whether its buttons were kept and what the navigation setup took.

## 0.43.3

*EasyRelocate's ghost is a spirit* now shows. The game's crypt ghost material drew the moving piece invisible; the spirit now uses a plain see-through material, pale blue where the piece can be placed and pale red where not, still breathing. The first spirit of a session notes its shader in the game's log.

## 0.43.1

Vigil now tracks what a build tool costs. Each second in `Vigil-timeline.tsv` has a `build` column, `tool` while the tool was out and `menu` while its menu was open. Every open and close of the build menu gets a line in `Vigil-events.tsv` that splits its frame into the menu's steps: the piece buttons with their setup and material checks, the tag buttons, the rest of the open, the mods' hooks around the key, the screen layout and what is left untimed, and for a close whether a piece was picked and what its placement ghost took. An open also counts the game's language handlers, since each piece button the menu sets up adds one that nothing removes. The session summary sums up the opens and compares the frames with the tool out against those with it put away. `vigil hammer` (*Hammer comparison* in the panel) runs a deep capture of 40 s that asks for the tool out and then put away at one spot, and its report lists the game methods and each mod's own code that cost more with the tool out. Every deep capture now has that comparison when it saw enough of both.

## 0.43.0

Two new patches for EasyRelocate, each player's own switch, both off until switched on. *EasyRelocate: quicker, and a move always ends* (`Patches.EasyRelocateFixes`): the first grab of a session no longer freezes the game for about a second while EasyRelocate searches every mod for two mods that are not installed, a grab and the end of a move no longer cost about 50 ms each, and while a piece moves its ghost is updated once a frame instead of twice, so moving a piece costs what building with the hammer costs. A move now always ends: the grab key works while other keys are held, Esc ends it, a text box taking the keys ends it instead of freezing it, and an error in EasyRelocate ends it as a relog would. Each of these writes a `[Vigil] relocate` line to the game's log, so a ghost that still sticks shows why. *EasyRelocate's ghost is a spirit* (`Patches.EasyRelocateSpiritGhost`): the piece being moved is drawn see-through, pale blue where it can be placed, pale red where not, breathing slowly.

## 0.42.10

Three new patches in the *Patches* tab work on Protective Wards' wards, each off until the server sets it. *Wards repair the whole connected base* (`Patches.WardNetworkRepair`): starting repair at a ward with its alt-use starts it on every active ward chained to it by overlapping areas, and each ward repairs its own area, one damaged piece every `Patches.WardRepairSeconds` (10), until nothing is damaged; every player sees how many pieces each ward has left. Protective Wards' own repair reaches only the wards touching the one used, one piece every 10 s for all of them, and stops when its player walks away. *Wards repair by themselves* (`Patches.WardAutoRepair`): every active ward does the same without being started, by Protective Wards' own repair rules. A ward repairs on the game that runs it, so only while a player is near the base; a ward run by a game without this Vigil is left out.

*Server password for wards* (`Patches.WardPassword`, set only in the dedicated server's own config and never sent to players): a player without access to an active ward is asked for a password at it, with Protective Wards' own prompt, and the server's password adds them to that ward's permitted list; with connected access that opens its whole base. A ward with its own password still takes that one, and a switched-off ward keeps Protective Wards' own way in. After a wrong guess a player waits 2 s before the server's password is checked for them again. Never put the password into a player's config, as Gale copies a profile's configs to everyone who uses it. The server reads its config at its start, so a new password needs a restart.

A door a ward locks asks for that ward's password too, as a locked door can be all that stands between a player and the ward. Its hover names alt-use (Shift+E) for *Enter password*, and alt-use opens the same prompt for the first ward that locks the door; plain use stays the door's own. Where two wards that are not connected lock one door, each is asked about in turn. This covers every door Protective Wards locks, gates and drawbridges included.

The full self-test tries all three wherever the player stands. The server picks a spot near the player where a small test ward keeps clear of every switched-on ward, and the test places its own objects there for a few seconds and removes them after; what a test cut short leaves, the server removes later. Repair: a wall loses 1 health and has to be repaired by its ward without a start, then again after the ward's alt-use, which has to start, show the count and stop. Password: at a ward of nobody the player knows, the prompt has to appear, a wrong password and the right one right after it have to be refused, and the right one after the wait has to put the player on the list. A door of that stranger in the ward has to show the password line and open the prompt for the ward on alt-use before, and open on plain use after. God mode, which opens every ward to a ward admin, is off while that runs. A self-test routine that runs over its time now puts back what it changed.

A new patch for CycleChests, *The wheel scrolls a chest grid with a bar* (`Patches.ChestGridScroll`, each player's own switch, on). CycleChests switches chests whenever the mouse wheel turns while a chest is open, so a chest whose slots are taller than its view could not be scrolled. Now the wheel over that chest's grid or its scroll bar scrolls it the game's way, and anywhere else it cycles chests as before. CycleChests' arrow keys work everywhere. It steps aside, saying so, if a CycleChests update changes its wheel handling.

A new patch, *Wide containers fit the frame* (`Patches.WideContainerFit`, each player's own switch, on). The game centres a container's slots in the chest frame and scrolls only up and down, so a container wider than the frame lost both sides out of sight and out of reach; ExtraSlots widens a tombstone this way to keep equipped items where they were. Now such a container is shrunk evenly until every column fits, a 16-column tombstone at half size, and one that fits keeps its size. Only the drawing changes, never the items or their slots.

## 0.41.0

A new patch in the *Patches* tab, *Away players don't hold up sleep* (`Patches.AwaySleep`, off until the server sets it): a player whose game menu has stayed open for the server's minutes (`Patches.AwayMinutes`, 5) is away, and the night is skipped once everyone else is in bed. Somebody has to be in bed; moving the mouse in the menu does not count, closing it does. An away player out of bed gets no morning: no Rested, no good morning, no night counted. The players in bed are told who was away and not counted. The server and the players' games need this Vigil; a player without it is never away. The self-test, for one player alone: the game menu opened for real with seconds instead of minutes, the server told "away" and "back" as a self-test it never counts, the game's own "sleep now" tried on the player and refused, and, for admins, the server's own sleep check asked with the player up, away, and away with nobody in bed against a stand-in sleeper, all inside one call so the night is never skipped by a test, and the notice shown to the player alone.

## 0.40.0

The game starts quicker: Vigil's patcher holds mods' config saves while it starts. BepInEx rewrites a mod's whole settings file each time the mod binds a setting, so a mod with a thousand settings rewrites its file thousands of times while it loads; StartupAccelerator's delayed config save misses a mod that sets BepInEx's save switch itself, and settings bound while the main menu sets up. Now a save only marks its file until the menu shows, and then each file is written once. The files end up as they would have without the hold: a file about to be read back or opened by another mod is written first, and a file a mod writes itself stays as it wrote it. A mod that opens, checks for or copies a held settings file itself, past BepInEx, gets it written first too, so it reads what it would have, and the startup report names it. A mod's file watcher looking for its file is no mod reading it, so a watched file stays held and the watcher sees it change once, at the menu. On for a player's game (`Startup.HoldConfigSaves`), off on a dedicated server unless `Startup.HoldConfigSavesOnServer` is set. *Health > Startup*, the startup report and the self-test say how many saves were held for which files, and check each written file against its settings. If the game crashes before its menu, the files stay as they were before that start.

A mod checking for an optional mod that is not installed makes BepInEx search every folder under the plugins folder for its DLL, on every ask. While the game starts, Vigil's patcher remembers a search that found nothing and answers the next ask for the same assembly in the same folder at once; from the menu on, every search runs again, and an assembly already loaded is found as before. On for a player's game (`Startup.RememberFailedLookups`), off on a dedicated server unless `Startup.RememberFailedLookupsOnServer` is set. The startup report and *Health > Startup* say how many searches were spared, for which assemblies.

Joining is quicker with Jotunn: when the server's synced settings arrive, Jotunn checks each one with the file's list of keys, which BepInEx copies whole for every setting, seconds for thousands of settings. A new patch in the *Patches* tab, *Jotunn's config sync with one copy of the keys*, hands Jotunn one copy of each file's keys per sync, which answers every check the same way; its first answers are asked both ways, and Jotunn's own way comes back at a disagreement. Outside Jotunn's sync the keys are BepInEx's as before. It is each player's own switch (`Patches.JotunnConfigSync`, on), and it steps aside, saying so, if a Jotunn update changes that code.

The hook that watches patch changes found Harmony's rebuild method through Harmony's search by name, which lists every type of every assembly; it now asks Harmony's own assembly, so no lookup in Vigil goes through that search any more.

## 0.39.1

*Skip winter* works again with Seasonality 3.8.5, which moved its next-season rule; it stepped aside there. From 3.8.5 every game turns the season itself, so a player without this Vigil sees winter for up to 2 s at the end of fall, until the server's spring reaches them; the server needs this Vigil for the patch to hold.

Vigil starts quicker. It looked up about 80 of the game's types by name with Harmony's lookup, which lists every type of every loaded assembly on each call and, for a name not found, makes a mod with a type that cannot load log an error; each assembly is now asked for the one name and the answer kept. The startup report now splits Vigil's own start into its steps, and names the longest quiet stretches of the start: every log line until the menu shows is kept with its time in `Vigil-startup.tsv`, and each stretch of 2 s or more without one is listed with the plugin or part of the start under way and the lines either side; a stretch spent in a batch of deferred patches says so.

## 0.39.0

Vigil now comes with a patcher, `Vigil.Preloader.dll` in `BepInEx/patchers`, which BepInEx starts before any plugin. It times the game's start: Unity's own start, BepInEx and the patchers, each plugin from BepInEx's line that it is loading to the next plugin's, StartupAccelerator's patching, and the menu (a dedicated server: until its world is up). *Health > Startup* shows the last start, its slowest plugins (all of them on request), the last join to a world with its handshake and slowest messages, and the bundle cache; each start writes `Vigil-startup.txt` and `Vigil-startup.tsv`, and `vigil startup` prints the same in the console. The bundle cache, on a player's game by default (`Startup.BundleCache`) and off on a dedicated server (`Startup.BundleCacheOnServer`): the first time a mod loads an asset bundle packed with LZMA, which Unity has to unpack whole on every load, the bundle loads as before and Unity writes an LZ4 copy of it into `BepInEx/cache/Vigil/bundles`; later starts load that copy, which reads only what is used. A copy is checked against the original's asset names when it loads and refused for good if it fails or differs, and the bundle then loads the usual way in the same call. Copies unused for 30 days go (`Startup.BundleCacheKeepDays`), and *Reset the cache* or `vigil startup reset` empties the cache at the next start. The self-test checks the timeline, the patcher's hook in Unity's bundle loading, that every LZMA bundle came from a copy or got one made, that the copies matched, and a reset. The package now holds `plugins/Vigil.dll` and `patchers/Vigil.Preloader.dll`.

## 0.38.0

*Overview > Fire sounds*, a player's own setting: a slider sets the level of fire loops in percent of each fire's own, live for the loaded fires and saved when let go (`Sound.FireLevel`), reaching either the fires whose loop came without the game's sound rules or every fire (`Sound.FireLevelAppliesTo`). The game's fires play their loop through a sound component that keeps a hearth at 40 to 60 % of its own level, fades it in and lets only the nearest few of a kind be heard; a mod's fire that leaves it out plays its loop at full level, every one of them. The switch *Game's sound rules* (`Sound.ModFiresFollowGameRules`, on) gives such a fire the component with the game's hearth's values as it loads, and puts a loop that plays through no mixer group on the game's SFX group, where the SFX volume applies. The section counts the fire loops within 20 m and names the kinds without the rules; the self-test checks the loaded loops' levels and gives the rules to a muted stand-in.

## 0.37.4

Leaving the world ends a deep capture at once: one that is measuring writes its report with what it has, and all its timers come out in that frame instead of a few per frame. Before, a capture under way at a logout went on taking its timers out in the main menu for many minutes, with the recording kept on meanwhile. The logout takes a few seconds longer when a capture was under way; the events file says how many timers came out and how long it took. The self-test checks it on a short capture.

## 0.37.3

The census counts shadow casters out to the shadow distance whatever its radius, so the per-layer shadow estimate no longer stops at 60 m while shadows reach 120 m or more; everything else stays within the radius. Its lights table says how many lights the game's light distance rule switches, which is what the game's point-light cap counts. One character, moving object or particle system reads in the singular, and the cost of a character another game runs is left out when no other game runs any.

## 0.37.2

*Tools > Count objects* now shows the census's four findings above its counts: characters and their time a physics step, the shadow casters per-layer distances would drop, building particle systems simulating off screen, and lights with shadows. The shadow and particle lines are marked when they found something to change.

## 0.37.1

The census (`vigil census`, *Tools > Count objects*) now reads over a second or two instead of stalling one frame, then times every character it found for 5 s, and writes `Vigil-census-<time>.txt`: characters by kind and whose game runs them, tamed, with their time in the physics steps; shadow casters by layer and distance from the camera, with how many per-layer sun shadow distances would drop; renderers by mod with instancing and the ones that could be drawn together; particle systems on building pieces that keep simulating off screen; lights and the shadows they draw. The material copies moved into that report. Hitch reports and the timeline (`physics_ms`) now time Unity's own physics step, so a frame full of physics catch-up says how much the physics engine took (`Hooks.PhysicsStep`). The self-test runs a small census.

## 0.37.0

*Join packages built once* is now one of the patches in the *Patches* tab, switched by the server like the others (`Patches.JoinPackages`, off until the server sets it; it replaces `Server fixes.JoinPackages`). The tab names the Drop That and Spawn That versions found on your game and, for admins, what the server built and how many joins got the packages from the cache.

## 0.36.0

Every join stood the server still for about 1.5 s while Drop That and Spawn That built the config packages for the joining player from scratch. The server now builds them once and sends every later join the same bytes (`Server fixes.JoinPackages`, on by default); a dedicated server builds them a minute after its world is up, while nobody is connected. They are built again after `dropthat:reload` or when the world's location count changes, and either mod builds its own again when a part Vigil uses is missing from its version. The events file and the summary say what was built and sent, and the self-test checks that two builds come out the same.

## 0.35.1

A player's join is now timed from their connection on, so the first join on an empty server shows which mods' messages took the time, and the server records while a player is still joining. A long frame no longer ends the 10 s window before its hitch report reads it, and the minute's summary no longer empties that window, so a report shows the messages that made the frame long instead of "0 calls".

## 0.35.0

*Vigil's own cost* shows its steady work as the headline and its one-off tools apart: the self-test and deep captures per frame while they ran, and the reports taken per report. A session line gives the cost with the tools spread over the whole session. The summary's block follows the card.

## 0.34.0

Names that mods put together while playing are in no file, so their bytes and messages showed as unknown. Vigil now notes which mod hashed each name it has not seen before, once the game is in a world, and gives those values and messages to that mod. The look is capped at 2,000 a minute, and the self-test says how many names got a mod.

## 0.33.1

The panel's tables size their columns by what is in them: no more columns cutting their text off while one column takes all the room; when the card is too narrow, numbers keep their width and the longest text gives way, ending in "…". A crop's space check also counts the vines within its vine radius, as the game does, so a plant held back by a vine is explained. The self-test names a timed patch by its mod.

## 0.33.0

Each mod's own patch code in the deep capture report: once the capture has found the costliest game methods, it times every mod's prefix, postfix and finalizer on them by itself and lists the mods by what their own patches cost per frame, each with its costliest patch, and which mods change the game's code with transpilers. The section that gave every mod patching a method that method's whole time stays, under a clearer name.

## 0.32.0

World-object data by mod: the Network tab's new card captures 60 s of what your game sends (and runs on its own during a deep capture) and shows, for each kind of object, how often it was sent, how big it was each time and how much of that the game's values and each mod's values take, and which values, by changing, made objects send again, movement included. The summary lists the last capture, and the self-test checks the sizes against the objects actually sent.

## 0.31.0

The messages that keep coming at a fixed rate whatever the players do, per sender: the Network tab's new *Steady messages, per player* card shows the server's admins each one with its mod, who sends it, how often, how many kB per minute and in how many 10 s windows of the last 12 minutes it came, and each machine's summary lists its own.

## 0.30.0

What Vigil itself costs, in one place: a *Vigil's own cost* card in the Health tab and a block at the top of the summary give its time per frame (its own loops, its hooks in the game's methods and its timers on the mods' callbacks) and its share of your frame, what the open panel adds, its time on threads of its own, how fast its recordings grow and its own network messages. Its hooks are timed for 10 s two minutes into a session and whenever you press *Measure*, the timers' own cost taken off. Memory per mod cannot be told by the game's runtime and is said to be not measured.

## 0.29.0

Messages in the traffic tables carry their names instead of bare numbers: Vigil learns every name the game or a mod hashes while the game runs, names each mod's config sync message, and reads the names in the game's and the mods' files once every plugin has loaded. On the server, a message it only routes between players now shows its name and its mod. The summary and the self-test say how many kinds of message seen were named, and from where.

## 0.28.0

You can walk with the panel open: walking, running, jumping and crouching reach the game as with its inventory open, while attacks, blocking, using things, the hotbar and the game's menus stay held back, and while a field of the panel has the keyboard the keys go to it. After turning the camera with the right mouse off the panel, the cursor comes back where it was instead of the middle of the screen.

## 0.27.1

The self-test's check of OdinOnDemand's cog slider failed on every run, as it looked for the cog panels among the game's objects; it now finds them through the radios that hold them, and a failure there no longer keeps the music volume trial from running.

## 0.27.0

The self-test now tries Vigil against the game itself, on your game only, and puts everything back. It compares Vigil's object readings with the game's own within 30 m: the cover rays at fermenters, beehives and fires, a beehive's space, a crop's sun and space, a smelter's blocked smoke, and the comfort where you stand. It tries the server's weather on your game for a few seconds (set, frozen, back) and compares the roll Vigil works out with the game's. It checks OdinOnDemand's level against the game's master and music volume and its cog slider against the music slider, and tries a music volume from the slider without saving it. It makes a map pin and copies a path, then takes both back.

## 0.26.0

The server's weather, for every player running Vigil: the World tab's weather card lets the server's admins (or the world's host) set one weather for every biome, picked from a list of the biome's weathers and every weather the game knows, which narrows as you type; freeze each biome's weather and the time of day as they are, until everyone sleeps through a night; and go back to the game's own roll. Raids, dungeons and the intro keep their own weather, and the world's time goes on, so days, plants and the world's age are not held. The server keeps the choice over restarts, and the card says who chose it, when, and what the roll would give. The weather can no longer be set on the admin's own game only; the fog drawn, the wind and the time of day drawn still can. The console has `vigil weather set`, `freeze` and `back`.

## 0.25.0

With *OdinOnDemand follows the game's volume* on, OdinOnDemand's master volume slider in a player's cog panel is the game's music slider, labelled *Music Volume* with its percentage: moving either moves the other, and radios, screens and the girdle play at their own slider times the game's master and music volume. OdinOnDemand's own master volumes per kind of player are no longer counted while the patch is on; they stay in its config for when it is off, and the *Patches* tab shows them. The panel's buttons for reports, alert files and the recordings folder now copy the path to the clipboard (*Copy path*, reading *Copied* for a moment) instead of opening it in Explorer, which opened a folder of its own choosing for some paths.

## 0.24.0

A second game patch, *Skip winter*: Seasonality's seasons go spring, summer, fall, spring, as the separate SkipWinter mod did, which it replaces. Like every patch it is off unless the server switches it on, and checks itself when it starts: it asks Seasonality for the season after fall and steps aside, saying why, unless the answer is spring.

## 0.23.0

A new *Patches* tab holds Vigil's own game patches, each off unless the server switches it on for every player running Vigil; the server's admins switch them in the tab. The first, *OdinOnDemand follows the game's volume*, makes OdinOnDemand's radios, screens and girdle follow the game's master and music volume from the first join instead of playing at full level until the game has once lost focus, and gives the sound back at 100 % after AzuMiscPatches' mute in background, so the game's own sounds keep their level after tabbing out.

## 0.22.0

*Inspect an object* explains the objects the game judges by their surroundings. A fermenter shows its batch, its cover and roof, and that the game starts the batch over while either is missing; a beehive shows its cover against its limit, its biome and daylight; a crop shows what blocks its sun or space and when it is ready, and whether it withers if it is not healthy by then; a smelter or kiln shows its fuel, ore, roof and whether its smoke gets out; a fire shows whether it is wet or blocked; a creature shows how far its taming is and what pauses it, and why it does or does not breed. A fermenter's or beehive's cover rays can be drawn in the world like a windmill's. A new *World* card, *Rested and comfort*, reads where you stand: shelter, your comfort and the pieces that count, the ones skipped and the groups still missing.

## 0.21.1

A dropped connection whose traffic stopped all at once reads as the line dying again. The incoming rate Steam reports changes in steps and keeps decaying for a few seconds after the packets stop, which made a sudden stop look like a game slowing down; the verdict now compares the seconds before the real stop, found from the pause between packets as it grows and from unconfirmed data piling up.

## 0.21.0

*Spawns near you* lists the creatures hostile to you that came into a base, each once, with the base and, when your game spawned it, where and when it spawned. The game never spawns inside a base area unless an entry allows it, so these spawned outside and walked in. Each has a *Pin* button that marks your own map where it spawned, or where it came in. *Inspect an object* on a windmill shows its wind: the output now, its cover as rays blocked of 17 with what blocks each, and *Show rays* draws the rays in the world.

## 0.20.3

A player whose connection goes quiet is one alert, not one a second, and each player's connection alerts at most once in ten minutes. Reports a player's game shares on its own no longer alert; a lag or environment report sent by hand still does, and every shared report stays listed among the server's reports.

## 0.20.2

The first package, on Hexium only, so that my group's mod manager installs Vigil for our players; until now it was copied in by hand. What it does is in the README and the guide.

Vigil's own work shows in the per-mod timing as a mod of its own, area by area, so the spawn marks and the panel show what they cost. A dedicated server builds no results for a panel it does not have.
