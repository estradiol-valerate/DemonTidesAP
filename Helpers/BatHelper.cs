namespace DemonTidesAP.Helpers;

public class BatHelper
{
    private static int batJumps;
    public static string name = "Bat Form";
    
    public static int BatJumps
    {
        get => batJumps;
        set => batJumps = value;
    }

    public static void AssertBatJumps()
    {
        Core.beebzCharacterController.jumping.maxBatJumps = batJumps;
        Core.beebzCharacterController.optica.batOpticaConsumed = (batJumps == 0);
    }
}