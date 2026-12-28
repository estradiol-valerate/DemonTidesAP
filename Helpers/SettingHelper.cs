using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemonTidesAP.Helpers;

public static class SettingHelper
{
    public static Dictionary<string, bool> SettingActive = new()
    {
        { "Island Locking", false }
    };

    public static Dictionary<string, int> RegionGearCount = new()
    {
        { "Lokitana", 0 },
        { "Shiverbeaks", 1 },
        { "Thuintir", 2 },
        { "Ragnar's Castle", 3 },
        { "Vindra's Skies", 4 },
    };
}
