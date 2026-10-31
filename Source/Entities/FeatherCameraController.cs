using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;

namespace Celeste.Mod.BreadHelper.Entities;

[CustomEntity("BreadHelper/FeatherCameraController")]
[Tracked]
public class FeatherCameraController : Entity
{
    private static ILHook ILHook_CameraTarget_get;

    private string flag;

    private bool invertFlag;

    private bool enabled;

    public FeatherCameraController(EntityData data, Vector2 offset) : base()
    {
        flag = data.String("flag");
        invertFlag = data.Bool("invertFlag");
        enabled = data.Bool("enabled");
    }

    public static void Load()
    {
        //call these load/unload in the module later!
        ILHook_CameraTarget_get = new ILHook(typeof(Player).GetProperty("CameraTarget").GetMethod, GetCameraTargetHook);
    }
    public static void Unload()
    {
        ILHook_CameraTarget_get?.Dispose();
    }

    private static void GetCameraTargetHook(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);
        if (!cursor.TryGotoNext(MoveType.Before, instr => instr.MatchLdcI4(19)))
        {
            return;
        }
        cursor.EmitLdarg0();
        cursor.EmitDelegate(FeatherCamBool);
    }

    // fyi this method secretly returns a bool with 19 being true, 0 being false, and orig being the original result
    private static int FeatherCamBool(int orig, Player player)
    {
        FeatherCameraController controller = player.Scene.Tracker.GetEntity<FeatherCameraController>();
        if (controller is null)
        {
            return orig;
        }
        if (string.IsNullOrEmpty(controller.flag))
        {
            return (controller.enabled) ? 19 : 0 ;
        }
        if ((player.Scene as Level).Session.GetFlag(controller.flag) != controller.invertFlag)
        {
            return (controller.enabled) ? 19 : 0;
        } else
        {
            return orig;
        }
    }
}
