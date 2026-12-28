using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemonTidesAP.Helpers;

public static class TrackerHelper
{
    public static Dictionary<string, string> NamesToIDs = new()
    {
        { "Shipwreck Reef", "Narrative_Ruins_0_Tutorial" },
        { "Radio Towers FM", "Level_Ruins_1_RadioTowers" },
        { "Lokitana Smuggler's Den", "Level_Ruins_2_WarehouseIsland" },
        { "Lofty Highways", "Level_Ruins_3_HighwaySkies" },
        { "Stacked Outpost", "Level_Ruins_4_Outpost" },
        { "Sunken Neighborhood", "Level_Ruins_5_SunkenNeighborhood" },
        { "Industrial Nest", "Level_Ruins_6_ChumNest" },
        { "Split Islands", "Level_Ruins_7_GrassyPillars" },
        { "Trading Outpost", "Level_Ruins_8_TradePost" },
        { "Gearserker Junction", "Level_Ruins_9_GearserkerArena" },
        { "Merchant's Fleet", "Narrative_Ruins_1_MerchantShips" },
        { "Runa's Village", "Level_Ruins_10_Runa" },
        { "Crow's Nest", "Narrative_Ruins_2_CrowsNest" },
        { "Vindra's Mills", "Level_Ruins_11_Windmills" },
        { "Stiltsville Ruins", "Narrative_Ruins_3_VillageRuins" },
        { "Jester's Minery", "Level_Ruins_12_Jester1" },
        { "Wrecked Fleet", "Narrative_Ruins_4_RagnarFlashback1" },
        { "Jester's Juicery", "Level_Ruins_13_Jester2" },
        { "Traveling Mask Shop", "Narrative_Ruins_5_MaskShip" },
        { "Hostile Crow's Nest", "Narrative_Ruins_6_CrowsNestHostile" },
        { "Jester's Leviathan", "Level_Ruins_14_Jester3" },
        { "Campsite", "Narrative_Ruins_7_Campsite" },
        { "Dissolving Tower", "Micro_Ruins_1_InvisibleTower" },
        { "Gravity Well", "Micro_Ruins_2_GravityWell" },
        { "Baby Storage", "Micro_Ruins_3_BabyRescue" },
        { "Shipwreck Twins", "Micro_Ruins_4_Shipwreck" },
        { "Blessed Optica", "Level_Ruins_15_Optica" },
        { "Altar of Hands", "Micro_Ruins_5_HandAltar" },
        { "King's Landing", "Narrative_Frigid_0_FirstLanding" },
        { "Slippery Slope", "Micro_Frigid_1_IceSlide" },
        { "Shiverbeaks Runa's Cannon", "Narrative_Frigid_1_RunaCannon" },
        { "Tridentarius Gearserkium", "Level_Frigid_1_Tridentarius" },
        { "Frosty Bait", "Level_Frigid_2_Glacier1" },
        { "Snowstorm Station", "Level_Frigid_4_Snowstorm" },
        { "Red Forest", "Level_Frigid_3_Tundra1" },
        { "Shivering Mask Shop", "Narrative_Frigid_2_MaskShip" },
        { "Northern Lighthouse", "Level_Frigid_5_Lighthouse" },
        { "Kappernian Springs", "Narrative_Frigid_3_KappernianSprings" },
        { "Arctic Eden", "Level_Frigid_6_FrozenJungle" },
        { "Abandoned Barrack", "Micro_Frigid_2_Collapse" },
        { "Optica Festival", "Level_Frigid_7_Optica" },
        { "Frostown Ruins", "Level_Frigid_8_RuinedVillage" },
        { "Dunkelwald", "Level_Frigid_9_TracyIsland" },
        { "Lonely Glacier", "Level_Frigid_10_Glacier2" },
        { "Frost Burg", "Level_Frigid_11_Tundra2Burg" },
        { "The Crooked Crow", "Level_Frigid_12_GhostShip" },
        { "Blazing Bonanza", "Level_Frigid_13_Volcano1" },
        { "Giant's Fire", "Level_Frigid_14_Volcano2" },
        { "Logtown", "Level_Frigid_15_Village" },
        { "Freezing Crow's Nest", "Narrative_Frigid_4_CrowsNest" },
        { "Abandoned Home", "Narrative_Frigid_5_RagnarFlashback2" },
        { "Rotund Ice", "Micro_Frigid_3_Iceball" },
        { "Laser Marathon", "Micro_Frigid_4_LaserChallenge" },
        { "Destroyed Crow's Nest", "Narrative_Frigid_6_HostileCrowsNest" },
        { "Night Sight", "Micro_Frigid_5_NightTrick" },
        { "Thuintir Runa's Cannon ", "Narrative_Golden_1_RunaCannon2" },
        { "Golden Mask Shop", "Narrative_Golden_2_MaskShip" },
        { "Aurum Mine", "Level_Golden_1_Mines" },
        { "Fungal Depths", "Level_Golden_2_BlueCaves" },
        { "Skull Sceal", "Level_Golden_3_Skullhole" },
        { "Uisge Whirlpool", "Level_Golden_4_Whirlpool" },
        { "Sgudal Ruins", "Level_Golden_5_SewerRuins" },
        { "Bhaile Ruins", "Level_Golden_6_ModernRuins" },
        { "Subway Ascension", "Level_Golden_7_FloatingRuins1" },
        { "Heavenly Aqueducts", "Level_Golden_8_FloatingRuins2" },
        { "Shroomfall", "Level_Golden_9_BrokenMushroom" },
        { "Chronia Cyclone", "Level_Golden_10_Cyclone" },
        { "Dueling Grounds", "Micro_Golden_1_Boss" },
        { "Avian Gaol", "Level_Golden_11_BirdGaol" },
        { "Flooded Manachainn", "Level_Golden_12_FloodedMonastery" },
        { "Slocfall", "Level_Golden_13_VerticalCaves" },
        { "Drained Urbs", "Level_Golden_14_CitySewer" },
        { "Tartar Village", "Level_Golden_15_MushroomVillage" },
        { "Golden Inneal", "Micro_Golden_2_GearserkerMine" },
        { "Golden Crow's Nest", "Narrative_Golden_3_CrowsNest" },
        { "Crooked Crow's Nest", "Narrative_Golden_4_CrowsNestHostile" },
        { "DK's Curse", "Micro_Golden_3_DKChallenge" },
        { "Twisting Barrels", "Micro_Golden_4_Barrels" },
        { "Naval Conflict", "Micro_Golden_5_ShipBattle" },
        { "Thuintir Smuggler's Den", "Narrative_Golden_5_SmugglersCave" },
        { "Memory Cladh", "Narrative_Golden_6_RagnarFlashback3" },
        { "Ragnar's Castle", "Level_Special_RagnarCastle" },
        { "Vindra's Skies", "Level_Special_VindraSkies" },
        { "Frozen Gears", "Micro_Frigid_6_GearserkerIce" },
    };

    public static Dictionary<string, string> IDstoNames = new()
    {
        { "Narrative_Ruins_0_Tutorial", "Shipwreck Reef" },
        { "Level_Ruins_1_RadioTowers", "Radio Towers FM" },
        { "Level_Ruins_2_WarehouseIsland", "Lokitana Smuggler's Den" },
        { "Level_Ruins_3_HighwaySkies", "Lofty Highways" },
        { "Level_Ruins_4_Outpost", "Stacked Outpost" },
        { "Level_Ruins_5_SunkenNeighborhood", "Sunken Neighborhood" },
        { "Level_Ruins_6_ChumNest", "Industrial Nest" },
        { "Level_Ruins_7_GrassyPillars", "Split Islands" },
        { "Level_Ruins_8_TradePost", "Trading Outpost" },
        { "Level_Ruins_9_GearserkerArena", "Gearserker Junction" },
        { "Narrative_Ruins_1_MerchantShips", "Merchant's Fleet" },
        { "Level_Ruins_10_Runa", "Runa's Village" },
        { "Narrative_Ruins_2_CrowsNest", "Crow's Nest" },
        { "Level_Ruins_11_Windmills", "Vindra's Mills" },
        { "Narrative_Ruins_3_VillageRuins", "Stiltsville Ruins" },
        { "Level_Ruins_12_Jester1", "Jester's Minery" },
        { "Narrative_Ruins_4_RagnarFlashback1", "Wrecked Fleet" },
        { "Level_Ruins_13_Jester2", "Jester's Juicery" },
        { "Narrative_Ruins_5_MaskShip", "Traveling Mask Shop" },
        { "Narrative_Ruins_6_CrowsNestHostile", "Hostile Crow's Nest" },
        { "Level_Ruins_14_Jester3", "Jester's Leviathan" },
        { "Narrative_Ruins_7_Campsite", "Campsite" },
        { "Micro_Ruins_1_InvisibleTower", "Dissolving Tower" },
        { "Micro_Ruins_2_GravityWell", "Gravity Well" },
        { "Micro_Ruins_3_BabyRescue", "Baby Storage" },
        { "Micro_Ruins_4_Shipwreck", "Shipwreck Twins" },
        { "Level_Ruins_15_Optica", "Blessed Optica" },
        { "Micro_Ruins_5_HandAltar", "Altar of Hands" },
        { "Narrative_Frigid_0_FirstLanding", "King's Landing" },
        { "Micro_Frigid_1_IceSlide", "Slippery Slope" },
        { "Narrative_Frigid_1_RunaCannon", "Shiverbeaks Runa's Cannon" },
        { "Level_Frigid_1_Tridentarius", "Tridentarius Gearserkium" },
        { "Level_Frigid_2_Glacier1", "Frosty Bait" },
        { "Level_Frigid_4_Snowstorm", "Snowstorm Station" },
        { "Level_Frigid_3_Tundra1", "Red Forest" },
        { "Narrative_Frigid_2_MaskShip", "Shivering Mask Shop" },
        { "Level_Frigid_5_Lighthouse", "Northern Lighthouse" },
        { "Narrative_Frigid_3_KappernianSprings", "Kappernian Springs" },
        { "Level_Frigid_6_FrozenJungle", "Arctic Eden" },
        { "Micro_Frigid_2_Collapse", "Abandoned Barrack" },
        { "Level_Frigid_7_Optica", "Optica Festival" },
        { "Level_Frigid_8_RuinedVillage", "Frostown Ruins" },
        { "Level_Frigid_9_TracyIsland", "Dunkelwald" },
        { "Level_Frigid_10_Glacier2", "Lonely Glacier" },
        { "Level_Frigid_11_Tundra2Burg", "Frost Burg" },
        { "Level_Frigid_12_GhostShip", "The Crooked Crow" },
        { "Level_Frigid_13_Volcano1", "Blazing Bonanza" },
        { "Level_Frigid_14_Volcano2", "Giant's Fire" },
        { "Level_Frigid_15_Village", "Logtown" },
        { "Narrative_Frigid_4_CrowsNest", "Freezing Crow's Nest" },
        { "Narrative_Frigid_5_RagnarFlashback2", "Abandoned Home" },
        { "Micro_Frigid_3_Iceball", "Rotund Ice" },
        { "Micro_Frigid_4_LaserChallenge", "Laser Marathon" },
        { "Narrative_Frigid_6_HostileCrowsNest", "Destroyed Crow's Nest" },
        { "Micro_Frigid_5_NightTrick", "Night Sight" },
        { "Narrative_Golden_1_RunaCannon2", "Thuintir Runa's Cannon " },
        { "Narrative_Golden_2_MaskShip", "Golden Mask Shop" },
        { "Level_Golden_1_Mines", "Aurum Mine" },
        { "Level_Golden_2_BlueCaves", "Fungal Depths" },
        { "Level_Golden_3_Skullhole", "Skull Sceal" },
        { "Level_Golden_4_Whirlpool", "Uisge Whirlpool" },
        { "Level_Golden_5_SewerRuins", "Sgudal Ruins" },
        { "Level_Golden_6_ModernRuins", "Bhaile Ruins" },
        { "Level_Golden_7_FloatingRuins1", "Subway Ascension" },
        { "Level_Golden_8_FloatingRuins2", "Heavenly Aqueducts" },
        { "Level_Golden_9_BrokenMushroom", "Shroomfall" },
        { "Level_Golden_10_Cyclone", "Chronia Cyclone" },
        { "Micro_Golden_1_Boss", "Dueling Grounds" },
        { "Level_Golden_11_BirdGaol", "Avian Gaol" },
        { "Level_Golden_12_FloodedMonastery", "Flooded Manachainn" },
        { "Level_Golden_13_VerticalCaves", "Slocfall" },
        { "Level_Golden_14_CitySewer", "Drained Urbs" },
        { "Level_Golden_15_MushroomVillage", "Tartar Village" },
        { "Micro_Golden_2_GearserkerMine", "Golden Inneal" },
        { "Narrative_Golden_3_CrowsNest", "Golden Crow's Nest" },
        { "Narrative_Golden_4_CrowsNestHostile", "Crooked Crow's Nest" },
        { "Micro_Golden_3_DKChallenge", "DK's Curse" },
        { "Micro_Golden_4_Barrels", "Twisting Barrels" },
        { "Micro_Golden_5_ShipBattle", "Naval Conflict" },
        { "Narrative_Golden_5_SmugglersCave", "Thuintir Smuggler's Den" },
        { "Narrative_Golden_6_RagnarFlashback3", "Memory Cladh" },
        { "Level_Special_RagnarCastle", "Ragnar's Castle" },
        { "Level_Special_VindraSkies", "Vindra's Skies" },
        { "Micro_Frigid_6_GearserkerIce", "Frozen Gears" },
    };

    public static Dictionary<string, (float x, float y, float radius)> MarkerData = new()
    {
        { "Radio Towers FM", (446.15f, -5338.46f, 20f) },
        { "Lokitana Smuggler's Den", (-692.30f, -2307.69f, 20f) },
        { "Lofty Highways", (-2753.84f, -3969.23f, 20f) },
        { "Stacked Outpost", (1261.53f, -4338.46f, 20f) },
        { "Sunken Neighborhood", (-369.23f, -3876.92f, 20f) },
        { "Industrial Nest", (-2384.61f, -1938.46f, 20f) },
        { "Split Islands", (2000.00f, -5753.84f, 20f) },
        { "Trading Outpost", (-1569.23f, -5584.61f, 20f) },
        { "Gearserker Junction", (2353.84f, -2661.53f, 20f) },
        { "Merchant's Fleet", (-3323.07f, -5830.76f, 20f) },
        { "Runa's Village", (1230.76f, -1646.15f, 20f) },
        { "Crow's Nest", (-353.84f, -6030.76f, 20f) },
        { "Vindra's Mills", (4861.53f, -3569.23f, 30f) },
        { "Stiltsville Ruins", (2676.92f, -3876.92f, 20f) },
        { "Jester's Minery", (-4753.84f, -4215.38f, 40f) },
        { "Wrecked Fleet", (-3000.00f, -2876.92f, 20f) },
        { "Jester's Juicery", (3492.30f, -5092.30f, 20f) },
        { "Traveling Mask Shop", (2092.30f, -3507.69f, 20f) },
        { "Hostile Crow's Nest", (-2938.46f, -4953.84f, 20f) },
        { "Jester's Leviathan", (3707.69f, -1892.30f, 40f) },
        { "Campsite", (2461.53f, -4661.53f, 20f) },
        { "Dissolving Tower", (1276.92f, -3138.46f, 20f) },
        { "Gravity Well", (-1169.23f, -1046.15f, 20f) },
        { "Baby Storage", (3384.61f, -3184.61f, 20f) },
        { "Shipwreck Twins", (-1830.76f, -3000.00f, 20f) },
        { "Blessed Optica", (-4276.92f, -2030.76f, 20f) },
        { "Altar of Hands", (-1830.76f, -4400.00f, 20f) },
        { "King's Landing", (-5600.00f, 3815.38f, 20f) },
        { "Slippery Slope", (-4215.38f, 4692.30f, 20f) },
        { "Shiverbeaks Runa's Cannon", (-4107.69f, 1000.00f, 20f) },
        { "Tridentarius Gearserkium", (-2723.07f, 2107.69f, 30f) },
        { "Frosty Bait", (-6892.30f, 2400.00f, 20f) },
        { "Snowstorm Station", (-6030.76f, -46.15f, 30f) },
        { "Red Forest", (-4123.07f, 3353.84f, 20f) },
        { "Shivering Mask Shop", (-1446.15f, 2738.46f, 20f) },
        { "Northern Lighthouse", (-2815.38f, 6830.76f, 20f) },
        { "Kappernian Springs", (-2276.92f, 4061.53f, 20f) },
        { "Arctic Eden", (-5230.76f, 1953.84f, 20f) },
        { "Abandoned Barrack", (-6700.00f, 1258.06f, 20f) },
        { "Optica Festival", (-5446.15f, 5030.76f, 20f) },
        { "Frostown Ruins", (-2969.23f, 369.23f, 20f) },
        { "Dunkelwald", (-1276.92f, 6676.92f, 30f) },
        { "Lonely Glacier", (-4907.69f, 523.07f, 20f) },
        { "Frost Burg", (-1323.07f, 876.92f, 20f) },
        { "The Crooked Crow", (-2200.00f, 5661.53f, 20f) },
        { "Blazing Bonanza", (-7169.23f, -1092.30f, 20f) },
        { "Giant's Fire", (-4246.15f, -184.61f, 20f) },
        { "Logtown", (-738.46f, 3507.69f, 20f) },
        { "Freezing Crow's Nest", (-800.00f, 1969.23f, 20f) },
        { "Abandoned Home", (-3353.84f, 5615.38f, 20f) },
        { "Rotund Ice", (-7384.61f, 384.61f, 20f) },
        { "Laser Marathon", (-4615.38f, 5846.15f, 20f) },
        { "Destroyed Crow's Nest", (-6769.23f, 3630.76f, 20f) },
        { "Night Sight", (-1000.00f, 5307.69f, 20f) },
        { "Thuintir Runa's Cannon", (5938.46f, 4569.23f, 20f) },
        { "Golden Mask Shop", (3000.00f, 1415.38f, 20f) },
        { "Aurum Mine", (2030.76f, 3723.07f, 20f) },
        { "Fungal Depths", (3184.61f, 2676.92f, 20f) },
        { "Skull Sceal", (6676.92f, 2261.53f, 30f) },
        { "Uisge Whirlpool", (3446.15f, 4246.15f, 20f) },
        { "Sgudal Ruins", (4476.92f, 5446.15f, 20f) },
        { "Bhaile Ruins", (4384.61f, 1153.84f, 20f) },
        { "Subway Ascension", (1138.46f, 7061.53f, 20f) },
        { "Heavenly Aqueducts", (1061.53f, 5246.15f, 20f) },
        { "Shroomfall", (7030.76f, -784.61f, 20f) },
        { "Chronia Cyclone", (5292.30f, -369.23f, 30f) },
        { "Dueling Grounds", (5676.92f, 1000.00f, 20f) },
        { "Avian Gaol", (4707.69f, 2646.15f, 20f) },
        { "Flooded Manachainn", (3076.92f, 200.00f, 20f) },
        { "Slocfall", (1753.84f, 1061.53f, 20f) },
        { "Drained Urbs", (7507.69f, 815.38f, 20f) },
        { "Tartar Village", (2769.23f, 5492.30f, 20f) },
        { "Golden Inneal", (738.46f, 3000.00f, 20f) },
        { "Golden Crow's Nest", (707.69f, 1876.92f, 20f) },
        { "Crooked Crow's Nest", (3584.61f, 6476.92f, 20f) },
        { "DK's Curse", (2553.84f, 6784.61f, 20f) },
        { "Twisting Barrels", (676.92f, 3861.53f, 20f) },
        { "Naval Conflict", (1753.84f, 2400.00f, 20f) },
        { "Thuintir Smuggler's Den", (4907.69f, 3876.92f, 20f) },
        { "Memory Cladh", (6338.46f, 430.76f, 20f) },
        { "Frozen Gears", (-3861.53f, 6492.30f, 20f) }
    };

    public static Dictionary<string, bool> MarkerActive = new()
    {
        { "Shipwreck Reef", false },
        { "Radio Towers FM", false },
        { "Lokitana Smuggler's Den", false },
        { "Lofty Highways", false },
        { "Stacked Outpost", false },
        { "Sunken Neighborhood", false },
        { "Industrial Nest", false },
        { "Split Islands", false },
        { "Trading Outpost", false },
        { "Gearserker Junction", false },
        { "Merchant's Fleet", false },
        { "Runa's Village", false },
        { "Crow's Nest", false },
        { "Vindra's Mills", false },
        { "Stiltsville Ruins", false },
        { "Jester's Minery", false },
        { "Wrecked Fleet", false },
        { "Jester's Juicery", false },
        { "Traveling Mask Shop", false },
        { "Hostile Crow's Nest", false },
        { "Jester's Leviathan", false },
        { "Campsite", false },
        { "Dissolving Tower", false },
        { "Gravity Well", false },
        { "Baby Storage", false },
        { "Shipwreck Twins", false },
        { "Blessed Optica", false },
        { "Altar of Hands", false },
        { "King's Landing", false },
        { "Slippery Slope", false },
        { "Shiverbeaks Runa's Cannon", false },
        { "Tridentarius Gearserkium", false },
        { "Frosty Bait", false },
        { "Snowstorm Station", false },
        { "Red Forest", false },
        { "Shivering Mask Shop", false },
        { "Northern Lighthouse", false },
        { "Kappernian Springs", false },
        { "Arctic Eden", false },
        { "Abandoned Barrack", false },
        { "Optica Festival", false },
        { "Frostown Ruins", false },
        { "Dunkelwald", false },
        { "Lonely Glacier", false },
        { "Frost Burg", false },
        { "The Crooked Crow", false },
        { "Blazing Bonanza", false },
        { "Giant's Fire", false },
        { "Logtown", false },
        { "Freezing Crow's Nest", false },
        { "Abandoned Home", false },
        { "Rotund Ice", false },
        { "Laser Marathon", false },
        { "Destroyed Crow's Nest", false },
        { "Night Sight", false },
        { "Thuintir Runa's Cannon", false },
        { "Golden Mask Shop", false },
        { "Aurum Mine", false },
        { "Fungal Depths", false },
        { "Skull Sceal", false },
        { "Uisge Whirlpool", false },
        { "Sgudal Ruins", false },
        { "Bhaile Ruins", false },
        { "Subway Ascension", false },
        { "Heavenly Aqueducts", false },
        { "Shroomfall", false },
        { "Chronia Cyclone", false },
        { "Dueling Grounds", false },
        { "Avian Gaol", false },
        { "Flooded Manachainn", false },
        { "Slocfall", false },
        { "Drained Urbs", false },
        { "Tartar Village", false },
        { "Golden Inneal", false },
        { "Golden Crow's Nest", false },
        { "Crooked Crow's Nest", false },
        { "DK's Curse", false },
        { "Twisting Barrels", false },
        { "Naval Conflict", false },
        { "Thuintir Smuggler's Den", false },
        { "Memory Cladh", false },
        { "Frozen Gears", false }
    };

    public static Dictionary<string, Func<bool>> CheckLogic = new()
    {
        { "Radio Towers FM Radio", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Radio Towers FM Rings", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },

        { "Smuggler's Den Roof Chest", () => InventoryInfo.Has("Boost") },
        { "Smuggler's Den Rings", () => true },
        { "Smuggler's Den Chest Crane", () => InventoryInfo.Has("Boost") },

        { "Lofty Highways Race", () => InventoryInfo.Has("Snake Form") && InventoryInfo.Has("Boost") },
        { "Lofty Highways Gearserker", () => InventoryInfo.Has("Boost") },

        { "Stacked Outpost Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Stacked Outpost Mr. Mint", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Stacked Outpost Rings", () => true },

        { "Sunken Neighborhood Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Sunken Neighborhood Mr. Mint", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Sunken Neighborhood Gear Bits", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },

        { "Industrial nest Chest", () => InventoryInfo.Has("Boost") },
        { "Industrial nest Kappernian Baby", () => InventoryInfo.Has("Boost") },

        { "Split Islands Chest", () => InventoryInfo.Has("Boost") },
        { "Split Islands Key Chest", () => InventoryInfo.Has("Boost") },
        { "Split Islands Goop Crystal", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },

        { "Trading Outpost Rings", () => true },
        { "Trading Outpost Chest", () => InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },

        { "Gearserker Junction Chest", () => InventoryInfo.Has("Boost") },
        { "Gearserker Junction Gearserker", () => InventoryInfo.Has("Boost") },

        { "Merchant's Fleet Lever Chest", () => true },
        { "Merchant's Fleet Chest", () => InventoryInfo.Has("Boost") },

        { "Runa's Village Lever Chest", () => true },
        { "Runa's Village Kappa Baby", () => true },

        { "Vindra's Mills Fix Windmill", () => InventoryInfo.Has("Snake Form") && InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Vindra's Mills Key Chest", () => InventoryInfo.Has("Snake Form") && InventoryInfo.Has("Boost") },
        { "Vindra's Mills Mr. Mint", () => InventoryInfo.Has("Snake Form") && InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },

        { "Stiltsville Ruins Rescue Kid", () => true },

        { "Jester's Minery Minery Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Jester's Minery Mr. Mint", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Jester's Minery Rings", () => InventoryInfo.Has("Snake Form") || InventoryInfo.Has("Boost") },

        { "Jester's Juicery Juicery Chest", () => InventoryInfo.Has("Boost") },
        { "Jester's Juicery Gearserker", () => InventoryInfo.Has("Boost") },

        { "Jester's Leviathan Leviathan Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Jester's Leviathan Gear Bits", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },

        { "Dissolving Tower Chest", () => InventoryInfo.Has("Boost") },
        { "Gravity Well Chest", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },

        { "Baby Storage Kappa Baby", () => InventoryInfo.Has("Boost") },
        { "Shipwreck Twins Combat", () => InventoryInfo.Has("Boost") },

        { "Blessed Optica Chest", () => InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Boost") },
        { "Blessed Optica Mr. Mint", () => InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Boost") },
        { "Blessed Optica Key Chest", () => InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Boost") },

        { "Altar of Hands Chest", () => true },

        { "Jester", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Slippery Slope Rings", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },

        { "Tridentarius Gearserkium Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },
        { "Tridentarius Gearserkium Gearserker", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },

        { "Frosty Bait Chest", () => InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Frosty Bait Rings", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Frosty Bait Gear Bits", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },

        { "Snowstorm Station Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },
        { "Snowstorm Station Gear Bits", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },

        { "Red Forest Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },
        { "Red Forest Drone", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },
        { "Red Forest Kappa Baby", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },

        { "Kappernian Springs Chest", () => InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Kappernian Springs Save All Babies", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") && InventoryInfo.Has("Snake Form") },

        { "Arctic Eden Chest", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Snake Form") },
        { "Arctic Eden Rings", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Snake Form") },

        { "Abandoned Barrack Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },

        { "Optica Festival Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },
        { "Optica Festival Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") && InventoryInfo.Has("Bat Form") },

        { "Frostown Ruins Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },
        { "Frostown Ruins Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },
        { "Frostown Ruins Gearserker", () => InventoryInfo.Has("Boost") },

        { "Dunkelwald Creature Chest", () => InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Dunkelwald Orange Chest", () => InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Dunkelwald Mr. Mint", () => InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Dunkelwald Rings", () => InventoryInfo.Has("Boost") },

        { "Lonely Glacier Radio", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },
        { "Lonely Glacier Drone", () => InventoryInfo.Has("Boost") },

        { "Frost Burg Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },
        { "Frost Burg Rings", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") && InventoryInfo.Has("Snake Form") },
        { "Frost Burg Kappa Baby", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },

        { "The Crooked Crow Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },

        { "Blazing Bonanza Rings", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Blazing Bonanza Kappa Baby", () => true },

        { "Giant's Fire Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Giant's Fire Drone Rings", () => true },

        { "Logtown High Chest", () => InventoryInfo.Has("Bat Form") },
        { "Logtown Well Chest", () => true },

        { "Rotund Ice Rings", () => InventoryInfo.Has("Spin Form") || (InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form")) },

        { "Laser Marathon Laser Challenge", () => true },
        { "Night Sight Chest", () => true },

        { "Frozen Gears Gearserker", () => InventoryInfo.Has("Boost") },
        { "Tridentarius", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },

        { "Aurum Mine Chest", () => true },
        { "Aurum Mine Mr. Mint", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Aurum Mine Rat", () => true },

        { "Fungal Depths Surface Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Fungal Depths Altar Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Fungal Depths Ghost", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Spin Form") },

        { "Skull Sceal Chest", () => InventoryInfo.Has("Boost") },
        { "Skull Sceal Combat", () => InventoryInfo.Has("Boost") },
        { "Skull Sceal Gear Bits", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },

        { "Uisge Whirlpool Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Uisge Whirlpool Gear Bits", () => true },

        { "Sgudal Ruins Rings", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Snake Form") },
        { "Sgudal Ruins Mr. Mint", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },
        { "Sgudal Ruins Kappa Baby", () => true },

        { "Bhaile Ruins Peak Chest", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },
        { "Bhaile Ruins Building Chest", () => InventoryInfo.Has("Boost") },
        { "Bhaile Ruins Gearserker", () => InventoryInfo.Has("Boost") },

        { "Subway Ascension Race", () => InventoryInfo.Has("Snake Form") && InventoryInfo.Has("Bat Form") },
        { "Subway Ascension Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Snake Form") && InventoryInfo.Has("Bat Form") },

        { "Heavenly Aqueducts Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") && InventoryInfo.Has("Snake Form") },
        { "Heavenly Aqueducts Gear Bits", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") && InventoryInfo.Has("Snake Form") },

        { "Shroomfall Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Shroomfall Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Shroomfall Rat", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },

        { "Chronia Cyclone Chest", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },

        { "Avian Gaol Free Lokians", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Avian Gaol Mr. Mint", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Avian Gaol Gearserker", () => InventoryInfo.Has("Boost") },

        { "Flooded Manachainn Bells", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") && InventoryInfo.Has("Spin Form") },
        { "Flooded Manachainn Kappa Baby", () => true },

        { "Slocfall Ghost", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Drained Urbs Gear Bits", () => InventoryInfo.Has("Boost") && InventoryInfo.Has("Bat Form") },
        { "Drained Urbs Rat", () => InventoryInfo.Has("Boost") },

        { "Tartar Village Combat", () => InventoryInfo.Has("Boost") },
        { "Tartar Village Kappa Baby", () => InventoryInfo.Has("Boost") || InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form") },

        { "Golden Inneal Gearserker", () => InventoryInfo.Has("Boost") },

        { "DK's Curse Chest", () => InventoryInfo.Has("Bat Form") },

        { "Twisting Barrels Chest", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) },

        { "Roc", () => InventoryInfo.Has("Boost") && (InventoryInfo.Has("Bat Form") || InventoryInfo.Has("Spin Form")) }
    };

    public static Dictionary<string, Dictionary<string, Dictionary<string, Func<bool>>>> CheckStructure = new()
    {
        ["Lokitana"] = new()
        {
            ["Shipwreck Reef"] = new(),
            ["Lokitana Smuggler's Den"] = GetChecks(
            "Smuggler's Den Roof Chest",
            "Smuggler's Den Rings",
            "Smuggler's Den Chest Crane"
        ),
            ["Radio Towers FM"] = GetChecks(
            "Radio Towers FM Radio",
            "Radio Towers FM Rings"
        ),
            ["Lofty Highways"] = GetChecks(
            "Lofty Highways Race",
            "Lofty Highways Gearserker"
        ),
            ["Stacked Outpost"] = GetChecks(
            "Stacked Outpost Chest",
            "Stacked Outpost Mr. Mint",
            "Stacked Outpost Rings"
        ),
            ["Sunken Neighborhood"] = GetChecks(
            "Sunken Neighborhood Chest",
            "Sunken Neighborhood Mr. Mint",
            "Sunken Neighborhood Gear Bits"
        ),
            ["Industrial Nest"] = GetChecks(
            "Industrial nest Chest",
            "Industrial nest Kappernian Baby"
        ),
            ["Split Islands"] = GetChecks(
            "Split Islands Chest",
            "Split Islands Key Chest",
            "Split Islands Goop Crystal"
        ),
            ["Trading Outpost"] = GetChecks(
            "Trading Outpost Rings",
            "Trading Outpost Chest"
        ),
            ["Gearserker Junction"] = GetChecks(
            "Gearserker Junction Chest",
            "Gearserker Junction Gearserker"
        ),
            ["Merchant's Fleet"] = GetChecks(
            "Merchant's Fleet Lever Chest",
            "Merchant's Fleet Chest"
        ),
            ["Runa's Village"] = GetChecks(
            "Runa's Village Lever Chest",
            "Runa's Village Kappa Baby"
        ),
            ["Crow's Nest"] = new(),
            ["Vindra's Mills"] = GetChecks(
            "Vindra's Mills Fix Windmill",
            "Vindra's Mills Key Chest",
            "Vindra's Mills Mr. Mint"
        ),
            ["Stiltsville Ruins"] = GetChecks(
            "Stiltsville Ruins Rescue Kid"
        ),
            ["Jester's Minery"] = GetChecks(
            "Jester's Minery Minery Chest",
            "Jester's Minery Mr. Mint",
            "Jester's Minery Rings",
            "Jester"
        ),
            ["Wrecked Fleet"] = new(),
            ["Jester's Juicery"] = GetChecks(
            "Jester's Juicery Juicery Chest",
            "Jester's Juicery Gearserker",
            "Jester"
        ),
            ["Traveling Mask Shop"] = new(),
            ["Hostile Crow's Nest"] = new(),
            ["Jester's Leviathan"] = GetChecks(
            "Jester's Leviathan Leviathan Chest",
            "Jester's Leviathan Gear Bits",
            "Jester"
        ),
            ["Campsite"] = new(),
            ["Dissolving Tower"] = GetChecks(
            "Dissolving Tower Chest"
        ),
            ["Gravity Well"] = GetChecks(
            "Gravity Well Chest"
        ),
            ["Baby Storage"] = GetChecks(
            "Baby Storage Kappa Baby"
        ),
            ["Shipwreck Twins"] = GetChecks(
            "Shipwreck Twins Combat"
        ),
            ["Blessed Optica"] = GetChecks(
            "Blessed Optica Chest",
            "Blessed Optica Mr. Mint",
            "Blessed Optica Key Chest"
        ),
            ["Altar of Hands"] = GetChecks(
            "Altar of Hands Chest"
        ),
            ["King's Landing"] = new()
        },

        ["Shiverbeaks"] = new()
        {
            ["Slippery Slope"] = GetChecks("Slippery Slope Rings"),
            ["Shiverbeaks Runa's Cannon"] = new(),
            ["Tridentarius Gearserkium"] = GetChecks(
            "Tridentarius Gearserkium Mr. Mint",
            "Tridentarius Gearserkium Gearserker"
        ),
            ["Frosty Bait"] = GetChecks(
            "Frosty Bait Chest",
            "Frosty Bait Rings",
            "Frosty Bait Gear Bits"
        ),
            ["Snowstorm Station"] = GetChecks(
            "Snowstorm Station Mr. Mint",
            "Snowstorm Station Gear Bits"
        ),
            ["Red Forest"] = GetChecks(
            "Red Forest Chest",
            "Red Forest Drone",
            "Red Forest Kappa Baby"
        ),
            ["Shivering Mask Shop"] = new(),
            ["Northern Lighthouse"] = new(),
            ["Kappernian Springs"] = GetChecks(
            "Kappernian Springs Chest",
            "Kappernian Springs Save All Babies"
        ),
            ["Arctic Eden"] = GetChecks(
            "Arctic Eden Chest",
            "Arctic Eden Rings"
        ),
            ["Abandoned Barrack"] = GetChecks("Abandoned Barrack Chest"),
            ["Optica Festival"] = GetChecks(
            "Optica Festival Chest",
            "Optica Festival Mr. Mint"
        ),
            ["Frostown Ruins"] = GetChecks(
            "Frostown Ruins Chest",
            "Frostown Ruins Mr. Mint",
            "Frostown Ruins Gearserker"
        ),
            ["Dunkelwald"] = GetChecks(
            "Dunkelwald Creature Chest",
            "Dunkelwald Orange Chest",
            "Dunkelwald Mr. Mint",
            "Dunkelwald Rings"
        ),
            ["Lonely Glacier"] = GetChecks(
            "Lonely Glacier Radio",
            "Lonely Glacier Drone"
        ),
            ["Frost Burg"] = GetChecks(
            "Frost Burg Chest",
            "Frost Burg Rings",
            "Frost Burg Kappa Baby"
        ),
            ["The Crooked Crow"] = GetChecks("The Crooked Crow Chest"),
            ["Blazing Bonanza"] = GetChecks(
            "Blazing Bonanza Rings",
            "Blazing Bonanza Kappa Baby"
        ),
            ["Giant's Fire"] = GetChecks(
            "Giant's Fire Chest",
            "Giant's Fire Drone Rings"
        ),
            ["Logtown"] = GetChecks(
            "Logtown High Chest",
            "Logtown Well Chest"
        ),
            ["Freezing Crow's Nest"] = new(),
            ["Abandoned Home"] = new(),
            ["Rotund Ice"] = GetChecks("Rotund Ice Rings"),
            ["Laser Marathon"] = GetChecks("Laser Marathon Laser Challenge"),
            ["Destroyed Crow's Nest"] = new(),
            ["Night Sight"] = GetChecks("Night Sight Chest"),
            ["Frozen Gears"] = GetChecks("Frozen Gears Gearserker"),
            ["Tridentarius"] = GetChecks("Tridentarius")
        },

        ["Thuintir"] = new()
        {
            ["Thuintir Runa's Cannon"] = new(),
            ["Golden Mask Shop"] = new(),
            ["Aurum Mine"] = GetChecks(
            "Aurum Mine Chest",
            "Aurum Mine Mr. Mint",
            "Aurum Mine Rat"
        ),
            ["Fungal Depths"] = GetChecks(
            "Fungal Depths Surface Chest",
            "Fungal Depths Altar Chest",
            "Fungal Depths Ghost"
        ),
            ["Skull Sceal"] = GetChecks(
            "Skull Sceal Chest",
            "Skull Sceal Combat",
            "Skull Sceal Gear Bits"
        ),
            ["Uisge Whirlpool"] = GetChecks(
            "Uisge Whirlpool Chest",
            "Uisge Whirlpool Gear Bits"
        ),
            ["Sgudal Ruins"] = GetChecks(
            "Sgudal Ruins Rings",
            "Sgudal Ruins Mr. Mint",
            "Sgudal Ruins Kappa Baby"
        ),
            ["Bhaile Ruins"] = GetChecks(
            "Bhaile Ruins Peak Chest",
            "Bhaile Ruins Building Chest",
            "Bhaile Ruins Gearserker"
        ),
            ["Subway Ascension"] = GetChecks(
            "Subway Ascension Race",
            "Subway Ascension Chest"
        ),
            ["Heavenly Aqueducts"] = GetChecks(
            "Heavenly Aqueducts Mr. Mint",
            "Heavenly Aqueducts Gear Bits"
        ),
            ["Shroomfall"] = GetChecks(
            "Shroomfall Chest",
            "Shroomfall Mr. Mint",
            "Shroomfall Rat"
        ),
            ["Chronia Cyclone"] = GetChecks("Chronia Cyclone Chest"),
            ["Dueling Grounds"] = GetChecks("Roc"),
            ["Avian Gaol"] = GetChecks(
            "Avian Gaol Free Lokians",
            "Avian Gaol Mr. Mint",
            "Avian Gaol Gearserker"
        ),
            ["Flooded Manachainn"] = GetChecks(
            "Flooded Manachainn Bells",
            "Flooded Manachainn Kappa Baby"
        ),
            ["Slocfall"] = GetChecks("Slocfall Ghost"),
            ["Drained Urbs"] = GetChecks(
            "Drained Urbs Gear Bits",
            "Drained Urbs Rat"
        ),
            ["Tartar Village"] = GetChecks(
            "Tartar Village Combat",
            "Tartar Village Kappa Baby"
        ),
            ["Golden Inneal"] = GetChecks("Golden Inneal Gearserker"),
            ["Golden Crow's Nest"] = new(),
            ["Crooked Crow's Nest"] = new(),
            ["DK's Curse"] = GetChecks("DK's Curse Chest"),
            ["Twisting Barrels"] = GetChecks("Twisting Barrels Chest"),
            ["Naval Conflict"] = new(),
            ["Thuintir Smuggler's Den"] = new(),
            ["Memory Cladh"] = new()
        },
    };

    public static List<RegionInfo> Regions = new List<RegionInfo>();
    public static List<IslandInfo> Islands = new List<IslandInfo>();
    public static Dictionary<string, CheckInfo> Checks = new Dictionary<string, CheckInfo>();
    public static bool Initialized = false;

    private static Dictionary<string, Func<bool>> GetChecks(params string[] names)
    {
        return names.ToDictionary(
            name => name,
            name => CheckLogic[name]
        );
    }

    public static void Initialize()
    {
        foreach(string region in CheckStructure.Keys)
        {
            RegionInfo region_info = new RegionInfo(region);
            Regions.Add(region_info);
            foreach(string island in CheckStructure[region].Keys)
            {
                IslandInfo island_info = new IslandInfo(island);
                Islands.Add(island_info);
                foreach (string check in CheckStructure[region][island].Keys)
                {
                    CheckInfo check_info = new CheckInfo(check, island_info, region_info);
                    Checks[check] = check_info;
                    check_info.CheckStatus();
                }
            }
        }
        Initialized = true;
        if (Core.Debug) Core.Logger.Msg("Tracker Initialization Complete");
    }

    public static void AddItem(string item_name)
    {
        if (!Initialized || !InventoryInfo.Inventory.ContainsKey(item_name)) return;
        InventoryInfo.Inventory[item_name] += 1;
        foreach(CheckInfo check in Checks.Values)
        {
            if(check.check_state == CheckState.Cant) check.CheckStatus();
        }
    }

    public static void CheckCompleted(string check_name)
    {
        if (!Initialized || !Checks.ContainsKey(check_name)) return;
        CheckInfo check = Checks[check_name];
        check.CheckDone();
        IslandInfo island = check.Island;
        bool still_available_checks = false;
        foreach(CheckInfo inst_check in island.check_list)
        {
            if(inst_check.check_state == CheckState.Able)
            {
                still_available_checks = true;
                break;
            }
        }
        MarkerActive[island.Name] = still_available_checks;
    }
}


public class RegionInfo
{
    public string Name { get; set; }
    public Func<bool> logic;

    public RegionInfo(string name)
    {
        Name = name;
        logic = () => { return InventoryInfo.Has($"Golden Gear:{SettingHelper.RegionGearCount[name]}"); };
        //Core.Logger.Msg($"Golden Gear:{SettingHelper.RegionGearCount[name]}");
    }
}

public class IslandInfo
{
    public string Name { get; set; }
    public Func<bool> logic;
    public List<CheckInfo> check_list = new List<CheckInfo>();

    public IslandInfo(string name)
    {
        Name = name;
        if (SettingHelper.SettingActive["Island Locking"])
        {
            logic = () => { return InventoryInfo.Has($"{name} Unlocked"); };
        } else
        {
            logic = () => { return true; };
        }
    }
}

public class CheckInfo
{
    public string Name { get; set; }
    public Func<bool> logic;
    public IslandInfo Island;
    public RegionInfo Region;
    public CheckState check_state = CheckState.Cant;
    
    public CheckInfo(string name, IslandInfo island_info, RegionInfo region_info)
    {
        Name = name;
        Island = island_info;
        Region = region_info;
        logic = TrackerHelper.CheckStructure[Region.Name][Island.Name][Name];
        Island.check_list.Add(this);
    }

    public void CheckStatus()
    {
        Core.Logger.Msg("In CheckStatus");
        if(check_state == CheckState.Cant && logic.Invoke() && Island.logic.Invoke() && Region.logic.Invoke())
        {
            check_state = CheckState.Able;
        }

        if(check_state == CheckState.Able)
        {
            TrackerHelper.MarkerActive[Island.Name] = true;
        }
    }

    public void CheckDone()
    {
        check_state = CheckState.Done;
    }
}

public static class InventoryInfo
{
    public static Dictionary<string, int> Inventory = new()
    {
        { "Bat Form", 0 },
        { "Spin Form", 0 },
        { "Snake Form", 0 },
        { "Boost", 0 },
        { "Golden Gear", 0 }
    };

    public static bool Has(string item_tag)
    {
        Core.Logger.Msg($"In Has: \"{item_tag}\", {item_tag.Contains(':')}");

        if (item_tag.Contains(':'))
        {
            Core.Logger.Msg("Im here 1");
            string[] data = item_tag.Split(':');
            Core.Logger.Msg("Im here 2");
            string item_name = data[0];
            Core.Logger.Msg("Im here 3");
            if (!Inventory.ContainsKey(item_name)) return false;
            Core.Logger.Msg("Im here 4");
            int item_amount = int.Parse(data[1]);
            Core.Logger.Msg("Im here 5");
            Core.Logger.Msg($"data parsed: \"{item_name}\", \"{item_amount}\"");
            Core.Logger.Msg("Im here 6");
            return Inventory[item_name] >= item_amount;
        }

        if (!Inventory.ContainsKey(item_tag)) return false;
        return Inventory[item_tag] > 0;
    }
}

public enum CheckState
{
    Cant,
    Able,
    Done
}