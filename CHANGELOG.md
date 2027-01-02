<!-- Shown in the SPTpp Launcher (Changelog button). One entry per day, newest first. -->

# v1.7.7 | Group Flea Offers | 2027-01-02

## New

- **Offer on Flea:** select **several of the same item**, right-click one and list them as **one stacked offer**. Only identical items join; the button shows how many match, like "(3/5)".

## Balance

- **Flea prices** can now rise to **10x** instead of 5x when an item is bought a lot, and price changes **last twice as long**.
- **Goons and Partisan** now have a **20% chance** on the normal maps they use (Lighthouse is unchanged for now).

# v1.7.6 | Ammo Chart Stats Fix | 2026-12-28

## Bug Fixes

- **Ammo Chart:** the stat rows under the chart now show **each round's own values** (damage, penetration, velocity, recoil and the rest) instead of "5/90".

# v1.7.5 | Frostbite Fix and Bolt-Action Quests | 2026-12-28

## Bug Fixes

- **Winter:** v1.7.4's gentler frostbite **never switched on**. Now it does: frostbite hurts **half as fast**, takes about **12 minutes** in full warm gear, and **warming up** and **thawing** food and drinks are **twice as fast**.
- **The Tarkov Shooter:** **every bolt-action rifle now counts**, including the **M200**, **MSR**, **L115A3**, **Surgeon 1581**, **SV-98M**, the lever-action rifles and all **carbon** versions. Distance, scope and other rules stay the same, and progress you already made stays.

# v1.7.4 | Gentler Frostbite | 2026-12-27

## Balance

### Winter

- **Frostbite hurts half as fast.**
- In **full warm gear** it takes about **12 minutes** outdoors to set in (was about 7). With no warm gear it is still about 5, and partly warm gear lands in between.
- **Warming up** indoors or at a fire is **twice as fast**, and **frozen food and drinks** thaw twice as fast too.

# v1.7.3 | Street Urchin Row | 2026-12-26

## Bug Fixes

- **Field Perks:** the Scav raid-end **Standing** list now has a **Street Urchin** row, so the total matches what you were really paid. It shows Street Urchin's whole bonus, not only the PMC kill part. The rep itself was always paid correctly.
- **Winter raids** on maps with a sea or lake no longer freeze for a moment every few seconds.

# v1.7.2 | Easier Cozy, Real Hearing Range and Taped Heatmaps | 2026-12-25

## New

### Cozy

- **Fewer PMCs** on every map except Reserve.
- **Bots miss a lot more** at every range, including Scavs and bosses.
- **Hard PMCs stay**, and a very rare **Impossible** one can show up (about 1 in 100).

### Sound Indicators

- Each sound now shows **only as far as the game really plays it to you**, instead of fixed distances.
- **Walls, floors and ground** now block footstep arcs the way the game blocks the sound. No more arcs for someone on the surface above you in a bunker.
- On open ground, **walking** shows to about **40 m**, **sprinting** about **42 m**, **sneaking** about **19 m**. Footsteps never show past **55 m**, with or without a headset or helmet.
- **Voices** and **gunshots** use the game's own range. Suppressed guns show from as far as they are really heard.
- New settings in **F12 > Pandipak Indicator Tuning**: **Real Range**, **Footstep Cap** and **Quietest Sound** (lower shows more arcs). **Accessibility Mode** still shows everything at the old fixed ranges.

### Cursed Guns

- In about **half of raids**, one PMC carries a **cursed gun**: a random gun with **2 to 8 parts that shouldn't fit**, like stacked barrels, scope mounts or extra stocks.
- **Loot it and keep it.** The parts also work on normal guns.
- A cursed part you **take off can't go back on**.
- *The magazine and ammo are always normal.*

### Looting Heatmaps

- Every heatmap item has a **strip of coloured tape** with its **map's name** on the icon, so they are easy to tell apart in your stash and at Jaeger.

## Bug Fixes

- The **Killa Christmas helmet event is off**. Bots wear their normal gear again.
- The **Christmas Killa helmet and armor** sold for millions on the flea, even when worn out. They now sell for a little more than Killa's own versions (about **66k** and **161k**).

# v1.6.9 | Carbon Guns, PMC K/D and Smoother Menus | 2026-12-24

## New

### Carbon Guns

- **51 guns** now have a **(CARBON)** version in dark, glossy carbon fiber. **Less weight**, **+1 ergonomics** on every carbon part, same recoil.
- **60 loose carbon parts** too: stocks, pistol grips, foregrips, handguards and scope mounts. They fit wherever the plain part fits.
- They are **rare**. Look in **weapon boxes**, on **higher level PMCs** and in the **Cultist Circle**.
- A carbon gun or part is worth **3.25 times** the plain one.
- *Barrels, bolts, rails and screws stay metal.*

### K/D

- **Character > Overall** now shows your **PMC K/D** at the top and in the corner, instead of all kills (Scavs, bosses and zombies included).
- The Statistics list adds **Total, PMC, Scav and Boss K/D** after Bosses killed.
- Every K/D counts **all your deaths**, whoever caused them.

### Sound Indicators

- **New defaults** from settings tuned in play: ring offset **61**, opacity **60%**, gunshots up to **400 m**, sprinting **65 m**, walking **40 m**, death markers **off**, arc length **30%**.
- Settings you changed yourself are kept. The indicators stay **off** until you turn them on in **F12**.

## Bug Fixes

- **Menus no longer stutter** once a second. The trader badge that shows where to hand in quest items now checks a little at a time instead of all at once.
- The magazines on the carbon **NL545** and **MCX-SPEAR** are now black instead of brown, and leftover tan bits on other carbon guns are gone.
- The carbon **Daniel Defense** grip is less shiny.
- Some carbon parts could stay dark without the weave until you restarted the game. Fixed.
- **Field Office:** the upgrade countdown showed **00:00:00** if you had a build time perk. It now shows the real time left and counts down. The upgrades themselves always finished on time.
- **Fewer hitches after gunfights** on PCs with **25 GB of RAM or more**: Total Optimization's **CombatGCGuard** is now off. If you have less and notice new hitches in fights, switch it back on in **F12 > Total Optimization > 5. Anti-Shoot-Stutter**. Your choice is kept on later updates.
- **Field Perks** uses a little less memory.

# v1.6.6 | Sound Indicators You Can Tune, Night Shots and Less RAM | 2026-12-23

## New

### Sound Indicators

- **Arc Length** and **Arc Thickness** in **F12 > Pandipak Indicator Tuning**, 5 to 100%. Both start at 50%.
- Gunshot arcs appear when the **sound reaches you**, not when the shot is fired.
- **Suppressed shots** only show from as far as that gun is really heard.
- **Rain** shortens how far away footsteps and voices show: by half outdoors, by a quarter indoors, not in bunkers.
- Each rule has its own F12 switch. **Accessibility Mode** shows every sound at once and at full range, like before.

## Balance

### Night Raids

- At night, PMCs without night vision or a flashlight now take a moment longer to aim their first shot, spot you slower up close, and miss more in the dark.

### Flea Market

- Each sale now lowers that item's price by **5%** (was 1.8%).

## Bug Fixes

- On PCs with **25 GB of RAM or more**, the game no longer piles up about **1 GB of extra memory** after your first raid each session. *F12 switch: Cleanup Stays On After Raids.*
- The raid hosts should freeze much less on maps with story zones. Those freezes made bots jerky and hits land late.

# v1.6.4 | Sound Indicators, No More Menu Freeze and Cultist Circle | 2026-12-22

## New

### Sound Indicators

- **Audio Accessibility Indicators** by acidphantasm: on-screen arcs show where **gunshots, footsteps, voices and grenades** come from.
- **Off by default.** Turn it on in **F12 > acidphantasm-AccessibilityIndicators > Enable Mod**. Your choice is kept on later updates.

### Launcher

- **1.2.0:** this **Changelog**. One entry per day, newest first.
- **1.3.0:** changes that are **new to you** get a purple star, and a tag marks the version you last played.
- **1.3.1:** each day has its **own card**. Picking an **SPT 5.0** folder now tells you to install SPT 4.1.

## Balance

### Cultist Circle

- Flea-banned items worth over 3k count as **2x trader value + 55k**.
- Rounds and ammo packs count as **2x** only.

## Bug Fixes

- A launcher can no longer **delete or wipe someone else's profile**.
- The raid-end **XP report** counts Field Perks and Raid Difficulty XP, so the total and level bar show what you really got.
- The **freeze when opening the main menu** after a while in other menus is gone. The cleanup now runs in small steps.
- The game's **Automatic RAM Cleaner** is off for everyone. It caused a freeze at the main menu and at raid start.

# v1.6.1 | Smarter Death Tips and Banned Labels | 2026-12-21

## New

### Death Tips

- Each down or death shows the **one tip** most likely to have won you that fight.
- **Click a tip** to see the runner-up.
- New checks: getting flanked or caught off guard, running in the open, re-peeking the same spot, blacked legs, reloading mid-fight, missed shots, your ammo against their armor.
- **Every boss** is named, with their own tips. The first time you meet one, the second tip says how to **recognise them** or where they spawn.
- Over **200 new closing lines** to insult you with. If nothing would have saved you, it just says so.

### Dogtags

- PMC dogtags show the **difficulty** of the PMC you killed. *Older tags say "Unknown".*

### Flea Market

- Flea-banned items say **Banned** in red.
- Banned guns, parts, armor, helmets, rigs, backpacks and grenades also get a **red name**.
- If only the ammo, parts or contents are banned, it says **Remove ammo**, **Remove parts** or **Remove items** in orange.

### Weapons

- **EVOLYS 100-round mags** are Mechanic LL4 barters. *7.62: SAS drives + wires. 5.56: Awls + wires.*

## Balance

### Night Raids

- PMCs with a **flashlight** on their gun now use it.
- PMCs without night vision or a white light miss more in the dark. **Lasers don't help them.**

### Bots

- Bots that only see you through a **small gap** take longer to spot you, aim slower and miss a little more.

### Cultist Circle

- Items count **halfway between trader and flea price**, both what you give and what you get back.
- Flea finds like **Intelligence folders** are worth much more. Easy filler like graphics cards pays less.

### Flea Market

- Big guns cost more: M107A1 **~400k**, XM109 **~450k**, EVOLYS 5.56 **~240k**, EVOLYS 7.62 **~250k**.
- M107A1, XM109 and M200s need **level 30**.
- **.408 CheyTac** costs more. AP and FMJ are trader-only.
- **EVOLYS 7.62** and its 100-round mags are off the flea. The gun is a rare raid find.

### Loot

- Reserve loose loot **6x → 7x**.

## Bug Fixes

- **Darker nights** now really work. Bots take longer to spot you.
- Raids at the **late time slot** count as night, so fewer PMCs wear night vision.
- **Thrifter** no longer lists flea-banned guns.
- The **Hot Streak** flame no longer shows for Scav raids, which don't count toward the streak.

# v1.5.7 | Raid Difficulty, Death Tips and Darker Nights | 2026-12-20

## New

### Raid Difficulty

- Pick **Cozy, Standard, Brutal or Nightmare** before each raid. Whoever starts the raid picks for everyone.
- **Cozy:** easier bots, about 70% of the usual PMCs, no extract campers. *0.5x XP, 0.5x loot, 1x Field Tokens.*
- **Standard:** a fair fight. *1x XP, 0.8x loot, 1.25x Field Tokens.*
- **Brutal** (default): classic Pandipak, a touch softer. *1.5x XP, 1.2x loot, 1.5x Field Tokens.*
- **Nightmare:** more of it and angrier. *2x XP, 1.5x loot, 2x Field Tokens.*
- It changes bot aim, spotting, personalities, camping and gear, plus how often **Black Division** and **RUAF** show up.
- It has its **own panel** on the left of the map screen. A **lock** shows when a raid on your map is already loading with someone else's pick.
- The raid-end XP screen lists what the difficulty paid.

### Death Tips

- The death screen tells you **what got you** and what to do about it.
- You get a tip for **every time you went down**, even if a teammate revived you.
- The kill list shows each bot's **difficulty** after its name.

## Balance

### Night Raids

- Bots take longer to spot you and don't see as far. *A lot on Cozy, a little on Nightmare. Days play the same.*
- PMCs miss more in the dark without a light or night vision, and walk around with their **weapon lights on**.
- Fewer PMCs wear night vision: **25%** of usual on Cozy, **50%** on Standard, **80%** on Brutal.

### Bots

- Bots aim for the **head less** on every difficulty. The hardest PMCs on Brutal: 35% → **24%**.
- **Cozy and Standard:** class 5-6 armor on bots is badly worn (Cozy **10-25%**, Standard **45-70%**) and can't be repaired past that.
- On Cozy, only **one** PMC group starts in Reserve's D2 tunnels.

### Raid XP

- Base raid XP is lower, so **Brutal pays what every raid paid** before difficulties existed.
- Dying pays less XP.

### Loot

- Interchange loose loot **6x → 7x**.

### Field Perks

- Marked rooms hold at most **16 Field Tokens**.

## Bug Fixes

- **Death Tips** knows who shot you, with what and from how far, instead of saying "Unknown".
- Tips no longer **cover your EXP**. They sit right of your character.
- **The Plug** prices full-condition items against full-condition listings. No more million-rouble repair kits for 24k.

# Launcher 1.1.0 | Invite Codes | 2026-12-19

## New

### Launcher

- **1.1.0:** join the server with **one invite code**. Server and password still work under *Advanced*.
- **Backup address:** tried when the main one doesn't answer. The card shows **Direct** or **Fallback**.
- **Hidden address:** the server address stays behind an **eye icon**, handy for screenshots and streams.
- **Right SPT version:** one button changes your SPT to the version the group plays.

## Bug Fixes

- New players get their **level tokens** right away.

# v1.5.1 | The Story Goes On and ORBIT | 2026-12-16

## New

### Story

- A **long new chapter** starts by itself once you finish the current one. *No spoilers.*
- It brings new **items, crafts and trader offers**.
- This chapter is **personal**. Progress in your other quests is still shared.
- On its last map, the gear you bring **always comes back**, even if you die. Loot you find there doesn't.
- Terminal's old early quest chain is gone, because the new chapter replaces it. You keep items, XP, skills and perks.

### Bots

- **ORBIT is back:** between fights, PMCs and Scavs head for places, loot and leave through extracts. *SAIN still runs the fighting.*
- Bots can pick up Field Tokens and Bitcoins, and may **take car extracts** before you do.

### Cultist Circle

- A **value bar** below the circle's inventory shows what your sacrifice is worth and where better rewards start.
- The striped area is where your sacrifice can land. *Each one rolls 70% to 140% of its value, plus your Hideout Management bonus.*
- The whole bar is striped when your items match a **special recipe**.

### Weapon Modding

- Part lists have **RECOIL, ERGO and WEIGHT** sort buttons. Best comes first.
- Your pick stays on for every list until you change it.

### Graphics

- **Dynamic External Resolution** is removed. The view around a magnified scope stays sharp while you aim.
- *If scopes cost you too many frames, lower DLSS or FSR in the game's graphics options.*

## Bug Fixes

- **Transits** no longer leave you stuck on the loading screen when you load faster than the host.
- Building a preset from the flea picks the **cheapest part** again.

# v1.4.3 | Build On Teammates | 2026-12-15

## New

### Field Perks

- **Build on a teammate's hexagons:** theirs count as steps for your own path.
- Lines between you and a teammate fade from your color to theirs. Lines to a hexagon you can buy are **white**.
- A new **F12** slider sets how bright teammates' colors are.
- The respec window says which teammates it would affect. Hexagons that relied on your path are **refunded by mail**.

### Quests

- The Quest Tree has loyalty tiers, story lanes, smooth zoom, lock reasons and **reward search**.
- **Behind the group?** Quests your friends finished are accepted and filled in for you. You still hand them in.

## Balance

### Field Tokens

- A squad's found tokens are **split evenly**. Group members who weren't in the raid get **a third**.
- Tokens can spawn in stacks of up to **8**, and bots can carry twice as many.

### Field Perks

- **Mentor** gives the lowest-level squadmate a flat **+275%** XP, whatever the squad size.
- **The Plug:** Weapons, Gear, Ammo, Provisions, Medication and Keys each need their **own unlock**.

### Bots

- PMCs can start deep in Reserve's **D2 tunnels**, later waves too.

## Bug Fixes

- The raid host no longer **freezes while loading** a raid.

# v1.4.1 | Secondary Perk Slots and Quest Tree | 2026-12-14

## New

### Field Perks

- **Secondary slots:** a second row of 3, each perk at **half strength**. Each one opens together with the slot above it.
- **Perk search:** type a name or stat and press Enter. The rest of the tree goes dark.
- Slots show how many of a perk's hexagons you own. **Active Now** lists Character perks first.
- You can zoom out further.

### Quests

- **F4** opens QuestCodex plus the new **Quest Tree** in your browser, with everyone's live progress. *Turn the second tab off in F12.*

### Weapon Modding

- **Quick buy** also buys parts from the cheapest flea offer and assembles the gun. *Shift + click only buys.*
- Hold **Alt** to compare stats.

### Hideout

- Room lamps light up with **tube lights**.

### Mods

- Trader Modding **2.2.0**, Hideout Extensions **1.5.1**, CLASSIFIED **1.4.0**, UnityToolkit **2.0.3**, Better BepInEx **1.0.9**.

## Balance

### Flea Market

- Everyone can list at least **10 offers** at once.

## Bug Fixes

- **Offer on Flea** stops at your flea offer limit.
- Hideout building no longer takes **whole stacks** of materials.
- Better BepInEx ignores fake F13 presses from overlays.
- **CLASSIFIED** debrief guns are the right way up.

# v1.3.79 | Group Quest Popups and K9 Kennel Sharing | 2026-12-13

## New

### Quests

- When anyone in your group moves a quest objective, everyone sees **who, which quest and the new count**, in raid and in the menus.
- The **Henry Big Boy** counts for bolt-action quests.

### Hideout

- **K9 kennel** levels are shared across your group. Whoever builds it pays, and everyone gets it within seconds.

### Field Perks

- Conditioning, Learning, Combat and Global Growth show **one popup** instead of one per skill.
- **Thrifter** can make your flea offers **sell faster**.

## Balance

### Loot

- Reserve loose loot **5x → 6x**.
- Loose loot never rolls **below a map's average**.

### Flea Market

- Prices react to purchases **within an hour**.
- Whole guns are priced between the gun and its parts, so they're **less suspiciously cheap**.

## Bug Fixes

- Quest kills from raids are **added up**, so shared counts stay equal.
- **Offer on Flea** works even when nobody else is selling the item.

# v1.3.76 | Looting Heatmaps | 2026-12-12

## New

### Maps

- **Looting Heatmaps:** carry one anywhere on you and the live map shows where that kind of loot spawns. Hover an icon to light up its area.
- Six kinds per map: Valuable, Information, Technical, Medical, Weapons, Provisions.
- Barter them from **Jaeger LL2**: that map's **plan map + 1 Printer paper + one matching item**, like a Gold skull ring for Valuable.
- They're not on the flea, rare on bots, and don't fit in cases.
- **6 new plan maps** on the flea from level 15: Reserve, Lighthouse, Streets, Ground Zero, Labs, Labyrinth.

### Field Perks

- The **FIELD PERKS** section comes first on the raid-end experience screen.
- **The Plug's** offers above your flea level are greyed out.

## Balance

### Field Tokens

- **Bosses always** carry tokens. PMCs, Rogues, Raiders, RUAF, Black Division and others **sometimes** do.
- Tokens you bring out are also **mailed to the rest of your group**. If you die, tokens you kept still count.
- Tokens **can't be carried into a raid**.
- Tokens are a bit rarer in loot: 4.8x → **3.5x** Bitcoin.

### Field Perks

- **Constructor** goes up to **85%** build time, or 95% with Room Salvage.
- Perk and skill bonuses together stop at **99%**.

### Bots

- Bots take **1.75x longer** to settle their aim, and spray **5% wider**.
- Bots flinch longer when hit: 0.65 s → **0.9 s**. *Scavs stay at 0.65 s.*
- Customs starts with up to **10 Scavs** (was 5), and **3 Scavs** guard each gas station.
- At most **20 zombies** at once (was 30).

### Flea Market

- Each purchase raises an item's price by about **10%**, up to **5x**. The Plug's sales count too.
- The **Radian Model 1** costs about **415k**, like live.

### Traders

- Artem no longer sells the **Abandoned Medical Box**.

### Weather

- Winter **storms** are off. Normal snowfall is back.

## Bug Fixes

### Field Perks

- A teammate's **Hot Streak flame** shows on their loading bar for everyone.
- Shared Perks unlock **The Plug** for teammates too.
- **The Plug's** bundles cost the whole pack, and he no longer sells developer gear.

### Loot

- Field Tokens no longer lower **Bitcoin's** spawn chance.

### Traders

- Fence no longer sells **K9 lockers** for almost nothing.

### Maps

- **Car extracts** work when a second player pays.

### Ammo Chart

- Menus and tooltips show above the screen, not behind it.

# v1.3.73 | Shared Perks and Perk Feedback | 2026-12-11

## New

### Field Perks

- **Shared Perks:** your group trains **one tree together** and uses every perk on it.
- **Character perks** go in your own slots. **Hideout perks** are always on for everyone.
- What you trained is drawn in **your own launcher color**, teammates' in theirs, and hexagons you both own in **white**.
- Train the **same hexagons** as a teammate, then split off your own way. A shared hexagon's strength counts once for the group.
- The tree **updates by itself** when a teammate trains something.
- Everyone's old hexagons were **refunded** by mail for a fresh start. *Rails you train again don't pay their XP twice.*
- **20 more perks** show in the in-raid perk feed, like reloading, searching, stamina, recoil, avoided jams and bleeds.
- Menus show which perk changed a **price, timer or bonus**. *Hide them with "Perk tags (menus)".*
- The **Hot Streak** multiplier is small and raised, like an exponent, and squadmates' flames show on the **loading screen**.

### Insurance

- Joining a raid with uninsured gear **asks first**. *Insure First* takes you there, then into the raid. *Join Anyway* goes straight in.
- Scav raids and gear you keep on death never ask. Turn it off in **F12**.

### Interface

- Magazine presets show **how much of each ammo** you have.
- Prices also show in raid on found-in-raid **quest items**.

### Launcher

- **1.0.5:** choose your own **profile color** with the eyedropper by your profile icon.

## Balance

### Field Tokens

- Tokens are about **4x more common** in loot, with at least one stack in every raid.
- You get **1 token every level**, instead of 4 every 5 levels. *Therapist mailed what you were owed.*

### Hideout

- **Field Office** costs changed: 87k, 172k and 286k roubles, plus training items.
- Level 2 needs **Rest Space 2** instead of Intelligence Center 2.

### Field Perks

- **Constructor** also shortens Field Office builds, up to **95%** (was 80%).

### Bots

- Labs starts with **8 to 12 PMCs** (was 10 to 15).

### Flea Market

- About **1 in 4** offers is a **barter**.
- Items have fewer offers, and about **1 in 4** can be sold out.

### Traders

- **Bitcoin's** price follows live.

### Weather

- No more **blizzards**.

## Bug Fixes

- Dragging one perk onto another no longer leaves a **copy stuck** on screen.

# v1.3.66 | Train A Path and Smoother Menus | 2026-12-10

## New

### Field Perks

- **TRAIN PATH** buys the whole cheapest path to a later perk in one click.
- The path lights up, and you see **every stat** before you confirm. *It never uses a Bridge, and closed gates have to be opened first.*

### Performance

- Mods load much faster at game start. *About 52 → 30 seconds on the test PC.*

### Insurance

- **Worth It After** always shows a number of raids, never NEVER. It counts the raids until insurance has probably brought **one kit back**.

## Balance

### Insurance

- Premiums: Prapor **25%**, Jaeger **55%**, Therapist **90%**.

### Bots

- More PMCs start on **Woods, Shoreline, Streets and Lighthouse**, and more bots fit on each.
- Factory starts with **6 to 10 PMCs**, Labs with **10 to 15**.
- More **Scavs**, and bots no longer despawn.

### Field Tokens

- **Filing cabinets** can hold Field Tokens.

## Bug Fixes

### Maps

- Joining a raid loads the **map version it's running**, whatever you picked.
- A late Scav raid no longer **shortens the next raid**.

### Performance

- Clicking between menus **no longer freezes** while waiting for the server.
- Shorter freezes when entering the hideout and after raids.

### Interface

- **Female voices** are no longer louder than the male ones.

# v1.3.61 | Mod Updates and Native Field Office | 2026-12-09

## New

### Hideout

- The **Field Office** opens like a normal hideout station, with its requirements, build time and one Construct / Upgrade button.
- **Field Office** levels are shared with your group. One of you builds, everyone gets it.
- **Hideout Extensions 1.5.0:** Floor Plan mode on **F7** for walls, doors and arches.

### Bots

- **COMET 1.3.0:** PMCs pick their fights. They can let you pass, protect loot, or pull back when hurt or outnumbered.
- A shot from **someone they can't see** past 80 m sends PMCs to cover.

### Maps

- **Dynamic Maps 1.3.1:** optional round minimap. Drag it with **Ctrl + Shift + Z**.
- Camera marker while **spectating**, and smoother markers.

### Weapons

- **Benelli M4** at Jaeger LL3 for 71,000 roubles.

### Field Perks

- The line under a perk's name shows its **type and status**, like "Equipped, Slot 2".

### Launcher

- **1.0.4:** a real **progress bar** with a percent, a download count and file checks.
- First installs are much faster, and long catch-ups take **one update**.

### Mods

- K9 Companion **1.5.3**, Ultimate Flea **1.3.3**, All Quests Checkmarks **1.4.2**, Better BepInEx **1.0.7**, WTT Legends **1.1.1**.
- **AmmoGraph** has a tidier page. Quest Checkmarks counts your stash better and speaks German.

## Balance

### Field Perks

- **Mentor** gives the lowest-level squadmate **+115%** per extra player.
- **Hot Streak's** XP, money and time bonuses sit on separate hexagons.

### Traders

- Artem and Dr. Yang no longer sell **six late-game items** banned from the flea: M855A1, .300 Blackout AP and CBJ, M61, the X-47 50-round drum, and class 5 dog plates *(now class 4)*.

### Hideout

- The South wing and West hall no longer need the **Emergency Wall** at level 6.
- Field Office levels 2 and 3 cost **one item less**.

## Bug Fixes

### K9

- **K9** save files can't be lost in a crash, and many kennel problems are fixed.

### Zombies

- **Zombie Tagilla** fights properly again.

### Hideout

- Moved hideout areas stay put after a restart.

### Interface

- Fewer main-menu **stutters**.
- **Mouse buttons** can be bound in F12 again, and Reset works on every setting.

### Weapons

- The **L115A3** earns its mastery properly.

# v1.3.56 | 18 New Perks and the Perk Feed | 2026-12-08

## New

### Field Perks

- A new tree with **62 perks**, 18 of them new. *Old hexagons were refunded by mail.*
- **Perk feed:** in raid, a perk's **own badge** lights up above the weapon panel each time it helps you.
- **Raid end:** a list of what your perks paid.
- Pick **Always shown, Autohide or Always hidden** for each under **Settings > Game**.
- Each perk's tooltip says what it does in **one short line**.

### Scav Perks

- **Pocket Doctor** and **Pocket Mag:** your Scav brings extra meds and mags.
- **Second Shift:** a chance to skip the Scav cooldown for the whole party.

### Workshop Perks

- **Lucky Scav:** better, faster Scav Case.
- **Recycler:** get some craft ingredients back. **Room Salvage:** cheaper upgrades, with refunds.

### Connections Perks

- **Contractor:** bigger quest rewards. **Courier:** cheaper BTR and transit deliveries.
- **Hookup:** Therapist mails you hideout items. **Talented Worker:** trader repairs can add a buff.

### Veteran Perks

- **Marksman** and **Leg Meta:** XP for headshot and leg kills. **Bounty Hunter:** boss XP and money.
- **Mentor:** solo and squad XP.
- **Hot Streak:** more XP for each extract in a row, with a flame beside your name. It also pays up to 20,000 roubles per PMC extract, times your streak.

### Combat Perks

- **Brawler:** cheaper melee swings. **Range Matters:** harder hits past 150 m and under 10 m.

### Field Tokens

- Get out alive with tokens and **every squadmate** is mailed the same number.

## Balance

### Field Perks

- One Bridge hexagon costs **10 tokens** at most.
- Raiders, Rogues, Black Division and RUAF pay **half** of the PMC kill XP bonuses.
- Boss guards and the Cultist Priest pay **half** the boss XP and **10%** of the bounty.
- Cultists, Infected and event Scavs pay **half** of the Scav bonuses.

### Deliveries

- BTR and transit deliveries take **30 minutes**. Courier cuts that to as little as 3.

## Bug Fixes

- **The Plug's** popup no longer covers its own stat names.

# v1.3.51 | Field Office Upgrade and Respec | 2026-12-07

## New

### Hideout

- The **Field Office** is a real hideout upgrade with 3 levels, between the Lavatory and the Stash. *Items must be found in raid.*
- Level 1 needs **Intelligence Center 1**, level 2 **Intelligence Center 2**, level 3 the **Gym**.

### Field Perks

- **RESPEC** button: 750,000 roubles clears your tree and slots, and refunds every Field Token by mail. *The roubles aren't refunded.*

### Launcher

- **1.0.3:** long catch-ups count along, like **Update 3 of 25**.

## Balance

### Traders

- **Artem and Dr. Yang** prices and loyalty levels redone. No more 10,800-rouble Salewas.

### Zombies

- **Zombie Tagilla** can carry Field Tokens.

## Bug Fixes

- PMCs with **visors or glasses** react at normal speed again. They counted their own glass as a window.
- The **Field Office** screen shows its own icon and only its own upgrades, not the Intelligence Center's.

# v1.3.49 | Bridges and The Plug's Weapons | 2026-12-06

## New

### Field Perks

- **Bridges:** a web of 417 small hexagons links every branch in **46 places**. Opens at **Field Office level 2**.
- Crossing one hurts: **-20 HP** to a random arm or leg, **-10 energy**, **-10 water**. *It never kills you.*
- Most Bridge hexagons cost **2 to 8 tokens**. Skipping a perk's max level on the way needs **Field Office level 3**.
- **Space** trains the selected hexagon. **Esc** closes the popup first.
- **Vault Packer** works in raid too.
- Stat bars fill toward the perk's **max**, and buttons light up and click when you hover.

### The Plug

- He sells random **weapon builds** and **armor with plates**, once you unlock Weapons and Gear. *Some builds miss a vital part, and top attachments are rare.*
- A build costs the cheapest flea price of **every part**, minus your Item Discount.
- His offers sit at the **top of the flea** with a gold stripe.

### Hideout

- The **wishlist** covers the Field Office and the other new hideout rooms. Tooltips say which room needs an item.

### Launcher

- **1.0.2:** your profile page shows your **Field Tokens**.

## Balance

### Field Perks

- Rails give **2,500 XP** (was 1,000).
- **Shortcuts** cost 1 to 6 tokens extra, and the price shows before you can reach the hexagon.
- **The Plug's** second hexagon adds to all four of his stats.

### Zombies

- A strike hurts more: **3 hits** kill through chest armor, 2 without.
- Regular zombies have **less body health** (chest 540 → 396).
- **Zombie Tagilla** has **1.5x** body health.

## Bug Fixes

### Field Perks

- **Medic** speeds up medkits like the Salewa, Grizzly and IFAK.
- **Stoic Soldier** really lowers the damage that spreads from a blacked-out limb.
- **Fence's Sell All** shows your Favorite Rat bonus.
- **Thrifter** offers show up within seconds of an upgrade.
- Small stat gains show their **decimals**.

### Field Tokens

- The **Field Token count** includes tokens in wallets, cases and backpacks.

# v1.3.43 | New Tree With Many More Perks | 2026-12-05

## New

### Field Perks

- A new tree with a new shape. *Old hexagons were refunded by mail.*
- Many perks have **several stats**, and each hexagon raises one of them. Some perks have **two max hexagons**.
- **Over 40 more stats** work, from Jump Height and Breath Hold to Arm Stamina and Draw Noise.
- XP bonuses are split into **Survival, Kill, Looting and Healing**.
- Meds are split: **medkits**, **bandages and tourniquets**, and **splints** each have their own speed.

### Character Perks

- **Tough:** hits do less damage.
- **Stoic Soldier:** less damage spills over from a blacked-out limb.
- **Grey Man:** bots wait up to 1 second before their first aimed shot and hear you from less far. *Return fire isn't delayed.*
- **Early Bird:** shorter extract countdown as a Scav, and late Scav raids start up to 10 minutes earlier.
- **Silver Spoon:** your Scav carries more cash.
- **Favorite Rat:** selling your Scav's leftovers pays more and gives Fence rep.

### Hideout Perks

- **Vault Packer:** bigger stacks, up to double.
- **Thrifter:** more bundles, full weapon builds and buffed gear on the flea.
- **Cursed Returns:** better and faster Cultist Circle rewards.
- **Shelter Provider:** you heal faster in the menus and while you're away.
- **Constructor:** stronger hideout bonuses.
- **Bargainer:** part of a paid car extract's fee comes back by mail.
- **Deal Shark:** barters that need 2 or more items cost fewer.

# v1.3.38 | Cleaner Field Perks Page | 2026-12-04

## New

### Field Perks

- Click a hexagon and its details open **right beside it**, joined by a **dashed gold line**.
- **Drag** a trained perk from the tree onto a slot.
- The gain you'd get **pulses green**.
- **Active Now** uses the whole left column, and Field Tokens sit at the top right.

# v1.3.36 | The Perk Tree and The Plug | 2026-12-03

## New

### Field Perks

- Field Perks is now a **full perk tree**. Every hexagon is bought on its own with Field Tokens.
- **Drag** to move, **scroll** to zoom, **hover** to see what a hexagon changes and why you can't train it yet.
- Character perks have warm lines, hideout perks cool ones, and every branch **shows its name**.
- Stats show as **bars**, with the next gain in green. **Active Now** lists every active perk.
- **Rails**, the small hexagons along a path, give **1,000 XP** each.
- *Perks from the old tiers were cleared.*

### The Plug

- **The Plug is open:** a hidden trader who only sells on the **flea**.
- His offers are **locked until you learn him** in Field Perks.
- At his best, up to **80%** of items get an offer, at up to **10% off**, with **10 to 20** items per offer. Bundles go up to 25% off.

## Balance

### Field Tokens

- Therapist pays **102,250 roubles** per token (was 32,000).

# v1.3.24 | Field Perks | 2026-12-01

## New

### Field Perks

- **32 perks** to learn and upgrade. Open them from the arrow on the **SKILLS** tab.
- **Character perks** work in one of 3 slots: weight, stamina, recoil, reloads, meds and more.
- **Stash perks** are always on: traders, crafts, builds, insurance, Fence rep and more.
- Build the **Field Office** to open more slots and the top upgrades.
- A **prestige or wipe** resets your perks.

### Field Tokens

- Perks cost **Field Tokens**. Find them on bosses and in loot, or level up: Therapist mails **4 every 5 levels**.
- A **counter** sits beside your GP coins.

## Balance

### Insurance

- **Prapor:** 35% return, 1-2 hours, 30% premium.
- **Jaeger:** 50% return, 16-24 hours, 45% premium.
- **Therapist:** 65% return, 48-72 hours, 60% premium.
- **Worth It After** counts return time much more lightly.

### Revives

- A revive takes **12 seconds**. Medic makes it faster.

# v1.3.22 | Ammo Chart Menu and Blood Samples | 2026-11-30

## New

### Ammo Chart

- **Right-click** a round for the game's normal item menu, with inspect, linked search and wishlist.

## Bug Fixes

- The chart's tooltip shows **on top** of the window.
- Halloween **blood samples** work in co-op.

# v1.3.21 | Ammo Chart | 2026-11-29

## New

### Ammo Chart

- Right-click any ammo, mag or gun and pick **AMMO CHART** to see damage vs penetration, in the game's own window style.
- Click a round for its stats and its chance against armor class 2 to 6.
- Each caliber has its own **color and shape**, with head and thorax one-shot lines.
- Pick a whole **weapon class**, only your **stash**, or modded rounds. Set your own **hotkey** in F12.

### Quests

- **Quest Codex** search also finds quest rewards.

## Balance

### Traders

- Loyalty levels no longer need **rouble sales**.
- **Fence** sells at about half price.
- **Artem** costs at least **2x** base value, and **5x** for top-tier gear.

### Loot

- Woods containers **1x → 2x**.

### Zombies

- Regular zombies have **more health**, and up to **30** can be up at once.

## Bug Fixes

- **Zombies attack** in melee again.

# v1.3.19 | Informative Insurance and Mod Updates | 2026-11-28

## New

### Insurance

- The insurance screen shows each trader's **return chance, value, time and premium**, colored best to worst.
- **Worth It After** shows how many raids until insurance pays off.

### Bots

- **COMET 1.2.0:** bots hear footsteps by pace, PMCs line up their first shot, and they drop fewer mags.

### Weapons

- **L115A3 .338 rifle** at Jaeger LL4 for 310,000 roubles.

### Quests

- **Three new quests**, plus an optional Ragman quest for Icebreaker.
- Quests use the **1.0 briefing text**, and some drop optional or duplicate steps.

### Maps

- **Icebreaker:** pay the fare or bring a Sudak-Tudak kit to get in.
- **Customs:** bots carry the ZB-1013 and Security post keys.

### Mods

- Factory Classic **1.3.3**, Fums' Customs **1.0.7**, K9 Companion **1.5.1**, Icebreaker **1.2.5**, Wishlist Extended **1.2.1**.

## Balance

### Bots

- Bots that lose you need up to **0.3 seconds** to re-spot you, or **0.55** behind see-through cover. *Under a second out of sight: no delay.*
- Bots place the sounds they hear **less exactly**.

## Bug Fixes

### Maps

- **Halloween Factory** no longer has see-through spots or silent barbed wire.
- **Fums' Customs** has its graffiti, signs and sniper-zone gunshots back, and no more grey band on the horizon.

### Bots

- Bots no longer get stuck **reloading forever**.

### K9

- **Dog kills** are lootable, and dog saves are no longer lost.

### Loot

- **Quest items** no longer spawn in loose containers and backpacks.

# v1.3.15 | Obstructed View and Downed Spectating | 2026-11-27

## New

### Bots

- Bots struggle to see you through **grates, fences, tall grass and glass**. They spot slower and aim worse. *Adjust it in SAIN's F6 menu.*

### Squad

- While downed, press **V** to watch your squadmates. Click to switch between them. A revive snaps you back.

## Balance

### Squad

- You no longer **bleed out on a timer** while downed, unless the whole squad is down. You can still hold the give-up key.

### Bots

- **ORBIT** is removed. PMCs fight back more directly again. *Ladders stay.*
- PMC **personalities** are more mixed, and can change mid-raid.
- Bigger gap between **easy and hard PMCs**.
- The **Goons** hear and aim normally again.
- **RUAF** squads are smaller and fewer: one group per raid at most.

### Loot

- Gear on **AI PMCs** counts as found in raid.
- Streets loose loot **4x → 5x**.

### Traders

- **Artem** charges 2x to 4x what other traders do, and his barters are fairer.

## Bug Fixes

- **Paid car extracts** work for more than one player.
- **Quest sharing** keeps working after you open the hideout.
- The raid host no longer crashes on **transits**.
- Some Scav bots no longer **stand still** all raid.

# v1.3.11 | New Maps and Shared Progress | 2026-11-26

## New

### Maps

- **Terminal**, with its own quests and the **Survivor** route.
- **Icebreaker**, unlocked after Mechanic's Boreas - Part 3.
- Bigger **Interchange**, **Lighthouse** and **Labs**.
- **Fums' Customs** joins the Customs map picker.
- **Ladders** you can climb, synced in co-op.

### Quests

- **Shared quests:** your group's objectives count for everyone, and show up in your Tasks menu within seconds.
- **Quest Codex** and **Briefing** help you plan before a raid.
- More quests from Tarkov 1.0.

### Hideout

- A friend's finished **hideout upgrades** show up within seconds. *Stash and weapon stand upgrades need a profile reload.*

### Bots

- **ORBIT** moves bots around the map with a purpose. Far-away bots **fight for real**.
- **RUAF** patrols and checkpoints.

### Stash

- **Drag a box** over items to sell each one to the best trader you've unlocked.

### Interface

- Press **F12** for a better mod settings menu. **Ctrl + F** searches it.

### Performance

- **57 performance settings** applied for everyone. Change them in **F12**.

### Weather

- **Streets** keeps the game's normal winter instead of Winter Outbreak.

## Balance

### Maps

- **Modded bots** like RUAF and Black Division don't show on the in-raid map.

### Loot

- **Bad loot rolls** are pulled closer to average.
- Items in your **secure container** stay found in raid when you die.

# v1.3.0 | K9 Companion and Halloween | 2026-11-25

## New

### K9

- Bring a **dog** along with K9 Companion.

### Hideout

- **Hideout Extensions** adds new rooms.

### Interface

- **Halloween** menu backgrounds and a rotating loading splash. Pick them in Settings > Game.
- The group's **item value colors**, quest colors, map, stash, wishlist and ping settings. *Your own settings and controls are kept.*

### Performance

- **Total Optimization** for better frame rates.

### Launcher

- The first **SPTpp Launcher**: one button installs and updates everything.
- **1.0.1:** the launcher **updates itself**.

# v1.1.0 | First Release | 2026-11-24

## New

### Launcher

- The first **Pandipak**, with a small updater script.
