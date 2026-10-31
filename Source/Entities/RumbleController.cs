using Celeste.Mod.Entities;
using Celeste.Mod.Helpers;
using Monocle;
using MonoMod.Cil;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.BreadHelper.Entities;

[CustomEntity("BreadHelper/RumbleController")]
[Tracked]
public class RumbleController : Entity
{

    //I was going to make an entity with options and stuff but I wanted to do other things first oops
    public RumbleController(EntityData data, Vector2 offset) : base()
    {

    }

    public static void Load()
    {
        IL.Celeste.Input.Rumble += RumbleHook;
    }

    public static void Unload()
    {
        IL.Celeste.Input.Rumble -= RumbleHook;
    }

    private static void RumbleHook(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);
        if (!cursor.TryGotoNextBestFit(MoveType.After,
            static instr => instr.MatchLdfld<Settings>("Rumble"),
            static instr => instr.MatchBrfalse(out _)
            ))
        {
            return;
        }
        cursor.GotoPrev(MoveType.After, static instr => instr.MatchLdfld<Settings>("Rumble"));
        cursor.EmitDelegate(RumbleSkip);
        

        if (!cursor.TryGotoNextBestFit(MoveType.After,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdelemR4(),
            static instr => instr.MatchLdloc0()
            ))
        {
            return;
        }
        cursor.EmitDelegate(DetermineRumbleMod);
    }

    private static float DetermineRumbleMod(float orig)
    {
        if (BreadHelperModule.Settings.ReplaceVanillaRumble)
        {
            return BreadHelperModule.Settings.Rumble;
        }

        return orig;
    }

    private static int RumbleSkip(int orig)
    {
        if (BreadHelperModule.Settings.ReplaceVanillaRumble)
        {
            return 1;
        }

        return orig;
    }
}