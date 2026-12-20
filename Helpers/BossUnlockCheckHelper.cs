using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemonTidesAP.Helpers;

public static class BossUnlockCheckHelper
{
    public static Dictionary<string, string> NamesToIDs = new()
    {
        { "Jester's Juicery Lever", "Level_Ruins_13_Jester2_7e3154a1-0284-4b3f-80fc-869d8585ead2" },
        { "Jester's Leviathan First Egg", "Level_Ruins_14_Jester3_24d9127c-a2fc-4b77-85eb-1980da5c3471" },
        { "Jester's Leviathan Second Egg", "Level_Ruins_14_Jester3_a140a144-1ec3-41a6-8324-6e8cb73fd1c4" },
        { "Jester's Minery Gravity Tower Lever", "Level_Ruins_12_Jester1_978e20ec-0637-4d04-9157-a4034b4de08f" },
        { "Jester's Minery Tower Lever", "Level_Ruins_12_Jester1_8cf08b6c-06ea-4570-b54d-139a7b213572" },
        { "Jester's Minery Gravity Lever", "Level_Ruins_12_Jester1_36d2a303-351d-4881-9875-0012849a86fb" },

        { "Gian't Fire lever", "Region_FrigidPeaks_85fc6df5-36f4-4628-a6cb-084c958906d3" },
        { "Red Forest Lever", "Region_FrigidPeaks_48b34028-ef31-4927-a98c-7e006ee5ffe8" },
        { "King's Landing Lever", "Region_FrigidPeaks_c8ec375c-fbaa-4db4-89cb-a1fe116a3c4d" },

        { "Avian Gaol Last Cage", "Level_Golden_11_BirdGaol_49ee43c0-c06a-4d28-8c78-77d10f98783b" },
        { "Avian Gaol Second Cage", "Level_Golden_11_BirdGaol_298a8f9a-fe6e-4cda-847b-7a50607b6bd8" },
        { "Avian Gaol First Cage", "Level_Golden_11_BirdGaol_32329f2e-920b-465a-b8cb-bc47b1ff89bb" },
        { "TarTar Village Fight", "Level_Golden_15_MushroomVillage_ba3058f1-49e0-4c94-a73f-fca9d596304d" },
        { "Naval Conflict Fight", "Micro_Golden_5_ShipBattle_0241d608-8abb-4d5b-93d4-a072d052b9f1" },
    };

    public static Dictionary<string, string> IDsToNames = new()
    {
        { "Level_Ruins_13_Jester2_7e3154a1-0284-4b3f-80fc-869d8585ead2", "Jester's Juicery Lever" },
        { "Level_Ruins_14_Jester3_24d9127c-a2fc-4b77-85eb-1980da5c3471", "Jester's Leviathan First Egg" },
        { "Level_Ruins_14_Jester3_a140a144-1ec3-41a6-8324-6e8cb73fd1c4", "Jester's Leviathan Second Egg" },
        { "Level_Ruins_12_Jester1_978e20ec-0637-4d04-9157-a4034b4de08f", "Jester's Minery Gravity Tower Lever" },
        { "Level_Ruins_12_Jester1_8cf08b6c-06ea-4570-b54d-139a7b213572", "Jester's Minery Tower Lever" },
        { "Level_Ruins_12_Jester1_36d2a303-351d-4881-9875-0012849a86fb", "Jester's Minery Gravity Lever" },

        { "Region_FrigidPeaks_85fc6df5-36f4-4628-a6cb-084c958906d3", "Gian't Fire lever" },
        { "Region_FrigidPeaks_48b34028-ef31-4927-a98c-7e006ee5ffe8", "Red Forest Lever" },
        { "Region_FrigidPeaks_c8ec375c-fbaa-4db4-89cb-a1fe116a3c4d", "King's Landing Lever" },

        { "Level_Golden_11_BirdGaol_49ee43c0-c06a-4d28-8c78-77d10f98783b", "Avian Gaol Last Cage" },
        { "Level_Golden_11_BirdGaol_298a8f9a-fe6e-4cda-847b-7a50607b6bd8", "Avian Gaol Second Cage" },
        { "Level_Golden_11_BirdGaol_32329f2e-920b-465a-b8cb-bc47b1ff89bb", "Avian Gaol First Cage" },
        { "Level_Golden_15_MushroomVillage_ba3058f1-49e0-4c94-a73f-fca9d596304d", "TarTar Village Fight" },
        { "Micro_Golden_5_ShipBattle_0241d608-8abb-4d5b-93d4-a072d052b9f1", "Naval Conflict Fight" },
    };
}
