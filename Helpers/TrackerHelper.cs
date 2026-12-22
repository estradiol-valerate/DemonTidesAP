using System;
using System.Collections.Generic;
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
}

public static class IslandInfo
{

}

public static class CheckInfo
{

}