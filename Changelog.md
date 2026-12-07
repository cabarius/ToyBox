### ToyBox Rogue - Ver 2.0.23 (built for 1.7.0.2049)
* (***ADDB***) Recompile; Some TB2 upgrade shenanigans.
* (***ADDB***) Make first start window a little better; have it force pop on start.

### ToyBox Rogue - Ver 2.0.22 (built for 1.7.0.2049)
* (***ADDB***) Jealousy Begone now also covers Stella's romance
* (***ADDB***) Jealousy Begone now also covers Solomorne's
* (***ADDB***) Remote Companion Dialog no longer treats party members as "elsewhere" (e.g. in-party companions reacting as if they had been on the ship)

### ToyBox Rogue - Ver 2.0.21 (built for 1.7.0.2049)
* (***ADDB***) ChangeParty now enabled for unnamed new GameMode
* (***ADDB***) ObjectHighlightToggle now disabled for unnamed new GameMode
* (***ADDB***) Fix "Always Hit" now working for a redirect too
* (***ADDB***) Fix EquipmentChangeDurignCombat for new update
* (***ADDB***) Fix Change Stats for new update (Owlcat ._.)

### ToyBox Rogue - Ver 2.0.20 (built for 1.6.1.511)
* (***ADDB***) Adjust pipeline to strip languages from nexus builds to not have to use Nexus AI Generated tag.

### ToyBox Rogue - Ver 2.0.19 (built for 1.6.1.511)
* (***ADDB***) Remote Companion Dialog no longer applies to a few dialog nodes where it broke quest logic

### ToyBox Rogue - Ver 2.0.18 (built for 1.6.1.511)
* (***ADDB***) Unrecruit button now shows for recruited non-story companions in party or on ship again.

### ToyBox Rogue - Ver 2.0.17 (built for 1.6.1.511)
* (***ADDB***) Disabling Size Overrides now restore the size
* (***ADDB***) Fix static +1 flat stat modifier not working
* (***ADDB***) Fix BuffDurationMultiplier issue?
* (***ADDB***) Allow changing the rank of features which scale with their rank (e.g. Skill Advancements), also beyond their max rank
* (***ADDB***) Add setting to allow changing the rank of every feature

### ToyBox Rogue - Ver 2.0.16 (built for 1.6.1.511)
* (***ADDB***) Fix MovementSpeedMultiplier sometimes applying twice
* (***ADDB***) Harden Updater in case of download failure
* (***ADDB***) Fix disabling + re-enabling of disable psychich phenomena stuff not working properly
* (***ADDB***) Quest Editor now relies on explicit IsRevealed property for objectives
* [LLM-Based]: Added German Translation and completed the existing Russian Translation 

### ToyBox Rogue - Ver 2.0.15 (built for 1.6.1.511)
* (***ADDB***) Reduce log spam (related to RemoteCompanionDialog)
* (***quinnwen***) Added a talent selection multiplier to Level Up.
* (***quinnwen***) Fix dialog preview soulmark formatting crash (typo format token, localized direction text)
* (***ADDB***) Fix BPLoader Race introduced by v2.0.14

### ToyBox Rogue - Ver 2.0.14 (built for 1.6.1.511)
* (***ADDB***) Reduce allocations done by base game bp loading (PerformanceEnhancementFeature)
* (***ADDB***) Improve performance of threaded bp loader
* (***ADDB***) Fix dice overrides affecting non-D100 rolls and out-of-combat overrides not applying to skill checks

### ToyBox Rogue - Ver 2.0.13 (built for 1.6.1.511)
* (***ADDB***) Re-add Bag of Tricks => Other Multipliers => Vision Range Multiplier and make it persist across restarts and area loads.

### ToyBox Rogue - Ver 2.0.12 (built for 1.6.1.511)
* (***ADDB***) Bag of Tricks => Remote Companion Dialog: Try to fix issue of Voice Overs not being played by remote units? (Can someone please report whether this is still an issue?)
* (***ADDB***) Party => Stats => Skeleton Replacer:
  * Should now work better with other mods (e.g. ReDress).
  * Add modular (x, y, z-directional) scaling for both weapon bones.
  * Add Displacements in x, y and z directions for both weapon bones.

### ToyBox Rogue - Ver 2.0.11 (built for 1.6.1.511)
* (***???***) Add temporary placeholder Russian translation that was shared on Nexus? (The original translator was explicitly not named)
* (***WFMinerva***) Fix dice overrides like "Take 1" causing cover hits. Add separate options to make attacks always or never hit cover.

### ToyBox Rogue - Ver 2.0.10 (built for 1.6.1.511)
* (***ADDB***) Add back int parameter to Search 'n Pick
* (***ADDB***) Units from character picker no longer need to be in-game
* (***WFMinerva***) Update Chinese Localization (https://github.com/xADDBx/ToyBox-RogueTrader/pull/64)

### ToyBox Rogue - Ver 2.0.9 (built for 1.6.1.511)
* (***ADDB***) Make Party => Stats => Skeleton Replacer have separate size multipliers for left and right weapon hand

### ToyBox Rogue - Ver 2.0.8 (built for 1.6.1.511)
* (***ADDB***) Add TextField next to Slider for Visual Override feature
* (***ADDB***) Fix Visual Override defaulting to 0 instead of 1

### ToyBox Rogue - Ver 2.0.7 (built for 1.6.1.511)
* (***ADDB***) Some fixes for the settings porter:
  * Fixed some settings not being imported: toggleCameraPitch, alwaysRoll1OutOfCombat, toggleDialogRestrictions and toggleDialogRestrictionsEverything
  * Fixed CameraElevationOffset being imported even if toggleOffsetCameraHeight was disabled in TB1

### ToyBox Rogue - Ver 2.0.6 (built for 1.6.1.511)
* (***ADDB***) No longer classify Psy Rating as a Starship stat (and thereby hide it for normal units)
* (***ADDB***) Allow modifying stats which are not on the unit (thereby adding that stat to the unit)

### ToyBox Rogue - Ver 2.0.5 (built for 1.6.1.511)
* (***ADDB***) Port and fix Party => Stats => skeleton / bone editor 
* (***ADDB***) Fix Etudes tab crashing when expanding an etude whose element condition uses an evaluator that can't be resolved (e.g. HasBuff on a companion not in the party)
* (***ADDB***) Fix Etudes tab becoming empty sometimes
* (***ADDB***) Make the "Reset" button more reliable
* (***WFMinerva***) Add Chinese Localization (https://github.com/xADDBx/ToyBox-RogueTrader/pull/63)

### ToyBox Rogue - Ver 2.0.3 (built for 1.6.1.511)
* (***ADDB***) Fix "Search Description" not actually searching descriptions (it did sort by them, though).

### ToyBox Rogue - Ver 2.0.2 (built for 1.6.1.511)
* (***ADDB***) Re-add Starships section to Party Tab
* (***ADDB***) Prevent Kill Unit Action from running on friendly starships

### ToyBox Rogue - Ver 2.0.1 (built for 1.6.1.511)
* (***ADDB***) Port the TB1 Etude tab exception (where an Evaluator was necessary instead of direct guid access)

### ToyBox Rogue - Ver 2.0.0 (built for 1.6.1.511)
* See Porting/Changes.txt

### Toybox Rogue - Ver 1.7.31 (built for 1.5.0.300)
* (***ADDB***) Minor adjustments to love is free: Improved PcMale and PcFemale overrides; overriding only when necessary to get the romancy response.

### Toybox Rogue - Ver 1.7.30 (built for 1.5.0.293)
* (***ADDB***) Fix per-save settings loading too late, thereby breaking some features (e.g. Visual Size Multiplier)

### Toybox Rogue - Ver 1.7.29 (built for 1.5.0.293)
* (***ADDB***) Fix preview units not counting cheated base values for some special stats (e.g. Psy Rating)

### Toybox Rogue - Ver 1.7.28 (built for 1.5.0.293)
* (***ADDB***) Fix somewhat serious conflict when MicroPatches, ToyBox and other Owlmods that had BlueprintPatches were installed. Details:
  * When all three mentioned components where installed, ToyBox threaded Blueprint Loading would have errors; causing significant issues down the line
  * When BPIdCache is enabled; the first start after an update will always do a threaded blueprint load, causing ***people to be stuck at 42% or so in game startup*** for that first start (subsequent starts previously worked normally as long as nothing that loaded blueprints was used in ToyBox).

### Toybox Rogue - Ver 1.7.27 (built for 1.5.0.293)
* (***ADDB***) 1.5 Compat:
  * The color fixup in 1.7.23 caused various issues in threads; those should be fixed (notably by Search 'n Pick working again)
  * Fixed DisclosureToggle vertical text offset
  * Fixed Party UI spacing issue on different ui scale
* (***ADDB***) Prevent BPLoader from running too early if GUI is opened directly

### Toybox Rogue - Ver 1.7.25 (built for 1.5.0.261)
* (***ADDB***) Re-implement size change features under Party => Stats:
  * View multiplier and size override can now both be applied at the same time (previously any size override would render view multiplier useless).
  * Polymorphs (pretty much exclusively tied to cutscenes in this game) should no longer break/reset the size.

### Toybox Rogue - Ver 1.7.24 (built for 1.5.0.261)
* (***Ethyleye***) Updated Chinese localization
* (***ADDB***) Fix oversized guid tooltip on items
  
### Toybox Rogue - Ver 1.7.23 (built for 1.5.0.261)
* (***ADDB***) 1.5 Compat:
  * A new way to calculate Skillcheck Experience was added; that's now covered under the existing multipliers again
  * Remove "Make DLC1 theme play again in main menu" as there is a base game setting by now
  * Fix TB AssetLoader (UnityEngine.ImageConversionModule targetting netstandard2.1 and using System.ReadOnlySpan`1 thereby causing a compile error)
  * Fix sudden line wrapping issues caused by engine update
  * Kinda fix color issues caused by engine update
* (***ADDB***) Readd old Refill consumable feature since people complained about it being removed. I had new implementation; but the person who helped test it said there's an issue with it and then disappeared.

### Toybox Rogue - Ver 1.7.22 (built for 1.4.1.231)
* (***ADDB***) Prevent early cctor calls because of static Player fields by turning those into property getters

### Toybox Rogue - Ver 1.7.21 (built for 1.4.1.231)
* (***ADDB***) Change how Enemy Sliders were implemented: They should now take affect *after* existing modifiers are applied, meaning a x2 for hp should double hp. Thanks @Meagermantis1 for helping with testing.
* (***ADDB***) Remove some unnecessary stats from enemy difficulty sliders
* (***ADDB***) Fix Experience multiplier for some mobs and skill checks.
* (***ADDB***) Proper Buff Rank handling
* (***ADDB***) Remove "Refill consumables in belt slots if in inventory" as it is buggy. If anyone is actually using this reach out and we'll attempt to fix it.

### Toybox Rogue - Ver 1.7.20 (built for 1.4.1.217)
* (***ADDB***) Fix ToyBox breaking Owlmods in weird/random ways when it loads blueprints. (This is considered a major issue so previous versions will be marked as incompatible)

### Toybox Rogue - Ver 1.7.19 (built for 1.4.1.208)
* (***ADDB***) Fix issue with threaded loader
* (***ADDB***) PatchTool: Allow dumping sprites
* (***ADDB***) Catch more exceptions for BP GetTitle

### Toybox Rogue - Ver 1.7.18 (built for 1.4.1.206)
* (***ADDB / Microsoftenator***) Party => Mechadendrites Editor that allows adding/removing Mechadendrites?
* (***ADDB***) Fix respec for units with pets
* (***ADDB***) Refill Belt Consumables no longer works for enemies (???)
* (***ADDB***) Enemy stat adjustments now allow fractional multipliers
* (***ADDB***) Fix Version Checker
* (***ADDB***) Fail more gracefully
* (***ADDB***) "Don't use any AP during your turn" child feature is now automatically disabled when its parent is disabled.
* (***bymck***) Partial Turkish Localization?

### Toybox Rogue - Ver 1.7.17 (built for 1.4.0.185)
* (***Deltharis***) Add new Arbitrator archetype to Bag of Tricks => Override Story Occupation
* (***ADDB***) Fix Search 'n Pick issue where certain modded blueprints would have Element.GetCaption throw an uncaught exception.
* (***ADDB***) PatchTool: Special case certain Unity Value types (e.g. Vector2) and allow instantiating them.

### Toybox Rogue - Ver 1.7.16 (built for 1.4.0.185)
* (***ADDB***) Probably fixed issue where ToyBox could cause a "Unable to change equipment in combat" warning.

### Toybox Rogue - Ver 1.7.15 (built for 1.4.0.184)
* (***ADDB***) Added Bag of Tricks => Quality of Life feature to play DLC1 main menu theme again.
* (***ADDB***) DLC2 Fixes: Stuff related to the following things changed: some dialog features; stuff related to shields; Party Editor for pets
* (***ADDB***) Allow adding flat and percent boosts to enemy stats (at the bottom of Bag of Tricks); e.g. Enemy Health Multiplier
* (***ADDB***) Reset level now works in Party Tab
* (***ADDB***) Fix Skip Splash Screen
* (***ADDB***) Prevent log spam
* (***ADDB***) PatchTool: Fix rare UI crash
* (***ADDB***) PatchTool: Auto-Generate Components and Elements. ***Those need (unique) names or it could cause problems*** (e.g. in rare cases it can prevent saving). I still suggest creating your own name! This is merely a fix to stop some accidental issues
* (***ADDB***) PatchTool: Now ignore whether the element type of an array or generic constraint is abstract or an interface; e.g. properly allowing instantiation of Condition[].
* (***ADDB***) PatchTool: Now restrict new list elements to the type of the actual list object, not the field type. This could previously cause issues where the patch failed.
* (***ADDB***) PatchTool: Introduced Dangerous Patches
* (***ADDB***) PatchTool: Fixed some bugs related to Unity Objects
* (***ADDB***) PatchTool: Apply Patches later so that it runs after most content mods.

### ToyBox Rogue - Ver 1.7.13 built for Rogue Trader 1.3.1.11
* (***ADDB***) PatchTool: List elements now properly show all their fields instead of only the fields of the list type
* (***ADDB***) PatchTool: Properly track Element-types created via field Instantiation
* (***ADDB***) PatchTool: Fix collections filled with null elements breaking ui
* (***ADDB***) PatchTool: Catch error when target blueprint is missing (e.g. due to mod changes)
* (***ADDB***) PatchTool: Support sbyte
* (***ADDB***) Apply performance Transpilers only once. Whoopsie.

### ToyBox Rogue - Ver 1.7.12 built for Rogue Trader 1.3.1.11
* (***ADDB***) PatchTool: Fix regression which broke enum patches
* (***ADDB***) PatchTool: Properly deserialize nested operations with the custom converter

### ToyBox Rogue - Ver 1.7.11 built for Rogue Trader 1.3.1.11
* (***ADDB***) PatchTool: Finish implementing patch versioning (I forgot)

### ToyBox Rogue - Ver 1.7.10 built for Rogue Trader 1.3.1.11
* (***ADDB***) PatchTool: Make patch .json files better readable by serializing enums as strings and adding a No-Op when enums are unused.
* (***ADDB***) PatchTool: Show failed patches in the list as actually failed.
* (***ADDB***) PatchTool: Various Patcher optimizations, which very vastly improved initial load time for patches.
* (***ADDB***) PatchTool: Make it possible to indirectly modify localization of things by allowing changing of keys under LocalizedString => Shared => LocalizedString
* (***ADDB***) PatchTool: Prevent broken Blueprint references from crashing the UI.
* (***ADDB***) PatchTool: Prevent internal ToString exception from crashing the UI.
* (***ADDB***) Prevent CompanionInParty.CheckCondition patch from causing exceptions on game load by no longer getting companion state of disposed units

### ToyBox Rogue - Ver 1.7.9 built for Rogue Trader 1.3.1.6
* (***ADDB***) Fix Dice Rolls Cheats (e.g. "Always Roll 1") using the wrong unit as initiator for the damage negation roll from the "The Emperor Protects" feature. E.g. this could result in enemies being invincible if "Always Roll 1" is activated for the Party.
* (***ADDB***) Fix "Ignore Talent Prerequisites", "Ignore Required Stat Values" and "Ignore Required Class Levels" not working for inverted checks. *Note: Unconfirmed since nobody was available for testing*
* (***ADDB***) Fix localization removing Add/Remove buttons from Party Editor Browsers.
* (***ADDB***) Patch Tool: Remove NameSpace from generic types, making list types a lot more readable
* (***ADDB***) Patch Tool: Implement being able to null/delete field values (hidden by default)
* (***ADDB***) Patch Tool: Implement being able to create field values (hidden by default)
* (***ADDB***) Patch Tool: Add toggle to keep fields open after changing a value
* (***ADDB***) Patch Tool: Rewrite UI to be path based --> Allow patching struct types
* (***ADDB***) Patch Tool: Fix patching some Blueprints causing CTDs
* (***ADDB***) Patch Tool: Fix patching some other Blueprints causing CTDs
* (***ADDB***) Patch Tool: Fix adding new elements to Collections of references breaking things
* (***ADDB***) Add Slider to Enhanced Camera to (persistently) offset the Camera Elevation by a specified value

### ToyBox Rogue - Ver 1.7.8 built for Rogue Trader 1.3.0.57
* (***ADDB***) Fix somewhat critical error in PatchTool which would DeepCopy Blueprints, messing up cached references (noticeable e.g. when Proficiency Requirements aren't satisfied after patching something until the game is restarted once).
* (***ADDB***) No longer ignore delegates when Deep Copying => Fix e.g. Abilities disappearing from Weapons after patching them until restarting the game.
* (***ADDB***) Prevent possible issue with Patch Tool?.
* (***ADDB***) Fixed Patch Tool not being able to manually remove the last patch operation in the Patch Manager.
* (***ADDB***) BPId Cache now Caches Items, Weapons and Armors (mostly noticeable in that the BlueprintPicker in PatchTool now has those as categories).

### ToyBox Rogue - Ver 1.7.7 built for Rogue Trader 1.3.0.57
* (***Di-Crash***) Add "Skeleton replacer" to Party => Stats
  * This feature allows tweaking the characters experience in a way.
  * Using different sliders, you can e.g. modify your characters height and/or proportions, offsets etc.
  * It's a little more involved, but offers quite a bit of freedom.
* (***jonHinkerton***) Add Button (allows binding to hotkey) to open faction trade vendor window from anywhere.
* (***ADDB***) Add "Show hidden loot in Checklist" to the Loot Tab. The checklist doesn't show loot which wasn't seen yet.
* (***Di-Crash***) Minor UI adjustments in Party => Stats.
* (***ADDB***) Patch Tool fixes:
  * Fix Patch Tool for types implementing IList<T>
  * Fix Patch Tool possible stack overflow in DeepCopy

### ToyBox Rogue - Ver 1.7.6 built for Rogue Trader 1.2.1.26
* (***ADDB***) Fix Patch Tool not being able to modify top level primitives.
* (***ADDB***) Improve Patch Tool UI (now highlighting currently selected row).

### ToyBox Rogue - Ver 1.7.5 built for Rogue Trader 1.2.1.26
* (***ADDB***) Fixed major issue in the Patch Tool system (fields in a collection could cause the patch to fail with a System.ArgumentException).
* (***ADDB***) List elements now have their exact type shown.

### ToyBox Rogue - Ver 1.7.4 built for Rogue Trader 1.2.1.26
* (***ADDB***) Fix NRE in Patch Tool (Fix Deep Copy throwing when Object.GetHashCode throws).

### ToyBox Rogue - Ver 1.7.3 built for Rogue Trader 1.2.1.26
* (***ADDB***) Add LoadPreset BP Action for BlueprintAreaPresets.
* (***ADDB***) Patch Tool:
  * Creating a new Element or Component now automatically assigns the Owner Blueprint.
  * Fix null strings crashing UI.
  * Fix UI Clipboard Label inverted Logic.
* (***ADDB***) Prevent certain exceptions in Search 'n Pick with modded BPs

### ToyBox Rogue - Ver 1.7.1 built for Rogue Trader 1.2.1.26
* (***ADDB***) Various Patch Tool UI fixes

### ToyBox Rogue - Ver 1.7.0 built for Rogue Trader 1.2.1.26
* (***ADDB***) Finished Patch Tool:
  * Patch tool blueprint picker and blueprint references support.
  * Reworked UI some more
  * Allow filtering shown fields
  * Allow removing the last PatchOperation in a patch (to undo a change)
* (***ADDB***) Reimplemented Allow Equipment Change During Combat. That one was more complicated to fix than I expected...
* (***ADDB***) Hide Loot Coloring Options since we don't actually have a heuristic to determine how valuable an object is.

### ToyBox Rogue - Ver 1.6.12 built for Rogue Trader 1.2.1.19
* (***ADDB***) Rewrite the Psychic Phenomena customizer since it seems like it might've caused crashes for some people.
* (***ADDB***) Patch tool stuff:
  * UI improvement (spaces should now be more consistent)
  * Collection support (it is now possible to add and remove items to collections)
  * Flag enum support
  * Multiple tab support
  * UI to manage existing patches
  * Fix some patch tool bugs

### ToyBox Rogue - Ver 1.6.11 (DEBUG) built for Rogue Trader 1.2.1.19
* (***ADDB***) Initial Blueprint Patcher Impl.
* (***ADDB***) Reinstall on checksum failure now reinstalls current version.
* (***ADDB***) Fix very rare issue with Browser.

### ToyBox Rogue - Ver 1.6.10 built for Rogue Trader 1.2.1.19
* (***ADDB***) Added check for corrupted mod files.
* (***ADDB***) Added notice gui when the mod is opened for the first time.
* (***ADDB***) Changed auto-update to make it less error-prone.

### ToyBox Rogue - Ver 1.6.9 built for Rogue Trader 1.2.1.19
* (***ADDB***) Fixed an issue where game files included faulty elements, which could potentially affect some answers not being shown is Dialog Preview was enabled. (Nobody confirmed any missing answers but I'll rate this as critical anyways).

### ToyBox Rogue - Ver 1.6.8 built for Rogue Trader 1.2.1.17
* (***ADDB***) After getting another report about "A Card Inverted", it seems like Remote Companion Dialog had an issue about units who had yet to spawn, sometimes preventing dialog options to appear. This should be fixed now.
* (***ADDB***) Implement auto-update for incompatible outdated versions (enabled by default).
* (***ADDB***) Implement always auto-update (tries to keep you on the latest version) (disabled by default).

### ToyBox Rogue - Ver 1.6.7 built for Rogue Trader 1.2.1.17
* (***ADDB***) Recompile for new version.
* (***ADDB***) Change the mod display name if the mod is forcibly turned off.

### ToyBox Rogue - Ver 1.6.6 built for Rogue Trader 1.2.1.12
* (***ADDB***) Fixed dialog preview for ConditionHaveFullCargo and ContextConditionHasItem.

### ToyBox Rogue - Ver 1.6.5 built for Rogue Trader 1.2.1.12
* (***ADDB***) It seems that previous versions of ToyBox broke the "A Card Inverted" quest. It took me a while to figure out because nobody really reported the issue directly, but this should be fixed now.

### ToyBox Rogue - Ver 1.6.4 built for Rogue Trader 1.2.1.12
* (***ADDB***) Thanks to someone sending me a save; Actually fix the No Jealousy option for Kibella.

### ToyBox Rogue - Ver 1.6.3 built for Rogue Trader 1.2.1.12
* (***ADDB***) Tried to fix: No Jealousy option doesn't work for Kibella when *exactly* one other character is romanced.

### ToyBox Rogue - Ver 1.6.2 built for Rogue Trader 1.2.1.7
* (***ADDB***) Fix BPs not loading in various menus.
 
### ToyBox Rogue - Ver 1.6.1 built for Rogue Trader 1.2.1.7
* (***ADDB***) Fix max walk distance/Min sprint distance multipliers.

### ToyBox Rogue - Ver 1.6.0 built for Rogue Trader 1.2.1.7
* (***ADDB***) Fix for new version.
* (***ADDB***) Implement Ignore Career Prerequisites better.
* (***ADDB***) It is now possible to override origin for dialog purposes, making it possible to role play as a different (or multiple different) origins compared to what was chosen at character creation (Bag of Tricks => Dialog).
* (***ADDB***) Something something static Harmony Patch Analyzer => Fixes; Initiative Rolls Cheats never worked???
* (***ADDB***) Skip "Copying..." phase when no search query is used.
* (***ADDB***) Fix the issue that Party tab browsers were flickering with Show All activated.
* (***ADDB***) Something something Browser more resistent to malformed Blueprints?
* (***ADDB***) Optimize "Collating..." phase. A lot. Like, really a lot.
* (***ADDB***) Even more BP Loader optimizations. Ugh. (In relation to that added ToyBox => Settings => "Blueprint Loader Amount of Shards").
* (***ADDB***) Fixed blueprints sometimes loading twice in Search 'n Pick
* (***ADDB / Microsoftenator***) Optimized Blueprint Loading times even more by improving Owlcat ReflectionBasedSerializer. (Probably ~25% to 50% on top of the previous reduction).
* (***ADDB / Microsoftenator***) Fixed issue where the new BlueprintLoader could randomly blow up.
* (***ADDB***) Implemented partial loading. This means, if you aren't looking at Search 'n Pick, other tabs don't need to load every Blueprint. This massively reduces load times after the game was loaded the first time. (Certain tabs load more than 10 times faster).
* (***ADDB***) Threaded Blueprint Loading. When ToyBox needs to load blueprints it should now work faster. (Reduction of all Blueprint loading times of around ~25% to 50%).
* (***ADDB***) Added options to use BPIdCache and Automatically build said cache (by forcing a preload) in ToyBox => Settings.
* (***ADDB***) Added option to enable blueprint preloading in Settings.
* (***ADDB***) Added options to change Blueprint Loading thread amount and chunk size in ToyBox => Settings.

### ToyBox Rogue - Ver 1.5.21 built for Rogue Trader 1.2.0.30
* (***ADDB***) Fix Preview Dialog option disabling dialog hotkeys. (I did some refactoring for that method; if it somehow doesn't work anymore please report).
* (***ADDB***) Added option to customize Perils of the Warp under Bag of Tricks => Rogue Cheats => "Tweaks" => "Customize Psychic Phenomena/Perils of the Warp" (pretty buch at the bottom of Rogue Cheats) (***Experimental***; it should'nt break anything but I don't know if it will work as expected; Feedback would be appreciated).
  
### ToyBox Rogue - Ver 1.5.20 built for Rogue Trader 1.2.0.30
* (***ADDB***) Added Bag of Tricks => QoL => Skip Splash Screen (this is basically the mod I released a while ago built into ToyBox).
* (***ADDB***) Dice Rolls Changes (Advantage/Disadvantage now applies after never/atleast changes).
* (***ADDB***) When NeverRoll1 and 100 are both active, rolling a 20 and then a reroll in the 1 (effectively bypassing NeverRoll1) is now no longer possible.

### ToyBox Rogue - Ver 1.5.18 built for Rogue Trader 1.2.0.28
* (***ADDB***) Added options to start respec from before second archetype and before third archetype (Level up from 15, level up from 35).

### ToyBox Rogue - Ver 1.5.17 built for Rogue Trader 1.2.0.28
* (***ADDB***) Unlimited Stacking of Modifiers no longer applies to enemies.
* (***ADDB***) Added Level Up => Ignore Archetypes Prerequisites. It's buggy. It allows picking e.g. Warrior => Master Tactician. This does not allow picking 2 archetypes from the same level or skipping one.
* (***ADDB***) Renamed "Walk (no run) Range" to "Max walk distance". Also changed the implementation; it should now also work when trying to interact with something.
* (***ADDB***) Added Bag of Ticks => Other Multipliers => Min sprint distance.

### ToyBox Rogue - Ver 1.5.16 built for Rogue Trader 1.2.0.25
* (***ADDB***) Added Bag of Tricks => Other Multipliers => Walk (no run) Range; Adjusts how far of your character you can click and still cause your character to walk instead of run.
 
### ToyBox Rogue - Ver 1.5.15 built for Rogue Trader 1.2.0.25
* (***ADDB***) Release for new version.
* (***ADDB***) Add incompatibility checker! From now on ToyBox will send a web request to check whether the current mod version has known incompatibilities with the current game version. This is done for cases where the mod still loads after updates, but causes issues in the background (i.e. enemies only having 1 HP). If it detects incompatibilities it will stop loading.

### ToyBox Rogue - Ver 1.5.14 built for Rogue Trader 1.1.67
* (***ClaireDeVolta***) Add Russian Localization.
 
### ToyBox Rogue - Ver 1.5.13a built for Rogue Trader 1.1.67
* (***ADDB***) Added an option to disable Voice Over via Party => Stats.
* (***ADDB***) Improve Party GUI tabs sometimes not clickeable (especially in Nearby configuration).
* (***ADDB***) Support adding new Blueprints even after ToyBox finished loading.

### ToyBox Rogue - Ver 1.5.12 built for Rogue Trader 1.1.67
* (***ADDB***) Readded ArcaneTrixter's loading with Blueprint Errors (Why was it ever removed? Who knows.).
* (***ADDB***) Fixed mod for new game version.

### ToyBox Rogue - Ver 1.5.11 built for Rogue Trader 1.1.52
* (***ADDB***) It's now possible to change the Ranks of Stat Advancements; meaning you can now modify your character creation Stats by using Party => Features.

### ToyBox Rogue - Ver 1.5.10d built for Rogue Trader 1.1.28
* (***ADDB***) Added Size Change to Party => Stats (this allows changing grid size of companions; < Large = 1x1; Large = 2x2; Huge = 3x3; Gargantum = 4x4). After saving + reloading the Character Model size will change automatically depending on the new size.
* (***ADDB***) Fixes for new version (mostly fixing respec).
* (***ADDB***) Added improved glyph support detection. If you're symbols used to be nice but are now weird then please report that!
* (***ADDB***) Reworked Ascii Glyphs (for systems where default glyphs aren't supported).
* (***ADDB***) Ported to SDK style project; Code Cleanup; etc. All in all this should not influence usage experience but should make developing and building for other people easier.

### ToyBox Rogue - Ver 1.5.10a built for Rogue Trader 1.0.102
* (***ADDB***) Removed experimental invisibility fix because it didn't work?
* (***ADDB***) Removed some stuff related to Outfits which wasn't really finished.
* (***ADDB***) Search 'n Pick now allows colonizing planets (this is pretty experimental; feel free to provide feedback). **You need to be in the respective Star System on the Star System Map to Colonize a planet**.

### ToyBox Rogue - Ver 1.5.10 built for Rogue Trader 1.0.98
* (***ADDB***) One of my previous changes broke Visual size multiplier; fixed that.
* (***ADDB***) (Maybe) readded changing Ranks of features which support that.
* (***Deltharis***) Reversing Advantage/Disadvantage for RT.
* (***Deltharis***) Added ship options for roll cheats.
* (***Deltharis***) Modified the infinite action stuff. An option to allow multiple attacks should now exist.
* (***ADDB***) Fix Achievements tab?
* (***ADDB***) Addressed a caching issue which made Achievements tab behave weirdly when loading another save.
* (***ADDB***) Fix BlueprintVoiceEditor crashing mod when editing Unit without an existing voice.
* (***ADDB***) Fixed Remote Companion Dialog somehow causing the game to assume that a companion was turned into an ExCompanion.
* (***ADDB***) Maybe fix units teleporting during dialog?
* (***ADDB***) Fix Show Interestingness Coefficient feature sometimes crashing the mod.
* (***ADDB***) It is now possible to use the Party => Stats window to let AI take control of Companions during fights.
* (***ADDB***) To prevent collisions this update introduced some changes which will reset existing VisualSizeMultiplier options. Until now those have been based on Character Name. They are now based on Character Unique Id.
* (***ADDB***) Added experimental fix for recruited characters being invisible when changing Areas. **You need to manually activate this with the toggle located in the Party Tab.**
* (***ADDB***) Development mode now allows cheat-only commands.
* (***ADDB***) Fixed some recruited units being controlled by AI instead of the player.
* (***ADDB***) Probably finally fixed Highlight Hidden Objects...
* (***ADDB***) Fix (keep) highlighting wrong objects.
* (***ADDB***) Maybe fix Remote Companion Dialog including Companions before recruiting them.
* (***ADDB***) Readd unstart Etude.
* (***ADDB***) Made Achievement Enabler opt-out by default. (If you are updating the mod then this changes nothing for you).
* (***ADDB***) Remove more log spam.
* (***ADDB***) Fixed broken Custom Portrait Editor.
* (***ADDB***) Fixed some stuff staying highlighted when activating highlight hidden objects.
* (***ADDB***) Infinite Actions now no longer works for enemies.
* (***ADDB***) Added new option to really don't use AP (even for attacks and stuff).
* (***ADDB***) Fixed Search 'n Pick gets stuck on collation in Progression Category.
* (***ADDB***) Added option to pick character filter in Search 'n Pick window.
* (***ADDB***) Did some work at Camera Tweaks in Enhanced UI; soem stuff works now; some not.
* (***ADDB***) Added option to change/freeze Veil Thickness.
* (***ADDB***) Maybe Removed Buff Multiplier error.

### ToyBox Rogue - Ver 1.5.9 built for Rogue Trader 1.0.68
* (***ADDB***) Fixed Remote Companion Dialog not showing dialog for... remote companions.
* (***ADDB***) Fixed respecced from 0 for Cassia.
* (***ADDB***) Added cheat to disable psychic phenomena.
* (***ADDB***) Added option to dump/extract built-in portraits.
* (***ADDB***) Fix Jealousy Begone (someone reached the part of the game where the jealous dialog can be triggered and noticed it still triggered; with that save I was able to fix it).
* (***ADDB***) Fix Highlight Objects not revealing everything when the corresponding options are enaabled.
* (***ADDB***) Add Voice to StatEditor.
* (***ADDB***) Leveling up respecced from 0 companions now displays the picked/unpicked feats correctly.
* (***ADDB***) Maybe fix some broken dice tweaks that broke while trying to fix some broken dice tweaks?
* (***ADDB***) I accidentally broke Search 'n Pick in one of the last patches I think.
* (***ADDB***) Add QoL option to disable end turn keybind.
* (***ADDB***) KillAll could fail in some fights which crashed the mod (Invalid Cast Exception); that's fixed.
* (***ADDB***) Since someonee requested it; changed PCMale and PCFemale overrides (Love is Free) to now also work for stuff that isn't explicitly a romance dialog (e.g. during private companion dialogs).
* (***ADDB***) Disabled Expand Answers For Conditional Responses because it was actually broken and I don't have time to look at that whole system.
* (***ADDB***) Added workaround for people who use Ignore Talent Perquisite in Character Creation.
* (***ADDB***) Maybe fix some broken dice tweaks?
* (***ADDB***) Added Show Risky Toggles option which hides a Show All Dialog Answers (Ignore Everything) options.
* (***ADDB***) Removed log spam because of missing Etude Comment Translation
* (***ADDB***) The Level Up preview no longer displays wrong numbers when doing a level up.
* (***ADDB***) Rewrote object highlight system because people don't turn it off before combat.
* (***ADDB***) Experimental Fix for issue where leaving a unit from another region selected in Search 'n Pick would crash the mod because that unit was already disposed.
* (***ADDB***) Fix Stats Editor for Abelard (and any other companion with missing base soul marks).
### ToyBox Rogue - Ver 1.5.8a built for Rogue Trader 1.0.62
* (***ADDB***) Allow Respec From Zero for Companions and RT. See Level Up Category.
* (***ADDB***) Fixed weird behaviour when changing stats using the Textfield.
* (***ADDB***) Fixed Search 'n Pick - missing key update if collation happens too fast
* (***ADDB***) Remove ~250 unimplemented settings (and UI Labels/Toggles in relation to them)
* (***ADDB***) Maybe fix experience multiplier
* (***ADDB***) Maybe fix BuffDuration multiplier
* (***ADDB***) Remove Continue Audio on Lost Focus since the game natively supports this
* (***ADDB***) Fix Soul Mark Editor
* (***ADDB***) Fix some other stuff like Navigator Resources and Respec
* (***ADDB***) Maybe Re-Add Remote Dialog options (buggy; report if you encounter anything!)
* (***ADDB***) Maybe Re-Add Bi + Poly Romance options (buddy; report if you encounter anything!)
### ToyBox Wrath - Ver 1.5.8b (built for 2.2.0as)
* (***ADDB***) Ride everything now really allows riding everything. Looks ridiculous but still.
* (***ADDB***) Fixed weird behaviour when changing stats using the Textfield.
* (***ADDB***) Prevent mod from being unable to load when localization files are missing.
* (***ADDB***) Improved detection and added auto-deletion of concurrently installed outdated ToyBox version.
* (***ifarmpandas***) Added ActivatableAbilities to "Abilities" button in party editor. 
* (***ADDB***) Recompile for new version.
* (***ADDB***) Fixed some whoopsies (missing Localization files in Release; Wrong Repository Branch in Info file etc.).
### ToyBox Rogue - Ver 1.5.7 (built for 0.2.1ah)
* (***ADDB***) Added all localization keys to allow full localization.
### ToyBox Wrath - Ver 1.5.7 (built for 2.1.5r)
* (***ADDB***) Added all localization keys to allow full localization.
* (***Hinkiii***) Made descriptor size change persist by adding per-save-setting for it.
* (***ADDB***) Armies -> Recruitment Editor now changes Growth instead of available units.
* (***ifarmpandas***) Add toggle for instant cooldown on global crusade spells.
### ToyBox Rogue - Ver 1.5.6  (built for 0.2.1ah)
* (***ADDB***) Added Kill Button to Party Editor.
* (***ADDB***) It is now possible to choose Build-In Portraits with the Portrait Picker.
* (***ADDB***) Portrait Picker is now implemented as a Browser to save RAM; portraits are now unloaded when changing away from the Stats tab.
* (***ADDB***) Fixed Search 'n Pick Category Switching not doing anything when a search query is already entered.
* (***ADDB***) Search 'n Pick Collation Categories are now sorted by the number of entries (again).
* (***ADDB***) Fixed changing stats not persisting through save+load.
* (***ADDB***) Collation Category Search now works.
* (***ADDB***) Added a toggle to either sort collation categories by name or by amount of entries.
### ToyBox Wrath - Ver 1.5.6 (built for 2.1.4w)
* (***ADDB***) Search 'n Pick changes related to Parameterized Features and Feature Selections (ported Party Editor GUI to Search 'n Pick).
* (***ADDB***) Override Ability Points can now finally correctly decide between Mercenary and Player character.
* (***ADDB***) Added Kill Button to Party Editor.
* (***ADDB***) It is now possible to choose Build-In Portraits with the Portrait Picker.
* (***ADDB***) Portrait Picker is now implemented as a Browser to save RAM; portraits are now unloaded when changing away from the Stats tab.
* (***ADDB***) Fixed Search 'n Pick Category Switching not doing anything when a search query is already entered.
* (***ADDB***) Adjusted Search 'n Pick Parameterized Blueprints Layout.
* (***ADDB***) Search 'n Pick Collation Categories are now sorted by the number of entries (again).
* (***ADDB***) Search 'n Pick is now no longer stuck at Collating... when using Path of Rage.
* (***ADDB***) Search 'n Pick is now no longer stuck at Collating... in some cases. If you still encounter this bug please report it on Discord.
* (***ADDB***) Fixed enhanced save/load NullError in MainMenu.
* (***ADDB***) Collation Category Search now works.
* (***ADDB***) Added a toggle to either sort collation categories by name or by amount of entries.
### ToyBox Rogue - Ver 1.5.5a
* (***ADDB***) Made more Buffs visible in the exclusion editor.
* (***ADDB***) Made Spaceships renamable.
* (***ADDB***) Fixed Stats Editor (stats not shown correctly and modifying was weird).
### ToyBox Wrath - Ver 1.5.5a
* (***ADDB***) updated game version 2.1.4w
* (***ADDB***) Achievements unlocking stuff
* (***ADDB***) Made more Buffs visible in the exclusion editor.
* (***ADDB***) (Hopefuly) removed NullReferenceException in log for levelup stuff.
* (***ADDB***) Equipment No Weight will now be applied when loading a save
* (***ADDB***) Fix Equipment load being multiplied when entering a new area
* (***ADDB***) Maybe fix stuck at collation... (probably not)
 ## ToyBox Rogue - Ver 1.5.4c
 * Port for prelease versions of War Hammer 40000: Rogue Trader
 * This is a work in progress. 
 * Please enjoy the parts of the mod that do work (which is more than one might expect)
 * Please be patient as I bring up more of the mod over time
 * (***Narria***) Fixed crasher that made saves disappear if you use custom portraits
 * (***Narria***) Added a toggle at the top of Bag of Tricks to enable ToyBox bug fixes like the one above
 * (***Narria***) Got character rename working in the party editor
 * (***Narria***) Add/Remove/Recruit/Uncrecruit now work
 * (***Narria***) You can now edit abilities in the party editor
 * (***Narria***) You can now edit your Starship in the party editor
 * (***Narria***) Got some basic level up optiosn working for ignoring various Talent restructions (level, stat, other talent)
 * (***Narria***) **Got this up on Beta 0.2.1y including fixing the dialog bug**
 * (***Narria***) show a little more info in dialog preview
 * (***Narria***) basic dialog browser that lets you look through the dialog tree
 * (***Narria***) dialog preview now shows conditions for answers too
 * (***Narria***) Made a GUI for the portrait picker
 * (***ADDB***) Dice cheats port
 * (***ADDB***) Added Navigator Resource Editor
 * (***ADDB***) Added Scrap Resource Editor
 * (***ADDB***) Added InGame Portrait Changer
 * (***ADDB***) Added Faction Reputation Editor
 * (***ADDB***) Fixed QuestEditor Out of Bounds error
 * (***ADDB***) Added Toggle to disable random warp encounter
 * (***ADDB***) Reworked Search and Pick
 * (***ADDB***) Fixed EnchantmentEditor paging selection add stuff
 * (***ADDB***) Fixed EnchantmentEditor adding/removing not working
 * (***ADDB***) Profit Factor Editor
 * (***ADDB***) WIP Added Colony Tab
    * Add/Remove a specified amount from Colony Resources (like Adamantium)
    * For each colony:
        * Finish ongoing Projects (untested)
        * Modify Colony Stats (like Security)
        * Add/Remove traits to/from a colony
### ToyBox Wrath - Ver 1.5.4c
* (***Narria***) Some Etude changes
* (***Narria***) beginnings of a dialog browser
* (***Narria***) dialog preview now shows conditions for answers too
* (***Narria***) Made a GUI for the portrait picker
* (***BuckAMayzing***) Gestalt Companion fix
* (***BuckAMayzing***) Mercenary Gestalt fix
* (***ADDB***) Dice cheats small changes
* (***ADDB***) Added replenish recruits button
* (***ADDB***) Fixed finish Settlement Building Button
* (***ADDB***) Added Sliders to modify the buff length needed for enduring spells to take effect
* (***ADDB***) Adjusted the logic of Recruit Multiplier 
* (***ADDB***) Add new Bindable Action Buttons for Loot Revealers
* (***ADDB***) Prevent Mod from overriding Build Points when not changed in the settings
* (***ADDB***) Added toggle to disable traps
* (***ADDB***) Small ToyBox Swarm GUI fix
* (***ADDB***) Enchantment Tab Improvement
  * Added paging to Inventory search for Improved Performance
  * Improved Inventory Search Keys
  * Exchanged old Enchant Browser for new Browser
* (***ADDB*** and ***BuckAMayzing***) Changes to BuffExclusion behaviour
  * Added ~100 Buffs to the default exclusions (every hidden buff that has Cooldown in its name)
  * Separated buffs excluded by default and buffs excluded by the user into different categories
* (***ADDB***) Added Ingame Portrait Changer
* (***ADDB***) Reworked Search and Pick
* (***ADDB***) Fixed EnchantmentEditor paging selection add stuff
### Ver 1.5.3 Wrath - Sh0dan Unified Edition
* (***Narria***) Massive internal rework to accomodate both Wrath and Rogue Trader (codename: Shodan)
    * Changed mod ID and title name in Mod Manager to make this clear.
    * Mod will appear a new folder, please disable old ToyBox once you are happy with this version
    * **Your old ToyBox settings should migrate automatically**
    * Please report any issues you encounter
* (***Narria***) **Fixed nastry regression that broke gestalt level ups. Things should be back to ToyBox 1.5.1 goodness
  **
* (***Narria***) Fixed issue of game double calling SelectClass.Apply leading to multiclass levels being added more than
  once during character creation **Please test out and report any issues you find in * (***Narria***) **Enhanced UI**
  Added buttons to maximize mod window size and also show it when you get get the UI warning for small mod windows
* (***Narria***) Fixed crasher bug with kill all button (most apparent when you use it from ToyBox UI)
* (***Narria***) Fixed issue where adding spells from all spellbooks and other cases wasn't working
* (***Narria***) Added Saves tab where you can currently just view saves. Look for more in the future
* (***Narria***) Added Crusade Events to Search 'n Pick
* (***Narria***) **Fixed bug where loot slot filtering was being applied to things outside of inventory**
* (***Narria***) Fixed crasher when you ignore equipment restrictions
* (***Narria***) Fixed bug in Party Editor where Adjust Level Based On Experience modified your mythic experience and
  not your character experience
* (***ADDB***) Added Achievements Unlocker.
* (***ADDB***) Made GameID editable.
* (***BuckAMayzing***) Fixed issue with Bulk Sell unintentionally selling items that were still equipped on characters.
* (***BuckAMayzing***) Fixed infiinte recursion bug that broke loading from saves and movement in certain cases
* (***icls1337***) Localization for Mandarin

### Ver 1.5.2

* (***Narria***) **UI Reorg** Moved UI Enhancements into new top level **Enhanced UI** tab and the Loot tab is now just
  for loot related stuff
* (***Narria***) Quality of Life: **Click On Equip Slots To Filter Inventory** this lets you filter the inventory to
  just the items that can be equipped by the slot you click on.
    * **Click On Equip Slots** will mark items that have modifier conflicts with a yellow background
* (***Narria***) **Ignore Forbidden Archetypes now also lets you choose ones such as Griffonheart in the creation and
  level up screen**
* (***Narria***) **Fixed crasher when multiclass is turned in and doing class selection during char creation**
* (***Narria***) Improved Interesting NPC calaculations
* (***Narria***) Added Dialog Inspection to InterestingNPCs list so now you can inspect both the Unit and its Dialog
* (***Narria***) Improved the UI for showing data about interesting NPCS so now the highlight will disappear when
  conditions are not met (this is not perfect but will improve over time)
    * Entries for the same condition are merged when they occur for multiple sources
    * Fixed issue for Interesting NPCs show all where it was showing other copies of the NPCs that were not really in
      the area at the current time.
    * Added toggle under Show All to show the other versions of NPCs
* (***Narria***) **Added Enhanced Load/Save Window that lets you search for your saves in the main menu and in game**
* (***Narria***) Overtips showing interesting NPCs now update immediately when their state changes (like after giving
  all your elven pages to the storyteller)
* (***Narria***) **Murder Hobo** and **Kill All** now work in Tactical Combat cuz why not?
* (***BuckAMayzing***) **More Bulk Sell** - integrated the More Bulk Sell mod into ToyBox (and fixed outstanding
  issues), as it appears to have been abandoned. Credit to zesen for the original version of the mod.
* (***Narria***) Changed logic for creation points to enforce game point minimums and added a toggle to let you ignore
  this
* (***Narria***) Fixed bug where mass loot would not come up in situations with no ground loot
* (***Narria***) Fixed bug where NPC portraits were missing if you had **Expand Dialog To Include Remote Companions **
  but not **Include Former Companions**
* (***Narria***) Fixed bug with missing NPC dialog
* (***Narria***) **Fixed bug with Expanded Dialog where it didn't allow you to finish some dialogs**
* (***Narria***) Fixed crasher with add all Mercenaries in Mercenaries editor
* (***Narria***) Cleaned up UI of Mercenaries Editor
* (***Narria***) Fixed bug where Highlight Learnable scrolls highlight was not showing when you scroll the inventory
  list
* (***Narria***) When you use **Expanded Answers For Conditional Responses** it will properly check to see if the answer
  has been seen before
* (***Narria***) **Level Up & Multiclass**
    * Reorganzed tab to move the settings closer to the top
    * Added shortcut button to **Maximize Mythic Flexibility**
* (***Narria***) **Option to Keep Following with the camera when you hold down the Camera Follow Key**
* (***ADDB***) Initial support for localization
* (***BuckAMayzing***) Patched an issue that could cause a crash if a shared string was referenced incorrectly in other
  mods.

### Ver 1.5.1

* (***Narria***) **Quality of Life: Enhanced Map**:
    * You can enable zooming of the Local Map that you see in Cities, Dungeons and other Encounter spots.
    * Zooming will resize various points of interest so you can separate ones that are stacked as you zoom more
    * Made picture frame get thinner so it doesn't block your view
    * Clicking and right clicking on the map also repositions the frame or places the movement marker correctly
    * Using direction keys on the map will move in map coordinates not world coordinates, which is what one would expect
    * Added map scroll multiplier when zoomable map is enabled
* (***Narria***) Quality of Life: Option to mark NPCs with interesting dialog/quests on the map
    * Also marks interesting NPCs on the main screen by coloring their name
* (***Narria***) Added Interesting NPC list to the Quest Editor tab
* (***Narria***) **Quality of Life**: ToyBox Archeology Corps has labeled your puzzle pieces for you to make
  identification easier.
    * Added puzzle piece tags to the puzzle piece to identify the puzzle and the 2 symbols as a pair of numbers formated
      like this **[Puzzle Piece: Purple2x3]**. This should make it easier to identify and track the pieces in your
      inventory.
* (***Narria***) Fixed regression that made it impossible to use the spellbook merge feature
* (***Narria***) Fixed regression in character name editing
* (***Narria***) Made Selection Level a little more clear in FeatureSelection detail lists
* (***Narria***) Further performance improvements to Party Editor search while you type
* (***Narria***) You can now inspect the selected character list in Party Editor and the Quest list in Quest Editor
* (***Narria***) Improved Inspector searching by using a background thread and made it a little prettier
* (***Narria***) Inspecter searches now works with terms (across parents) so if you specify 'Foo Bar' it will find nodes
  that have foo and bar somewhere across the node and its parents in the outline. This is helpful for to pull out parts
  of nodes at different levels for example in Quest Editor if you inspect all quests and search for 'Cloud Objective' it
  will show the objective property for all quests that contain the name Cloud
* (***Narria***) Implemented workaround for Pet Naming bug that comes up if you set default gestalt options. This will
  prevent you from being able to gestalt the pet when you choose its name and first level. You can however take one
  additional level in the secondary class and then afterwards mark that class as gestalt and set the multiclass flag and
  from thereafter it will function just as if you created it as gestalt.
* (***Narria***) Inspector: brought back the Refresh Button
* (***ADDB***) Added Button to remove all existing Swarm That Walks clones.
* (***ADDB***) Fixed Bug introduced in a Preview that made every loot marker appear automatically.
* (***BuckAMayzing***) Added an "Unlearned Scrolls" category in Enhanced Inventory.

### Ver 1.5.0

* (***Narria***) Inventory Enhancements
    * Brought in some bits of ***Xenofell's*** lovely **Enhanced Inventory** to give a unified experience with Loot
      Rarity and to revive the mod which needed some love
    * Added the ability to sort items in inventory and vendors by rarity
    * Ability to choose which sort categories appear in the dropdown
    * Much more useful **SearchFilter Categories** including ones from Enhanced Inventory
    * **Enhanced Spellbook** - gives you search, filtering and more
    * Fixed compatibility issue with BubbleBuffs
    * Fixed issue with broken sorters when Enhanced Inventory is turned off
    * Added item counts it the inventory screen and spell counts to the spellbook when enhanced versions are turned on
    * Inventory - added toggle to let you keep the search active when you dismiss the search bar
    * Fixed long standing bug where Showing the Mass Loot Window with ToyBox triggered a bug in the game that would
      cause item loss when interacting with the Player Chest
    * Added bindable button to show the Shared Party Chest anywhere you want
* (***Narria***) Added annoation in bio for ToyBox generated alignment shifts
* (***Narria***) Fixed various crashes that would occur if you brought up the mod in different tabs while launching the
  game and loading into a save
* (***Narria***) DataViewer views now filter out properties with empty collections
* (***Narria***) Quest Editor option to inspect quests and quest objectives with DataViewer
* (***Narria***) Added Dice Roll overrides for Skill checks only (thanks AlterAsc) and cleaned up the options a bit to
  make them more clear
* (***Narria***) Search 'n Pick now displays localized names (if available) and allows you to search them
* (***Narria***) Search 'n Pick: Added counts to the collation categories
* (***Narria***) Search 'n Pick: Fixed various duplicate value issues when using sub-categories
* (***Narria***) Search 'n Pick: You can now add and remove Crusade Global Magic Spells
* (***Narria***) Added tweak in Loot Tab to allow you to loot locked items
* (***Narria***) Added search to inspectors (Data Viewer)
* (***Narria***) Implemented FeatureSelection and ParameterizedFeature for the new Browser, which means you can now add
  and remove a lot more things like Racial Herritage, Weapon Focus and Oracle Mystery Selections.
* (***Narria***) New spiffy UI for editing parameterized feats and feature selections
* (***Narria***) Fixed various issues with feature selection and parameterized features as well
* (***Narria***) Fixed some Helper functions.
* (***Narria***) Added ability to Inspect units in Party Editor (Data Viewer style).
* (***Narria***) Cleaned up layout of Party Editor for narrow and medium widths.
* (***Narria***) Improved UI for Keybindings by allowing you to Clear a Key Binding and Remove Conflicts
* (***Narria***) Added marking of search results in Party Editor blueprint views
* (***Narria***) Added more explainer text to dialog options
* (***Narria***) **Fixed bug where certain buff durations like Smite Evil were getting set to zero duration**
* (***Narria***) Added option to output ToyBox commands with keyoard shortcuts to the in game combat log
* (***ADDB***) Made search run async in Party Editor lists which makes search UI much smoother
* (***ADDB***) Added All Spells tab to the Party -> Spells Menu.
* (***ADDB***) Port old Party Editor Browsers (Features, Buffs, Abilities, Spells) to the new Browser UI.
* (***ADDB***) Changed Browser to improve performance.
* (***ADDB***) Fixed belt consumable feature.
* (***ADDB***) Fixed visual size scaling breaking when using any sort of polymorph.
* (***ADDB***) Allow Achievements now no longer wrongly awards achievements (achievements locked behind difficulty or
  main campaign or platform).
* (***ADDB***) Reroll Perception button now also rerolls perception on the global map.
* (***ADDB***) Fixed FogOfWar Multiplier resetting when switching maps or loading.
* (***ADDB***) Added option to increase Swarm Power in Party Editor -> Stats.
* (***ADDB***) Fix Murder Hobo for Leaper's Smile swarms.
* (***ADDB*** & ***Narria***) Added a new feature to affect Crusade Mercenaries and Kingdom Recruits.
    * Added Button to add all units in your current armies to your Mercenary pool if they are not recruitable.
    * Added Bindable Button to reroll all Mercenary units (ignoring leftover rerolls and locked slots).
    * Added a ValueAdjustor where you can change the amount of Mercenary Slots.
    * (Experimental) Added a toggle to automatically add new Units in friendly armies to the Mercenary pool if not
      recruitable.
    * Added a list showing all ArmyUnits, a toggle to add/remove them from the Mercenary and Recruitment Pools, a label
      indicating which pool(s) they are in and a slider to change their Pool Weight (affecting reroll chances for
      Mercenary).

### Ver 1.4.25

* (***CascadingDragon***) and (***ADDB***) Update for game version 2.1.2d.
    * Fixed? optional trait selection skip and removed the one where no traits left (since official game introduced that
      feature).
    * Temporarily removed the refill belt consumable feature since it's weird.
* (***ADDB***) Fixed Search 'n Pick crashing when using search in Main Menu.
* (***ADDB***) Added Visual Character Size Multiplier.

### Ver 1.4.24

* (***Narria***) Loot coloring improvents
    * Added rarity tags when color loot items is active
    * Added new alternative to just color the rarity tags and show titles in black text
    * Fixed rating for necklaces, rings and cloaks
        * This uncovered a need for an additional loot level so I added a new level called Primal which is equal to the
          old Godly and then increased the item rating required for godly to represent truely insane items like the +8
          belt of physical perfection which gives +8 to 3 stats which calculates out to a rating of 240
        * Recolored loot tiers and made them more readable
        * Here are the item rating to rarity tiers and new color asignments.
            * 200+ Godly - Red
            * 115+ Primal - Cyan
            * 80+ Mythic - Pink
            * 50+ Legendary - Orange
            * 30+ Epic - Purple
            * 20+ Rare - Blue
            * 10+ Uncommon - Green
        * You can think of a normal +1 weapon or armor being worth 10 rating points
        * Note: You can now see item ratings in the Enchantment tab.
* (***Narria***) Search 'n Pick Improvements
    * DataViewer - you can now peek into the details of blueprints with a disclosure triangle by the blueprint class
    * Added subcategories for Mythic, Arcane, Divine, etc for the Classes category
    * Added subcategories for conditions for quest objectives, dialogs, cues, answers
    * Added option to display elements (including conditions)
* (***Narria***) Enchantment Editor improvements
    * Added **All** option to selecting item types
    * Now show item rating (blueprint rating) and rating of enchantments
    * Sort items by rating
    * Added toggle to show ratings in list of items
    * Improved grading of enchantments so that ones that have 0 cost (which I think is a bug) count as common (rating 5)
    * Fixed bug where weapon type selection would be lost when you selected a weapon other than the first one in the
      list and then closed and reopened the mod window
* (***Narria***) Added temporary AI category to Party view. Right now you can see what AI actions/considerations are
  active on a units brain. This is the beginning of an improved AI/Gambits feature which will be in its own top level
  tab
* (***Narria***) Added Brains, AIActions and Considerations to Search 'n Pick
* (***Narria***) Fixed crasher during character creation on the loot screen
* (***Narria***) Fixed issue where the arrow key Y scrolling becomes inverted when tilt the camera higher than like 45
  or 60 degrees
* (***ADDB***) (Experimental) Added a feature that allows hiding map loot pins on the map if the contained loot doesn't
  reach at least a selected rarity.
* (***ADDB***) Added Kill on Engage toggle (Which kills a unit as soon as it joins a fight against Character).
* (***ADDB***) Added Fog of War Radius multiplier.
* (***ADDB***) Added toggle to continue playing music on lost focus.
* (***ADDB***) Changed ValueAdjuster UI so that its elements don't clip into each other anymore.
* (***BuckAMayzing***) Prevented resurrected companions and summoned creatures from being unable to act when buff
  duration multiplier was set to a very high number
* (***CascadingDragon***) Moved "Disallow Companions" back to Dialog section
* (***CascadingDragon***) Added options to shift alignment numerically

### Ver 1.4.23

* (***Narria***) Party Editor is faster for browsing existing features/spells/etc - Blueprints don't load until you
  select Show All
* (***Narria***) Deferred Blueprint loading for Armies as well
* (***Narria***) Fixed issue where **Expand Answers For Conditional Responses** did not work for cases where there was a
  default outcome. Now when you meet Cial in ch3, Liches can choose the non Lichy response.
* (***Narria***) If you gestalt a mythic class it will no longer appear as your main mythic path
* (***Narria***) Army Editor now lets you edit current mana for a leader
* (***Narria***) Party Editor: Fixed crasher in changing characters after selecting other spellbook
* (***Narria***) Enchantment: Fixed issue where the wrong enchantment would be added if you selected weapon enchantments
* (***Narria***) Fixed bug where enable achievements with mod active was not working for all achievements or DLC
* (***Narria***) Added KingdomBuffs to Search 'n Pick with the ability to add and remove them
* (***BuckAMayzing***) The "Fix Alignment" option was causing alignments to not be updated. This is now resolved.
* (***BuckAMayzing***) Fixed issue with buff multiplier exclusions introduced in Version 1.4.22
* (***dark0dave***) Support on linux for standard ASCI based glyphs for checkboxes, toggles, etc
* (***ArcaneTrixter***) Fix buff duration overflow issue.
* (***ArcaneTrixter***) Fix bugs reported for merged spellbooks.
* (***ArcaneTrixter***) Fix Ignore Attribute Cap.
* (***ArcaneTrixter***) Enhancement for Ignore Alignment Requirements to enable divine casters to ignore deity
  alignments. Looking at you, Camellia!
* (***ArcaneTrixter***) Adding cheating option to ignore anything at all that would prevent you from using an ability.
* (***gespenstgaming***) Increased the creation ability point cap to 600.
* (***ADDB***) Added field for army general experience.
* (***ADDB***) Fixed Preview Event Results and made Ignore Event Solution Restrictions independent from Preview Flags.
  Added toggle to disable showing restrictions.
* (***ADDB***) Added experience multipliers for different experience sources.
* (***ADDB***) Made Individual Class and Mythic Experience editable in Party -> Classes tab.
* (***ADDB***) Fixed a bug where activation Decree Preview would still show when opening an Event Window after opening a
  Decree.

### Ver 1.4.22

* Updated for Last Sarkorians DLC - Game Version 2.1.0w+
* (***ArcaneTrixter***) Fixed actions bars patches being broken by game update.
* (***BuckAMayzing***) Made buff exclusion search case insensitive

### Ver 1.4.21

* (***mcb***) spell selection on levelup no longer prompts you to choose a spell if all spells of that level are known
* (***mcb***) Free Metamagic now no longer increases casting time of spontaneous casters when casting spells with
  metamagics applied to them
* (***ArcaneTrixter***) Fixed etude null ref for Woljif Romance and other mods that introduce etudes without all
  expected fields.
* (***ArcaneTrixter***) Cleaned up logic for infinite item use, should stop belt items from being eaten.
* (***ArcaneTrixter***) Added option to "Enable Loading with Blueprint Errors" to enable loading modded saves and
  stripping added BPs back out of saves. This comes with many warnings, but could be a better alternative than
  restarting a game.
* (***ArcaneTrixter***) Fixes for RemoveBuffs to not remove things it shouldn't
* (***ArcaneTrixter***) New option for Mass Loot to not steal from living NPCs, and a fix for crashing toybox when there
  was no loot for the area loot button.
* (***ArcaneTrixter***) New option for loot coloring to set minimum rarity for loot coloration/highlighting.
* (***ArcaneTrixter***) Fix for error in speed patch throwing exception on missing unit data in guard clause.

### Ver 1.4.20

* (***AeonBlack***) Fix Multiclass/Gestalt on DLC Player/Mercenary Respec. (Note: Still broken on Mercenary Recruit,
  Workaround: Hire and then Respec through Party Editor.)
* (***ArcaneTrixter***) Updated default value of kineticist burn reduction. It's applying 0 unless modified, but it
  should reset to no-impact as default behavior.
* (***ArcaneTrixter***) Split spellslot multipliers for prepared vs spontaneous casters.
* (***ArcaneTrixter***) Fix uncapped caster levels mythic levels.
* (***ArcaneTrixter***) Fixed "Open Area Exit Loot Window" button.
* (***ArcaneTrixter***) Fixes for game version 2.0.6 - fix Search & Pick, Rest Selected, Make All Features Optional

### Ver 1.4.19

***Important**: *Make sure you are on the latest version of the game 2.0.4j or newer*

* (***ArcaneTrixter***) Ignore Class Restrictions now works for mythic classes as well, regardless of quest and etude
  states.
* (***ArcaneTrixter***) Adding spellbooks should now add the correct spellbook type rather than the base class.
* (***ArcaneTrixter***) Fix half casters having incorrect caster level with Remove Level 20 Caster Level Cap
* (***Azdie***) Fixed the spacing on dialog previews, newline replaces with vertical tab.
* (***Azdie***) Fixed dialog preview option also disabling answers' restrictions.

### Ver 1.4.18

* (***BuckAMayzing***) Fixed a bug where a couple of army debuffs (Nauseated, Stinking Cloud) were incorrectly being
  multiplied by the buff duration multiplier.
* (***BuckAMayzing***) Fixed a bug which caused Vertical regions to crash the UI.
* (***BuckAMayzing***) Added configurability for buffs to exclude from buff duration multiplier in Bag of Tricks.

### Ver 1.4.17 (DLC 3 release 1.4.2a)

* Support for Beta 1.4.2a

### Ver 1.4.16 (DLC 2 release 1.3.0k)

* DLC 2 Compatibility
    * (***Vermie***) Added button to reveal DLC portal loot

### Ver 1.4.15 (DLC release 1.2.0.aa)

* DLC Compatibility fixes
    * Fixed crash in achivement blocker disable that probably borked a lot of things

### Ver 1.4.14 (beta 1.2.0.h)

* **Beta Compatibility** now works with Beta 1.2.0h
* **Bag of Tricks**
    * Added ability to show, clear and disable corruption
    * (***KnightOfSeiros***) Added a deraknis-begone option to replace all derakni models, so as deskari-begone
    * **Dialog**
        * Fixed issue that caused you to be unable to finish dialog with Nenio in chapter 2 and 5
* **LevelUp**
    * **Split Class and Feat Prequisite Ignore (Nihilistzsche)**
        * Split the class and feat prerequisite ignore into two separate settings.
* **Armies Editor**
    * (***KnightOfSeiros***) Add squads in Army Editor

### Ver 1.4.13 (current for non beta)

* **Bag of Tricks**
    * **Quality of Life**
        * **Game Over** - Added toggle to block Game Over when certain companions die in combat, so if
          ***Leerooooy (Greybor) Jenkins*** runs in and your leader runs in to save him and dies the game does not end
          unless the whole party wipes.
    * **Dialog**
        * Toy to make previously chosen dialog answers show up in smaller dimmer text
        * **Expand Answers For Conditional Responses**
            * Dialog dependent on previous dialog checks now works correctly with the feature enabled
            * Fixed issue that generated bogus extra answers for non conditional response by ensuring that the feature
              only gets activated by a set of continuation cues that all have conditions
        * **Remote Companion Dialog**
            * (***Ronin***) Convinced Daeran to stop repeating himself in the Grey Garrison
    * **Camera**
        * Mouse3 Camera + forward/back keys now lets you fly freely when pitch is enabled
        * Additional setting for completely free camera
        * Added Toy to let you adjust camera height with Ctrl+Mouse3 Camera Drag (very experimental)
        * Added Toy to let you adjust the clip plane with Alt+MouseWheel
    * Preview Relic Info (*thanks to rathtr*)
* **Level Up & Multiclass**
    * **ToyBox now supports multiple archetypes when you select a new class following tabletop rules**
        * Thank you **Vek** for making this and sharing it with ToyBox users (please check out the excellent Table Top
          Tweaks mod as well. https://github.com/Vek17/WrathMods-TabletopTweaks)
* **Search 'n Pick**
    * Option to show display name (localized name) for things that have it
    * Search now looks at both display name (localized name) and internal name. Previously it only looked at internal
      name
* **Quest Editor**
    * Added descriptions and improved UI in quest editor
    * Quest steps now number properly
    * Steps with missing titles show blueprint name
    * quest steps are now colored based on whether completed, current or not seen yet.
    * Failure steps are colored red
* **Loot**
    * (***Hambeard***) Added hotkey bindable button to allow for area exit loot window to be opened mid dungeon.
    * (***Hambeard***) Added button to show all ground loot on the map.
    * (***Hambeard***) Added perception dc's to loot check list to indicate chest is hidden
    * (***Hambeard***) Added trickery dc's to loot check list to indicate chest is locked
    * (***Hambeard***) Added button to include hidden chest when revealing them to the map

### Ver 1.4.12

* **Bag of Tricks**
    * Cheat to let you enable Unlimited Stacking of Modifiers (Stat/AC/Hit/Damage/Etc)
    * Fixed backwards default X rotation when camera mods are enabled
    * Options to Invert Mouse X and Y Axis in camera settings
    * Moved dialog options into their own section in Bag of Tricks
    * Mythic Dialog Restrictions are beginning to apply to crusade events.
    * **Expand Answers For Conditional Responses** - Some responses such as comments about your mythic powers will
      always choose the first one by default. This will show a copy of the answer and the condition for each possible
      response that an NPC might make to you based on.
        * Option to see unavailable answers so you can see the conditions you are not meeting
    * **Friendship is Magic**
        * (***Ronin***) Now for goodie-two-shoes as well!
        * (***Ronin***) Added support for Ciar and the Hand
    * **Alignment Unrestrcted**
        * (***Ronin***) Included support for dialogs from NPC, not just dialog from the MC
        * (***Ronin***) Fixes for Lann/Wendu's questline
* **Remote Companion Dialog**
  * (***Ronin***) Fixed errors with Wendu and Lann not properly counting as "former" companions
    * (***Ronin***) Fixed errors with Nenio's final quest
* **Loot**
    * Added a friendly unit filter toggle to the loot checklist
* **Crusade Editor**
    * Now shows conditions and preview for crusade event solutions
    * Option to ignore crusade event solution restrictions
    * Cleaned up UI layout and description coloring to match the rest of the mod
    * (***KnightOfSeiros***) Toggle to choose no decree costs
    * (***KnightOfSeiros***) Now shows preview for decree and event results
* **Army Editor**
    * Moved army cheats to armies editor

### Ver 1.4.11

* **Bag of Tricks**
    * **Friendship is Magic**
        * (***Ronin***) Allow friendships to survive after commiting the most vile actions
    * **Remote Companion Dialog**
        * (***Ronin***) Companions no longer mute during Act 5 companion quests, Bad Blood, or Underground Army
    * Toggle to let a rider mount pets without size restriction
    * Toggle to let a rider mount anything (experimental)
    * Tweak to clear the action bar of the selected char
    * **Camera**
        * Fixed bug where FOV multilier stopped working when using enhanced camera settings
        * Made camera zoom smoother on the mouse wheel, especially at higher FOV settings
* **Level Up**
    * Toggle to let pets take mythic classes
    * Fixed mythic level up to show the correct mythic level on the top left of the level up screen.  **Note**: the
      progression UI still puts stuff in the wrong place but at least the calculations should be better
    * Toggle for ignoring racial feature prerequisites works once again
* **Party Editor**
    * Improved UI for mythic spellbook merging. You can also merge more than one mythic spellbook into the same normal
      spellbook. **Note**: only the first merge increasess the mythic level (caster level) of the spellbook but you do
      get the extra spells.
    * Added Mythic display of Mythic Experience and a button to set mythic experience so you can delevel your mythic
      level like you can for normal character level
    * You can no longer select all mythic classes as gestalt
    * Feature Tree view now shows levels for features acquired during level up
* **Crusade Editor**
    * Added Settlement Editor
    * (***KnightOfSeiros***) Added immediately build buildings
    * (***KnightOfSeiros***) Toggle to ignore all building restrictions
    * (***KnightOfSeiros***) Added immediately finish decrees
    * (***KnightOfSeiros***) Toggle to ignore start decree restrictions

### Ver 1.4.10

* **Bag of Tricks**
    * **Remote Companion Dialog**
        * added infrastructure for handling situations with ex companions where an Etude may expect them to not be on
          the team. We have resolved the cases in *A Strike from the Sky*. Please report other situations where you see
          odd behavior and we will resolve it ASAP.
        * (***Ronin***) Secret companions no longer appear early to spoil the surprise
        * (***Ronin + Narria***) Companions no longer mute during *A Strike From The Sky*
    * Improved camera zoom behavior when camera tilt/zoom all scenes is active
    * Fixed some crashers in dialog preview and control summons
    * (***Flat***) Add Rest Selected Unit
    * (***Flat***) Add toggle to disable Attack of Opportunities
    * (***DeadMoroz***) Fixed crasher that led to broken character switch when Loot Coloring is enabled and magical item
      was rewarded after tactical battle
    * (***DeadMoroz***) Enable action bar for controllable summons. Prefill action bar with spell abilities and charge.
    * (***Pheonix99***) Added Headers to Add Enchant search table, clairified Search Limit

### Ver 1.4.9.1

* **Bag of Tricks**
    * **Remote Companion Dialog**
        * Fixed issue with Ex Companion dialog that would break some scenes involving Lann and Wenduag like at the end
          of the Prologue Labyrinth
        * Cleaned up layout of checkboxes for remote dialog
    * **Love is Free**
        * (***Ronin***) Vellexia romance opened to all paths

### Ver 1.4.9

* **Bag of Tricks**
    * **Quality of Life**
        * Remote Companion Dialog - Allow remote companions (even former party members) to make comments on dialog you
          are having
            * Include Former Companions - Let's you also listen to remarks from your former companions.
        * This is experimental so it may break dialogs. If you find an issue please come find me (Narria) on the WoTR
          discord (https://discord.gg/CRsCZNw8Rf) and give me a copy of the save.
    * **Camera**
        * **Massive improvements**
        * Camera settings moved to new section
        * Toggles to allow zooming and rotation on any map or cutscene (May need to use Mouse3 Drag to rotate in some
          situations)
        * Toggle to allow changing the camera tilt to get an almost 3rd person view.  (experimental preview)
    * **Love is Free**
        * (***Ronin***) Lich path no longer blocks romance
* **Level Up**
    * (***Truinto***) Unlock Party Level Cap (continuous or exponential)
* **Enchantment**
    * Added collation for enchantment types
    * Show enchantment rating
    * Improved sorting of enchantments
    * Show character name equiping an item if is equiped
    * Fixed crash on null comment/prefix/suffix in BlueprintItemEnchantment (pheonix99)
* **Loot**
    * Item rarity takes into account enchantment rarity
* **Armies Editor**
    * Added the ability to spawn an army as either friendly or hostile.
    * Add buttons for destroying an army and for restoring movement points
* **Misc**
    * Fixed crasher that led to interference with World Crawl and possibly other mods
    * Fixed a crasher that impacted some text fields
    * Reworked code around scroll coloring to improve stability

### ver 1.4.8.1

* Fixed some edge cases for **Jealousy Begone!**

### Ver 1.4.8

* **Bag of Tricks**
    * **Love is Free**
        * Mythic path no longer blocks romance with the queen
    * Toggle to allow spells/abilities/items toolbar pop-ups grow wider
    * **Group Picker**
        * Changing party in a map does not break characters anymore
        * No longer brings up the mod when activating it via hot key
        * Now works on the global map too
* **Enchantment**
    * (***Pheonix99***) Fix for stack merging eating enchants - EX: If you add mighty fists to an amulet of natural
      armor, then stick it in inventory where you have another natural armor amulet of the same type, they're merged
      into a stack and the mighty fists enchant vanishes
* **Search 'n Pick**
    * Fixed issue where if you select items and then weapons that the subcategories would not appear
    * Fixed some misc crashes caused by bad blueprints
* **Crusade Editor**
    * Fixed issue where Build Time slider wouldn't slide
* **Misc**
    * Fixed some crashers in inventory UI

### Ver 1.4.7

* **Bag of Tricks**
    * ♥♥ Love is Free ♥♥ - Allow any gender for any romance
    * Jelousy Begone! - Allow multiple romances at the same time
        * Big thanks to ***Paladingineer*** and ***Ronin*** for their contributions to making this possible
* **Party Editor**
    * (***Truinto***) added clear buttons for opposition schools
    * (***Truinto***) allow CompletelyNormal Metamagic to work while using free metamagic cheat
* **Search 'n Pick**
    * (***BarleyFlour***) Added the ability to spawn an army as either friendly or hostile
* **Armies Editor**
    * can edit leader stats
    * can edit leader skills
* **Etude Editor**
    * Ability to show GUID and comments

### Ver 1.4.6 (mainline 1.1.0i)

* **Updated to WoTR 1.1.0.i (beta is done and released)**
* **Bag of Tricks**
    * UI improvements for use and transfer
    * ***(Flat)*** click modifiers for use and transfer are now configurable
* **Search 'n Pick**
    * Improved Performance of parameterized feature and feature selection filters
* **Etude Editor**
    * Expanding children of etudes inside elements now works
    * Now shows conflicting Etudes for AnotherEtudeOfGroupIsPlaying
    * Fixed nasty crash when you opened elements on some of Camellia's romance items like the one with the necklace
    * Made things even wider so stuff formats well
    * ***(Flat)*** Editor will not crash if localization files are not found
* **Settings**
    * ***(Flat)*** Fixed a typo for developer console
* **Post-Build (Developer QoL)**
    * ***(Flat)*** Post-Build script now copies over all packaged files to WrathPath

### Ver 1.4.5 (Universal -- works on mainline and beta)

* **General**
    * 1.4.5 is now cross compatible between beta and mainline
* **Bag of Tricks**
    * Teleport keys now work on the local map
* **Level Up & Multiclass**
    * If multiclass or ignore class and feat restrictions is set you can see a full range of class choices for pets
        * **Warning** *this is experimental so save early and often*
    * ***(Aephiex)*** Added new toggle 'Ignore Required Class Levels'
* **Search 'n Pick**
    * You can now add feature selections such as Deity.
        * **Warning** *this is experimental so save early and often*
* **Etude Editor**
    * You now have actions inside the Etude Elements which may be useful for quite a few things
    * Shows the state of conditional elements
* **Quest Editor**
    * you can now teleport to stages of quest progression when available
* **Teleportation**
    * Teleporting to global map points now work across the global map and kenabres map

### Ver 1.4.4 (for beta)

* **Ported to Beta** (Game Version 1.1.0d)
* **Bag of Tricks** Made spell acronyms default to off as intended (sorry about that)

### Ver 1.4.3.1 (use this for current non beta until 1.1.x releases)

* Autoload of saves on launch can be disabled by holding down shift

### Ver 1.4.3

* **Level Up & Multiclass**
    * ***Fixed Major Bugs in Multiclass***
    * Fixed bug where class powers, curses, etc were not being applied in some cases
    * Fixed bugs where multiclass classes were being applied more than once on companions
    * In Game Multiclass UI
        * Now works during character creation
        * Various stability improvements
    * You can now unlock Lich Mythic path (was accidently removed)
* **Bag of Tricks**
    * **Spell/Ability Pickers** option to show acronyms in the spell slots in order to be able to identify and choose
      them faster
    * (***Aephiex***) Added new Quality of Life toggle 'Respec Refund Scrolls'
* **Party Editor** Fixed bug where Recruitment was not using the new code path
* **Search 'n Pick**
    * Items now display flavor text if it is available and it can be searched whenever you search descriptions
    * Fixed crasher when viewing Unlockable Flags
* **Etude Editor**
    * Etude Elements are now more obvious that you can explore them
    * The editor can now expand width as wide as needed which should improve layout. This means you will need to use the
      horizontal scroll bars for deep exploration

### Ver 1.4.2.2

* **Level Up & Multiclass** fixed crasher in save due to interaction with in game level up UI

### Ver 1.4.2.1

* **Level Up & Multiclass** fixed crasher in the main menu when viewing level up options

### Ver 1.4.2

* **Level Up & Multiclass**
    * You can now configure multiclass options directly in the level up screen!
    * You are now prevented from making choices that break level up like selecting all of your existing classes as
      multiclass. Instead choose your desired new class as a multiclass and level up one of your existing
    * Fixed issue where char gen class choices would get applied to companions during some level ups. Please give
      feedback if you see issues respecing your companions
    * removed unimplemented flags in the multi-class config to avoid confusion. Please file feature requests if there
      are any that you really wanted.
* **Bag of Tricks**
    * moved teleport keys to go with teleport party to me and gave it its own section with explainer text
    * Added common cheat to reset interaction point skill checks in an area
    * (***Aephiex***) Renamed 'Disable Arcane Spell Failure' into 'Disable Armor & Shield Arcane Spell Failure' to make
      it more clear
    * (***Aephiex***) Fixed issue where 'Disable Armor Max Dexterity' permanently changes armor max dexterity into 99
      even after disabling this option
    * (***Aephiex***) Added new option 'Disable Armor Speed Reduction' which disables the -10 speed while wearing medium
      and heavy armor
    * (***Aephiex***) Added new option 'Disable Armor & Shield Checks Penalty' which disables the checks penalty applied
      while wearing armor and holding shield
    * (***Aephiex***) Added new multiplier slider 'Increase Carry Capacity (Party Only)' which multiplies party carry
      capacity without changing the carry capacity of individual characters; the original multiplier still affects both
* **Party Editor** renamed 'Facts' to the more correct name 'Features'
* **Search 'n Pick**
    * made categories for 'Features' much more useful. Choose Search 'n Pick > Features and see all the interesting
      categories to explore ^_^
    * you can now hover over the type field for a blueprint to get a button that lets you show other items in the same
      category
* **Enchantment**
    * Sandal has discovered the mythic path of Trickster and can reveal hidden secrets in your items. Look for some fun
      new buttons at the bottom of the target info on the enchantment tab.
* **Quest Editor** * shows some area and location info in anticipating of adding teleport to quest locations soon

### Ver 1.4.1

* **Etude Editor** fixed crasher

### Ver 1.4.1

* **Important** This release changes where settings for ***gestalt, multiclass, allow level past 20*** state is saved
  from ToyBox settings to your game save. This will **RESET all these settings** to their **DEFAULT** state. We provide
  a way to migrate your settings from legacy ToyBox settings to your current save file. Look for it under **Level Up**
  in the multiclass config area.  **Note** you will need to do this the first time you load any save that you wish to
  continue using these features and make sure you remember to save after migration.
* **Multiclasss & Gestalt**
    * Moved save state from settings into Owlcats save file extensions for save files so now your gestalt state will
      live in your save and never get out of sync due to toybox settings changes
    * Added migration buttons if ToyBox detects that you have old save state in your settings and nothing in the current
      save. Please use these with care.
        * You also have the option to remove the migration data
    * Added descriptive string for gestalt flag in Level Up and Party Editor
    * Improved new multiclass selection UI to allow you to select other archetypes for a class that you have an existing
      archetype. This will only apply during respect.
        * Added orange warning message to inform user of this behavior
    * Now shows overall character level and level of each class or archetype that you have
    * Fixed bug where we were not syncing gestalt state at some key times like after loading and during migration
    * ***Note*** this should make ToyBox Multiclass and Gestalt play better with respecing
* **Search 'n Pick** made collation keys searchable
* **Army Editor** now show leader info and lets you view their skills (editing is coming in 1.4.2)
* **Etude Editor**
    * Show translated comments (not 100% but much better than nothing)

### Ver 1.4.0

* **New Etude Editor** is a powerful way to view and edit Etude progression
    * Tree view
        * etudes and their children
        * can expand immediate children or go all the way down
        * can reveal the various conditions involved with the etude which is very powerful for understanding their
          mechanics. This will be improved to let you manipulate the conditions as much as possible
    * Actions to start, unstart and complete etudes are available
    * Much more coming which I will talk about soon
* **Bag of tricks**
    * (***ShadowRanger***) Added a fix that should resolve the zoomed out camera bug if you had both ToyBox and Free
      Camera installed. You may need to reset Toybox's fovMultiplier to 1 for it to take effect.
    * (***ShadowRanger***) Added a new sub-menu for all 'begone' versions called ***Icky Stuff Begone!!!*** and added
      green explainer text
    * (***ShadowRanger***) Added retrievers begone
    * (***Mafemergency***) Tweak to reset interaction skill checks
* **Multiclass & Gestalt**
    * Multiclass config list marks the classes you have in orange and shows the state of the gestalt flag
    * Note these remain separate for now but I hope showing them in a unified UI will make this more clear
* **Party Editor**
    * fixed crasher when you lowered caster level multiple times
    * ***Add All*** spells no longer adds extra copies of spells you already learned
    * Fixed layout issue that would push ***Add All*** to the right side of the screen
    * ***Select From All Spellbooks*** now shows the spells from all spellbooks
* **Loot Checklist**
    * Checklist is now searchable
    * now shows the private name of the area you are in so you can find it in Search 'n Pick
    * Items within a container or unit sort by rarity
* **Search 'n Pick** cleaned up some layout behavior that would make the character picker get wider than necessary
* **Kingdom Editor** now has a bunch of new adjustments including:
    * Current Day
    * Current Turn
    * Claim Cost Modifier
    * Claim Time Modifier
    * Rankup Time Modifer
    * Build Time Modifier
    * Random Encounter Chance Modifier (Unclaimed, Claimed, Upgraded)
    * Confidence (Royal Court)
    * Confidence (Nobles)
    * Victories This Week
    * Unrest
    * Kingdom Alignment
* **Misc**
    * Fixed crasher when editing slider values via keyboard

### Ver 1.3.19

* **Bag of Tricks**
    * You can now enable Developer Mode which enables the developer console which you can access by hitting tilde `
    * (***ShadowRanger***) Bugfix for taking 10 out of combat: corrected missing IsInCombat flag
    * (***ShadowRanger***) Added a vescavors-begone option, similar to spiders-begone, to replace all vescavor models
    * (***Mafemergency***)* Tweak to highlight hidden interactable objects
    * (***ArcaneTrixter***)* Added button to correctly reassign main character back to original main character when it's
      been broken by gestalt or other issues.
* **Multiple Classes Per Level Up** - added safey check where if all classes are gestalt (can happen if you set your
  original class gestalt and the load a save from before you gained your new main class) then we treat the first one as
  non gestalt
* **Enchantment** now displays item attributes (magic, natural, etc) for the weapon you are editing
* **Loot Coloring** - Improved legibility of colored loot in various loot views
* **Loot Checklist**  - Containers and Units now sort with higest rarity loot at the top
* **Party Editor**
    * Changed Stat < and > arrows to have a box background instead of the ugly buttons
    * Fixed long standing crasher when editing stats in the text field and you hit enter
    * (***ArcaneTrixter***) Added toggle to allow companions to take Mythic Classes
* **Search 'n Pick** Massive improvements to sub-categories with a lot more things to filter by
    * This is a first step towards being able to filter on more than one value in the subcategory at the same time
    * Shows more data mining information including various attributes associated with blueprints such as ***IsMythic***,
      ***IsMagic***, and many more
    * Sub-categories with numbers in them now sort properly
    * You can see item costs binned into ranges with units of '⊙'
* **Army Editor**
    * Moved Armies into its own Tab
    * Fixed bug where squads disclosure would never close
    * You can now open one squad in your army and another on the demon armies
    * Reworked the layout to resemble other similar editors
    * Now displays the *Locaton* of the army
    * You can ***Teleport*** to any army from anywhere in the game
    * You can now ***Summon*** any army to you if you are on the global map
* **Crusade Editor**
    * Reworked UI to match design of other parts of the mod
    * Fixed bug where it was displaying the Exp required for the current rank rather than the next rank
    * (***Delth***) Added Crusade Cards (Events, Decrees etc) time multiplier (feature ported from KingdomResolution -
      thanks Spacehamster!)
* **General Fixes**
    * (***ArcaneTrixter***) Made spell learning for spontaneous casters less buggy. Is currently tied to game load and
      level up, so if you're having issues with spells known try reloading.
    * (***ArcaneTrixter***) Made it so you shouldn't be able to gestalt all non-mythic classes and become a level 0
      character.
    * (***ArcaneTrixter***) Fixed forced progressions such as Azata Life-Bonding friendship in cases where you aren't
      using the feat multiplier.

### Ver 1.3.18

* **Key Bindings** - now shows conflicting keyBinds
* **Bag of Tricks**
    * ***Equipment No Weight*** tweek is back. It was stolen by quasits who work for the merchant guild...
    * Added a ***Buff Like A Godess*** which makes you practically invulnerable
    * Renamed ***Full Buffs Please*** to ***Common Buffs*** because it gives you Bless/Haste/Displacement/Heroism
    * (***ShadowRanger***) Added in two ways of taking 10 out of combat. Always - rolls a 10 everytime. Minimum - rolls
      at least a 10 everytime.
    * (***Mafemergency***) Added an action to lobotomize enemies bindable key that will render them unable to move or
      attack in combat. This is useful for when you need punching bags that don't fight back
    * (***Mafemergency***) Fixed perception check rerolling
    * (***Mafemergency & Narria***) Added a alternate game timescale multiplier option and bindable key to toggle
      between them. Useful for when you want to fast forward through things
* **Party Editor**
    * (***ArcaneTrixter***) Fix various issues with learning spells related to merging spellbooks and gestalt
      spellcasters. On leveling up, you should be prompted to pick spells as a caster of the appropriate caster level.
    * (***ArcaneTrixter***) Fixed small bug related to paladin/ranger caster level. Feel free to use the caster level
      cheats if you wish to continue playing with that!
* **Loot** - Made scribable scrolls show up as uncommon
* **Enchantment**
    * Sandal knows you like to hoard loot so he will help you find items with a handy new Search field in the inventory
      column
    * Added very basic export and inport commands that allows you to save and add a list of items to a file based on the
      type (e.g. Weapon.json). These files live in a new ToyBox folder that in the same folder that contains your saved
      games
    * Added dividers in the target item box
* *Search 'n Pick* *Improved scrolling performance after searching for Paramterized Feats

### Ver 1.3.17

* Brutal Unfair Difficulty & Brutal Level Slider
    * Improved explainer text for Brutal Unfair Difficulty to describe how Unfair was applying Unfair Modifiers twice
      and that Owlcat fixed the bug to only apply them once.
    * Changed slider values as follows
        * 1 - Unfair (Current Game)
        * 2 - Brutal (As released with double Unfair bug)
        * 3+ - Applies the Unfair modifiers 3 or more times
    * Provide a clear title for the Brutality Levels (Unfair, Brutal, Uncommon, Rare, Epic, etc)
* Loot Coloring
    * Made sure non magic items had rarity capped at Common
    * Titles and loot coloring should match now
        * This means rarity for weapons and armor now show up correctly in Enchantment. Sandal apologizes for
          misrepresenting your items...
* Cleaned up UI around Spellbook Edit toggle
* Improved the look and layout of all Sliders
* Enchantment Editor
    * Search now updates as you type
    * Added Search Button and Match Count
    * Made search text persistent in settings
    * Misc UI cleanup
    * (Truinto) Added support for enchanting shields
    * (Truinto) Added support for enchanting double ended weapons
* (ArcaneTrixter) Handled additional edge cases around factions for Crusade Power Multiplier; should properly make
  anything that isn't explicitly player faction get enemy multiplier.

### Ver 1.3.16

* Critical - Fixed crasher triggered on rest and other situations when you use belt auto refill
* Made separate search field for Enchantment editor so it no longer uses the search from Search 'n Pick
* More color tweaks to common and trash
* (ArcaneTrixter) Added Crusade Stats editor

### Ver 1.3.15

* **Note**: Patch 1.0.7c-e patch of the game introduced a few issues impacting ToyBox. Me and my team are working on
  resolving these as quickly as we can. Please help out by filing issues here: https://github.com/cabarius/ToyBox/issues
* Bag of Tricks
    * Allow Shift Click To Transfer Entire Stack
        * Holding down shift lets you transfer whole stacks of items to the vendor and other similar things
    * Moved Game Time Scale Slider into Quality of Life
    * Fixed an issue with "Refill consumables in belt slots" that would cause items to disappear from inventory if you
      shifted an item and then immediately triggered a battle through dialog
* Loot Coloring
    * Fixed issue that caused notable items to no longer show their special highlight
    * Darkened trash color

* Level Up
    * You can now unlock individual mythic paths
    * Made mythic path unlock more robust and refresh the UI to reflect the new unlocks without reloading
    * Changed "Make All Feat Selections Optionsl" to "Make All Feature Selections Optional"
    * Fixed bug that prevented mythic level up from happening with multiclass enabled

* Party Editor
    * You can now see and change your gender in Stats. This may help you do same gender romances
    * Changing a character's name immediately refreshes the tool tips and other UI
    * You can now hit +1 to level up multiple times before going to level up screen
    * Reworked Level Up UI to give clear feedback about how many levels you have given yourself
    * Renamed "Levels Like a Legendary Hero" to "Allow Levels Past 20" and added some green explainer text
    * Moved it to just under Multiple Classes Per Level Up

* Allow Achievements While Using Mods now also marks your save file as unmodded so you can continue to earn achievements
  after disabling ToyBox (as long as you disable all other mods)
* (Vek17) Added Turn Based Combat Delay slider to Bag of Tricks > Quality of Life

### Ver 1.3.14

* Party Editor > Adding characters to the party
    * Last change to add npcs to party broke when adding characters you have already recruited.
    * You can now recruit NPCs that are not in your wider group
    * Restored the previous Add functionality to add characters that you have aleady recruited
    * Any char in your party with either have Add or Recruit but not both
    * Colored both Recruit and Respec to cyan and made the warnings* Added some more extensive debug logging for feature
                                                                     selection multiplier.(working on a proper fix)
* (ArcaneTrixter) Fixed Legend exp on level
* (Delth) Added ability to add/remove skills from generals (works on currently selected army) - new selection type in
  Search'n'Pick

### Ver 1.3.13.1

* Fixed Crash in Echantments when you have no inventory in a new game
* Enchantments - show descriptions of existing enchantments of the selected weapon
* Identify All now identifies items that are equiped. Useful if you recruit an NPC to your party because you see cool
  stuff on them in Loot Checklist

### Ver 1.3.13

* Sandal says `Enchantment`!* Sandal comes through an interplaner portal from Thedas (Dragon Age) and has blessed ye
  brave crusaders with the power of item Enchantment
    * This is a powerful yet easy to use enchantment editor available in a new top level tab called 'Enchantment'
    * Special thanks to Truinto for delivering awesome base code and Narria for polishing the UI

* Updated item rarity to account for added enchantments either by Sandal or other sources
* Party Editor Improvements
    * You can now rename character, pets and others under your control
    * Units you add to your party don't run away when you leave the area

* Added pagination to Search 'n Pick so now you can go page by page or slide through more than 1000 search results
* Added experimental Show Tree in Party Editor > Char > Facts

### Ver 1.3.12

* Fixed issue where feat multiplier stopped working for certain cases such as mythic selections
* Renamed Feat Multiplier to Feature Selection Multiplier and added green explainer text to make it clear what this does
* (Truinto) Added Disable Dialog Restrictions (Mythic Path)

### Ver 1.3.11

* Found a grey that works for trash loot. The previous brown still looked too much like a meaningful loot color
* (ArcaneTrixter) Added a 'Brutal Unfair Difficulty' to Quality of Life. Toggle on if you miss the previous challenge of
  Unfair or if you thought it too easy there's a slider now.
* (ArcaneTrixter) Modified 'Disable Arcane Spell Failure' to set spell failure to 0 so you can Blink freely.
* (ArcaneTrixter) No longer squaring the multiplier from 'Spells Per Day' when applying to spellbooks.
* (Vek17) Fixed issues around the Feat Multiplier including
    * All story companions feats/backgrounds/etc.
    * most notably a certain wizard who unlearns how to cast spells if your multiplier is at least 8
    * This is retroactive if you ever level up in the future with the multiplier on.
    * Messed up All mythic 'fake' companions like Skeleton Minion for lich or Azata summon.
    * Caused certain gestalt combinations to give sudden ridiculous level-ups of companions or sneak attack or kinetic
      blast.

### Ver 1.3.10

* Added new top level tab: "Loot
* Moved Loot Coloring Settings to Loot Tab
* With the kind permission and help from the legend himself, @Hambeard, ToyBox now supports a new version of
  TheLootCheckList Loot color tweaks: notable is now yellow and trash is now an appropriate sh_t brown color
* Hot Key Binding control now scales properly to Unity Mod Manager UI scale setting.
* (ArcaneTrixter) Added 'Ignore Prerequisite Features (like Race) when choosing Class' to levelup.
* (ArcaneTrixter) Bumped max burn for kineticist burn cheat to 30 so you never have to be burned again.
* (ArcaneTrixter) Reorganized stat section of party editor to not just be the random enum order.
* (ArcaneTrixter) Allowed multiple judgements to be active at once.
* (ArcaneTrixter) Added toggle to remove Level 20 Caster Level cap.
* (ArcaneTrixter) Added ability to merge standalone mythics into any spellbook. Spell slots and spells per day are still
  based on the original type, e.g. Magus gets 6th level spells and below.
* (ArcaneTrixter) Added Add All button to spellbooks when browsing new spells. It works with Search All Spellbooks and
  respects current search results
* (Delth) hopefully fixed gestalt skillpoint calculations

### Ver 1.3.9

* Made Alignment section in Bag of Tricks
    * Fixing alignment shifts for neutral good and similar alignments
    * Toggle allowing you to Prevent alignment shifts
* Added per character alignment locking in Party Editor > Char > Stats
* Books and other items that have info triggers are flagged as notable and show a circle around it
* Changed coloring for notable items to be a distinct lime green
* (ArcaneTrixter) Added mythic spellbooks to the new spellbook management section of Party Editor.
* (ArcaneTrixter) Added 'Ignore Alignment Requirement for Abilities' to Cheats menu for those struggling paladins and
  others.
* Note:Freemantr80 mentioned in the nexus forums - Regarding romance, I've played twice now with 3 romances to the end.
  All you need to do is change the FLAG romance count value to 1 before coming back from abyss, and you won't get
  harassed by your lovers over having multiple partners.)We are planning on better romance support including proper
  polyamory and same sex but are working on some needed infrastructure improvements to provide this and more

### Ver 1.3.8

* Loot Colors and Filters
    * ToyBox gives WoTR a Diablo 2/Borderlands style loot rarity and coloring system including
    * Checkbox to have the game color your loot according to rarity in inventory, containers, etc.
* "Identify All" added to Bag of Tricks > Common
* Added quality of life tweak to let you shift click to use items in your inventory
* Split Tweaks into Quality of Life and Cheats to make it less huge
* New categories for collating items by rarity, cost, enchant value
* Search 'n Pick now defaults to searching descriptions. Untick the checkbox to disable this
* Renamed the tweak 'Enable multiple romance (experimental)' to 'Disable Romance IsLocked Flag (experimental)' which is
  more accurate because we don't know what this does but it doesn't unlock multiple romances. That is under
  investigation.
* (ArcaneTrixter) Added support for Legendary Heroes throughout Toybox, made fake legendary flag per character.
* (ArcaneTrixter) Added toggles for immunity to negative levels and ability drain.
* (ArcaneTrixter) Revised + added functionality to spellbook tab in party editor. Can now add/remove from specific
  spellbooks, and can select spells from any spellbook based on toggle.
* (Delth) Explicitly removed certain negative buffs (Prone, Fatigued) that the game does not mark as harmful from buff
  duration multiplier
* (Truinto) Added tweak: Auto Start Rage When Entering Combat
* (Truinto) Added tweak: Mass Loot Shows Everything When Leaving Map
* (Truinto) Added tweak: Equipment No Weight
* (Truinto) Added tweak: Allow Item Use From Inventory During Combat
* (Truinto) Added tweak: Disallow Companions Leaving Party
* (Vikash) Fixed Respec Code, Can now Respec companions even if they are not in party.

### Ver 1.3.7

* You can now add key binds to cheat buttons like "Rest All", "Full Bufs", "Reroll Perception", etc* HotKeys now
                                                                                                     recognize shift,
                                                                                                     alt, ctrl, alt and
                                                                                                     command key combos
* Teleport Party Key now works on Global or City Map
* Search 'n Pick - You can now Unstart Etudes which can help fix broken progression
* Added search 'n pick categories for Dialog, Cues and Answers
* Movement speed multiplier now affects when you interact with a map object or npc
* (ArcaneTrixter) Added option to use legendary hero leveling as non-legends.
* (ArcaneTrixter) Added a number of things around caster levels and spellbooks, including a +1/-1 caster level for any
  spellbook - Experimental

### Ver 1.3.6

* Fixed party speed multipliers to work with latest update of the game
* (ArcaneTrixter) Added requested multiplier for Arcanist spell slots.

### Ver 1.3.5

* Toggling search descriptions now updates search results
* No friendly fire toggle should work better with pets
* (ArcaneTrixter, Narria) Allies should no longer get piles of (sometimes contradictory) starting feats when initially
  recruited (Looking at you, Nenio!).
* (ArcaneTrixter, Narria) Party and pets should once again be affected by feat multiplier in town.
* (ArcaneTrixter) Added requested flag to allow Magus Spell Combat even in situations where their hands are full.

### Ver 1.3.4

* Teleport Keys are now rebindable and shouldn't interfere with other windows that you might type in
* Cleaned up the UI for parameterized feats. Values now are sorted and the layout is improved
* Got rid of Max FoV and increased standard max to 5
* (ArcaneTrixter) Added multipliers for Army Leader Power. Remember that power is squared for most abilities!
* (ArcaneTrixter) Fixed enemy HP multiplier slider
* (SonicZentropy) Added ability to spawn new Crusade armies from Search n Pick and squad editor in Crusade tab

### Ver 1.3.3

* Added separate zoom multiplier for cut scenes
* Increased MaxFov to 5
* Toggle to not charge campaign time when changing characters
* (ArcaneTrixter & Narria) Added button to show the group editor anywhere
* (ArcaneTrixter) Added an experimental "Large Player Armies" toggle to the Crusade tab, which will enable players to
  have up to 14 units in their army. This might have unintended side effects if reloading a game with large armies
  without this setting enabled.
* (ArcaneTrixter) Added Kineticist class cheats to gather power with hands full and to allow additional burn reduction.
* (ArcaneTrixter) Enabled initial parameterized feat support.
* (ArcaneTrixter) Added a toggle for teleport keys being active in the Tweaks section of Bag of Tricks.
* (Truinto) Witch/Shaman: Cackling/Shanting Extends Hexes By 10 min (out of combat)
* (Truinto) Allow Simultaneous Activatable Abilities(like judgements)

### Ver 1.3.2

* Enemy armies no longer speed up with movement speed multiplier. Only your armies become speedsters ^_^
* Initial teleport to cursor for party and main character support. Use comma ',' to teleport the party and '.' to
  teleport the main char
* Move party together is now disabled for turn based combat (it broke it before)
* (ArcaneTrixter)Moved Crusade stuff to a new Crusade tab (more like army editing coming soon)

### Ver 1.3.1.2

* Fixed crash on loading into a game that can sometimes happen due to multiclass config being set to a party member
  higher than the number available in the game you are loading.

### Ver 1.3.1.1

* Fixed slow movement speed when movement modifiers are off or when move as one is turned on with no change to speed
  multiplier

### Ver 1.3.1

* You can now view, lock, unlock, increment and decrement UnlockableFlags in Search 'n Pick - be careful as there are
  1400+ of these and we don't know what most of them do.
* (ArcaneTrixter) Added sliders for increased recruitment amounts and modifiable recruitment costs
* (ArcaneTrixter) Added max dex and arcane spell failure toggles requested in issue #106
* (ArcaneTrixter) Added a multiplier ('After Army Battle Raise Multiplier') for the number of units raised by Lich's
  Necromancy and similar effects. This code only gets triggered when players win, so shouldn't have any additional side
  effects.
* (ArcaneTrixter) This increases the speed at which generals level up and the amount of units spawned by features like
  Necromancy after battles. I pegged it to the existing experience multiplier to be consistent, but it could be its own
  multiplier if others prefer.

### Ver 1.3.0

* Multiple Classes On Level Up (Gestalting) is live.
    * This is a complex new feature so it is still marked experimental
    * Note that configuration such as which classes you will multiclass on level up has been reset.* Any past results of
                                                                                                     multiclassing will
                                                                                                     remain intact
                                                                                                     however.
* Cleaned up Multiclass UI for release
* Archetypes now work in char gen and fixed other bugs with multiclass
* New tweak in Level up to let you hit next on any feature selector that runs out of feats.
    * This is activated automatically if feat selection multiplier is greater than 1
* Additional tweak to let you skip any feat selection you wish
* Improved run speed multiplier to work when moving and now when looting chests
* Fixed 'Whole Team Moves At Same Speed' to only happen when it is ticked.
* Moved 'Whole Team Moves At Same Speed' tick box to be next to the run speed multiplier slider
* Added Time Scale Multiplier which affects the whole game
* Characters you add to the party via party editor now are fully controllable and viewable (can't add non companions
  permanently to party yet but working on it)* Made adding characters to party cease to be fighting and aggressive
* Blueprints now load on the mac so you can now fully use the mod

### Ver 1.2.13

* Added sliders for Crusade Morale, Max Morale and Min Morale (more improvements to crusade are on their way)
* Tweak to refill belt consumables from your inventory
* Toggle in Search 'n Pick to let you search descriptions
* Reduced log spam which can fill up Player.log which can grow huge so you may want to quit and delete the file from
  time to time. It lives in $User\AppData\LocalLow\Owlcat Games\Pathfinder Wrath of the Righteous\

### Ver 1.2.12

* Increased max buff duration multiplier to 999 to match original Bag of Tricks
* Quest editor now sorts completed quests below active
* Pets can now multiclass if you turn on ignore class and feat restrictions so make that bully thug or barbarian wardog!
* (Fire) Tweak to block tutorials if you have them turned off in settings
* (Delth) Added flag to possibly enable multiple romances (experimental and untested, volunteers welcome)
* (Delth) Spiders Begone ported from Bag of Tricks! Spider looks changed to wolves, spider swarm looks to rat swarms.

### Ver 1.2.11

* Unified gestalt flag in party editor with gestalt config so if you level up with a chosen set of multiclasses it will
  mark them as gestalt. If you mark a class as gestalt it will get added to the multiclass set.
* Companions can now multiclass
* Fixed calculation error in multiclass skill points - note if you choose a gestalt class to level up as primary then it
  treats it as if you did not gain a character level
* Your dear pets can once again get more feats with feat selection multiplier
* Fixed gestalt level up rules for hp/bab/saves/skills and crasher affecting respec mods
* Added a URL describing gestalt classes in Level Up & Multiclass section
* Multiclass skill point calculation no longer gets used when multiclass is disabled
* (Delth) Fixed roll1/roll20 on initative to actually set result of the roll, not whole iniative result
* (Delth) "All hits critical" was in fact "All attacks hit and are critical" - split into two separate options

### Ver 1.2.10

* Added feature to exclude classes in character level calculation, which helps gestalt class tinkering
* Search 'n Pick - Update match count when you change collation category
    * Fixed Performance issue caused by showing combat challenge rating in party editor so removed it for now
    * Update match count when you change collation category
* Raised max caster level to 20 for spellbook calculations (thanks Delth)
* Made buff length multiplier not apply to harmful buffs (thanks Delth)

### Ver 1.2.9

* Renamed 'Cheap Tricks' Tab to 'Bag of Tricks' in honor of m0nster and the great mod that helped make ToyBox what it is
  today
* Fixed bug affecting turn based commands like Studied Target or Gather Power

### Ver 1.2.8

* Fixed bug that would spawn enemies more powerful than they should
* Tweak to allow you to control summons,* Adjust summon duration and modify level for 2 different unit factions such as
                                          your party and enemies
* Added ability to view (not modify yet) Archetypes and Parametrized Features to Search 'n Pick
* Added party stats and encounterCR (when in a fight) to party editor

### Ver 1.2.7

* Fixed a bug that broke feat selection on level up
* Fixed bugs with multiclassing and feat selection (experimental version)

### Ver 1.2.6

* Added ability to see and set your experience to match your current character level (See Party Editor > Character >
  Classes)
* Added support for Roll Only 20s out of combat
* Made scribable scrolls show up in containers or corpses in addition to inventory and vendors
* Got rid of html tags from descriptions

### Ver 1.2.5

* Added tweak to highlight scrolls that can be copied into your spell book (or recipes)
* Improved stability of fov (zoom multiplier) when you disable and renable the mod multiple times
* Added experimental slider to increase max FoV multiplier. This can cause perf issues in some maps
* Fixed out of range bug in dialog preview
* Released experimental version of 1.2.5 with multiple classes per level turned on (please download the experimental
  file to try this out and file bugs
  here: [https://github.com/cabarius/ToyBox/issues](https://github.com/cabarius/ToyBox/issues)﻿)

### Ver 1.2.4

* Added Field of View Multiplier to increase zoom range or even flip it (try a FoV Multiplier of 0.4)
* Fixed bug in buff duration multiplier

### Ver 1.2.3

* Recompiled for game release
* Added tweak to allow achievements for modded games

### Ver 1.2.2

* Ported to Beta 3
* Please report remaining issues and I will address them ASAP

### Ver 1.2.1

* Fixed disappearing doll in inventory screen and map refresh bugs due to NoFogOfWar flag

### Ver 1.2.0

* Ported to Beta 2
* UI improvements
    * More beautiful check-boxes and disclosure controls
    * Much better support for mid and lower resolution screens
* Tweaks
    * Armies also are affected by Travel Speed Multiplier
* Level Up
    * Ignore Attribute and Skill Caps
    * Ignore Remaining Attribute and Skill Points
* Teleportation
    * Instant travel to global or city map (Search 'n Pick > Global Map)
    * Teleport to points on global map (Search 'n Pick > Map Points)
* Other Search 'n Pick Improvements
    * More categories have sub categories
    * Improved layout of results
    * Start and complete Etudes (Experimental)
    * Start and complete quests, quest objectives (Experimental)

### Ver 1.1.11

* Getting ready for 1.2.0 but doing a pre-release as 1.1.11
* ﻿Significant Improvements to scrolling speed and other aspects of performance in Search 'n Pick and Party Editor
* Moved Level Up related tweaks to a new tab called 'Level Up'
* Pick & Search UI has been revamped
* Categories are now in a column on the left
* Most categories have a subtype filter
* Areas can now be teleported directly.
* Added some useful filters for Areas too
* Toggles for showing components and elements
* You can now add BlueprintActivatableAbility
* Added category for browsing Wrath's in memory cache
* Experimental Multiclass on level up preview (experimental binary only)
    * ﻿This is very limited right now as it only gives you the classes
    * ﻿It does not let you choose feats, abilities, spells
    * ﻿﻿If you want to check it out please download the side experimental version from nexus
* Various other small improvements

### Ver 1.1.10

* Tweak for autoloading last save on app launch
* Improved layout for mod window sizes < 2000 and < 1600
* Reverted mouse wheel patch that broke horizontal scrolling

### Ver 1.1.9

* Kingdom Resource Editing (Finances, Materials, Divine Favors)
* Selector to allow you to move through other units during combat (real-time and turn based)
* Infinite Abilities and Spell Casts
* Disable Fog of War
* When you enable 'Show GUIDs' in Search 'n Pick they can now be copied to the clipboard
* Multiplier Sliders now give you a text field to edit the value
* Multiplier Sliders should work better for adjusting for small and big values
* Fixed bug with item sell price multiplier where it was selling for too much when multiplier is 1
* Mouse Wheel scrolling should work reliably now

### Ver 1.1.8

* Added Dice Roll Tweaks to Cheap Tricks
* Added friendly (Non Hostile) as a category to which you can apply tweaks
* Fixed bug where mercenaries where getting main character build points instead of mercenary

### Ver 1.1.7

* Added Attack of Opportunity Disable to Cheap Tricks
* Can now choose Alignment in Party Editor > Stats
* Can now choose Size in Party Editor > Stats
* Added Item and Ingrediant as options in Search 'n Pick
* In search and pick some actions (add/remove item and spawn) now support a parameter do it up to 100 times
* Improved legibility of colors
* Fixed bug with movement speed multiplier where it made the main character go slow with moveAsOne off

### Ver 1.1.6

* Ignore Class And Feat Restrictions now allows you to choose any mythic class each time you level up starting from
  level 1

### Ver 1.1.5

* Fixed bug with meta magic where if Free Meta Magic is on it doubles the meta-magic and if off it hides it(I fixed this
  before but it was lost somewhere along the way)

### Ver 1.1.4

* ` (was Ver 1.1.3 but had the wrong version in Info.json so 1.1.3 is now a lost version)`
* Party Editor > Classes
    * Can now adjust character level, mythic level, and induvial class level without triggering level up* Reset
                                                                                                          character
                                                                                                          level to
                                                                                                          current exp
    * Added text field for direct stat editing
* Cheap Tricks
    * Gold and party experience increase
    * Added Cheap Trick for Unlocking All Mythic Paths
    * Increased max feat multiplier to 10
* Search 'n Pick**
    * Added a fun teleport feature to blueprint browser (Entry Points)
    * Added more filter categories
* Misc
    * Added divider lines (optional) to make it easier to look through lists of blueprints, features, abilities, spells,
      etc
    * Improved look of checkboxes (got rid of distracting red x and made them grey)
    * Improved formatting of spellbook names and avoid blank names where possible
* Bug Fixes
    * Fixed issue during level up where the game might demand you pick a feature (feat, boon, etc)from a list where
      nothing was available. This makes feat multiplier work in many cases where it didn't even in bag of tricks.* Fixed
                                                                                                                   issue
                                                                                                                   where
                                                                                                                   movement
                                                                                                                   speed
                                                                                                                   multiplier
                                                                                                                   was
                                                                                                                   not
                                                                                                                   being
                                                                                                                   applied
                                                                                                                   correctly
    * Fixed bug that was preventing bard/azata build from spending resource points
    * Fixed issue that prevented adding 9th level spells

### Ver 1.1.2

* Fixed bug where you could only toggle to show stats/facts/abilities/etc for main character even though you selected a
  toggle on another
* Fixed bug that broke abilities and cooldowns during combat
* Added bonus feature 'Unlimited Actions During Turn' for Turn Based Combat
* Tweaks to party editor UI and labels

### Ver 1.1.1

* Fixed Party Editor bug where it would get out of sync with the party, especially when loading other saves
* ﻿Added Nearby Units and show distance to other units

### Ver 1.1.0

* Cheap Tricks
    * Ported ~3 dozen flags, multipliers, etc. patches from Bag of Tricks (see below for full list)
* Search 'n Pick
    * New things to browse: Abilities, Spellbooks, Many specific equipment types
    * Can now Add/Remove abilities, spells, spellbooks

* Party Editor
    * Can now browse and add blueprints in the party editor for various toggles (Show All)
    * Toggles to show classes, buffs, abilities and spellbook and can edit all but classes
    * Toggles in party editor now close other toggles
    * Show counts of some toggles like classes and spells
      ** Can see Friendlies, Enemies and All Units!

* Performance
  Switched blueprint loading to async (no more freezing of app when you do first search)
  Loading indicator on startup
  Massively improved performance on Party Editor and Search 'n Pick lists

* Cleaned up UI and bug fixes
* Ported BoT Features
    * This is experimental so please report
      bugs[https://github.com/cabarius/ToyBox/issues](https://github.com/cabarius/ToyBox/issues)
    * Flags
        * Whole Team Moves Same Speed
        * Instant Cooldown
        * Spontaneous Caster Scroll Copy
        * Disable Equipment Restrictions
        * Disable Dialog Restrictions
        * Infinite Charges On Items
        * No Friendly Fire On AOEs
        * Free Meta-Magic
        * No Material Components
        * Instant Rest After Combat
    * Multipliers
        * Experience
        * Money Earned
        * Sell Price
        * Encumbrance
        * Spells Per Day
        * Movement Speed
        * Travel Speed
        * Companion Cost
        * Enemy HP Multiplier
        * Buff Duration
    * Level Up
        * Feats Multiplier
        * Always Able To Level Up
        * Add Full Hit Die Value
        * Ignore Class And Feat Restrictions
        * Ignore Prerequisites When Choosing A Feat
        * Ignore Caster Type And Spell Level Restrictions
        * Ignore Forbidden Archetypes
        * Ignore Required Stat Values
        * Ignore Alignment When Choosing A Class
        * Skip Spell Selection

### Ver 1.0.6

* Major Overhaul of the UI. Each major area of features is in a separate tab (Cheap Tricks, Party Editor, Blueprint
  Search, Quest Resolution)
* Added experimental Respec Feature
* fixed bug where the arrows were backwards in add/remove rank and also made sure it couldn't take you below 1
* various stability improvements

### Ver 1.0.5

* Ported Dialog Preview from Kingdom Resolution Mod. Now you can get a preview of results from Dialog, Alignment
  Restricted Dialog, Events and Random Encounters

### Ver 1.0.4

* Search Character Picker - Can now add features to a specifically chosen party member
* Quest Resolution - browse and modify progress in your quests (great for dealing with bugged quests)
* Improved layout at lower resolutions (not perfect yet)
* Improved search performance
* Misc other improvements

### Ver 1.0.3

* party picker now lets you browse Party, Party & Pets, All Characters, Active Companions. Remote Companions, Mercs,
  Pets
* Add/Remove party members
* Teleport Party To You
* Run Perception Check
* ToggleTabHighlightsMode is ported from Spacehamster's awesome Kingdom Resolution Mod for
  Kingmaker https://www.nexusmods.com/pathfinderkingmaker/mods/36 based on code originally by fireundubh

### Ver 1.0.0

* Search and entire blueprint catalog for feats, features, items and more
* Browse party members, level up, mythic level up, modify stats
* Browse and remove features by party member (back up before using)
* Various cheats based on console commands

To use search type a string into the search field at the bottom and hit enter or click the search button. At first you
have to wait 10 seconds or so for the blueprints to load but after that, it is fast. You choose a category with the
provided toolbar.

Search results will offer you actions such as adding a feature or item.

### Install & Use

1. Install the mod using Modfinder﻿ or extract the archive to your game's mod folder (e.g. 
   `C:\Users\<YourUser>\AppData\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\ToyBox`).
1. Start the game and load a save or start a new save (most of the mod's functions can't accessed from the main menu).
1. Open the Unity Mod Manager﻿ by pressing CTRL + F10.
1. Adjust the settings in the mod's menu

### Development Setup

1. Install ToyBox mod into your game via Unity Mod Manager
2. Clone the git repo
3. Build the solution and it will automatically build and install into the mod folder in the game

### Acknowledgments

* **ArcaneTrixter**for many awesome improvements and bug fixes
* **fire**& **m0nster**for lots of awesome code from bag of tricks
* [Truinto](https://github.com/cabarius/ToyBox/issues?q=is%3Apr+author%3ATruinto),**Delth, Aphelion, fire** for great
  contributions to the ToyBox project
* **Owlcat Games** - for making fun and amazing games
* **Paizo** - for carrying the D20 3.5 torch
* Pathfinder Wrath of The Righteous Discord channel members
    * **@Spacehamster** - awesome tutorials and taking time to teach me modding WoTR, and letting me port stuff from
      Kingdom Resolution Mod
    * **@m0nster** - for giving me permission to port stuff from Back of Tricks
    * **@Vek17, @Bubbles, @Balkoth, @swizzlewizzle** and the rest of our great Discord modding community - help, moral
      support and just general awesomeness
    * **@m0nster, @Hsinyu, @fireundubh** for Bag of Tricks which inspired me to get into modding WoTR because I missed
      this mod so much
* PS: Learn to mod Kingmaker Games at
  Spacehamster's [Modding Wiki](https://github.com/spacehamster/OwlcatModdingWiki/wiki/Beginner-Guide )
* Come visit the authors on the [Owlcat Discord](https://discord.gg/owlcat)﻿


### License: MIT

Copyright <2025> ADDB
Copyright <2021> Narria (github user Cabarius)

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated
documentation files (the "Software"), to deal in the Software without restriction, including without limitation the
rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit
persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the
Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE
WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
