using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Cil;
using System;

namespace Celeste.Mod.BreadHelper.Entities;

[CustomEntity("BreadHelper/StrictFeatherTurnController")]
[Tracked]
public class StrictFeatherTurnController : Entity
{
    private bool absoluteSteering;

    private bool straightReboundLeniency;

    private float straightReboundTime;

    private bool affectSteering;

    private bool straightCardinals;

    private float straightReboundTimer;

    private float frontAngle;

    private float absoluteRefAngle;

    private float reboundMultiplier;

    private string steeringFlag;

    private string reboundFlag;

    private Vector2 reboundDirection;

    public StrictFeatherTurnController(EntityData data, Vector2 offset) : base()
    {
        absoluteSteering = data.Bool("absoluteSteering");
        straightReboundLeniency = data.Bool("straightReboundLeniency");
        affectSteering = data.Bool("affectSteering");
        straightCardinals = data.Bool("straightCardinals");
        frontAngle = data.Float("forwardAngle").ToRad();
        absoluteRefAngle = -data.Float("absoluteRefAngle").ToRad();
        straightReboundTime = data.Float("straightReboundTime");
        reboundMultiplier = data.Float("reboundMultiplier");
        steeringFlag = data.String("steeringFlag");
        reboundFlag = data.String("reboundFlag");
    }
    public static void Load()
    {
        IL.Celeste.Player.StarFlyUpdate += FeatherHook;
        IL.Celeste.Player.OnCollideH += CollideHook;
        IL.Celeste.Player.OnCollideV += CollideHook;
    }
    public static void Unload()
    {
        IL.Celeste.Player.StarFlyUpdate -= FeatherHook;
        IL.Celeste.Player.OnCollideH -= CollideHook;
        IL.Celeste.Player.OnCollideV -= CollideHook;
    }

    public override void Update()
    {
        base.Update();
        if (straightReboundTimer > 0)
        {
            straightReboundTimer -= Engine.DeltaTime;
        }
        if (!string.IsNullOrEmpty(steeringFlag))
        {
            affectSteering = (Scene as Level).Session.GetFlag(steeringFlag);
        }
        if (!string.IsNullOrEmpty(reboundFlag))
        {
            straightReboundLeniency = (Scene as Level).Session.GetFlag(reboundFlag);
        }
    }

    private static void FeatherHook(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);
        if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchCallvirt<VirtualJoystick>("get_Value")))
        {
            return;
        }
        cursor.EmitLdarg0();
        cursor.EmitDelegate(NewInput);
        
    }

    private static void CollideHook(ILContext il)
    {
        ILCursor cursor = new ILCursor(il);
        if (!cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdcR4(-0.5f)))
        {
            return;
        }
        cursor.EmitLdarg1();
        cursor.EmitLdarg0();
        cursor.EmitDelegate(FeatherCollide);
    }

    private static Vector2 NewInput(Vector2 orig, Player player)
    {
        StrictFeatherTurnController controller = player.Scene.Tracker.GetEntity<StrictFeatherTurnController>();
        if (controller is null || orig.Equals(Vector2.Zero))
        {
            return orig;
        }
        if (controller.straightReboundTimer > 0)
        {
            return -controller.reboundDirection;
        }
        if (!controller.affectSteering)
        {
            return orig;
        }
        Vector2 vector = player.Speed.SafeNormalize(Vector2.Zero);
        if (!controller.absoluteSteering)
        {
            if (Calc.AbsAngleDiff(orig.Angle(), vector.Angle()) < controller.frontAngle)
            {
                if (controller.straightCardinals)
                {
                    if (Calc.AbsAngleDiff(orig.Angle(), 0) < 0.1)
                    {
                        return Vector2.UnitX;
                    } 
                    else if (Calc.AbsAngleDiff(orig.Angle(), (float) Math.PI) < 0.1)
                    {
                        return -Vector2.UnitX;
                    }
                    else if (Calc.AbsAngleDiff(orig.Angle(), (float) Math.PI / 2) < 0.1)
                    {
                        return Vector2.UnitY;
                    }
                    else if (Calc.AbsAngleDiff(orig.Angle(), (float) -Math.PI / 2) < 0.1)
                    {
                        return -Vector2.UnitY;
                    }
                }
                return vector;
            }
            else if (Math.Abs(Calc.AngleDiff(orig.Angle(), vector.Angle()) - Math.PI) < 1e-4)
            {
                return Vector2.Zero;
            }
            else if (Calc.AngleDiff(orig.Angle(), vector.Angle()) < 0)
            {
                return vector.TurnRight();
            } 
            else
            {
                return new Vector2(vector.Y, -vector.X);
            }
        }else
        {
            if (Calc.AbsAngleDiff(orig.Angle(), controller.absoluteRefAngle) < controller.frontAngle)
            {
                return vector;
            }
            else if (Math.Abs(Calc.AngleDiff(orig.Angle(), controller.absoluteRefAngle) - Math.PI) < 1e-4) 
            {
                return Vector2.Zero;
            }
            else if (Calc.AngleDiff(orig.Angle(), controller.absoluteRefAngle) < 0)
            {
                return vector.TurnRight();
            }
            else
            {
                return new Vector2(vector.Y, -vector.X);
            }
        }
    }

    private static float FeatherCollide(float orig, CollisionData data, Player player)
    {
        StrictFeatherTurnController controller = player.Scene.Tracker.GetEntity<StrictFeatherTurnController>();
        if (controller is null)
        {
            return orig;
        }
        if (controller.straightReboundLeniency)
        {
            controller.straightReboundTimer = controller.straightReboundTime;
        }
        controller.reboundDirection = data.Direction; // look out for errors? still not sure if this is a legal move
        BreadUtils.Log<StrictFeatherTurnController>($"{controller.reboundDirection}");
        return -controller.reboundMultiplier;
    }
}
