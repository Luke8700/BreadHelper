using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using System.ComponentModel;

namespace Celeste.Mod.BreadHelper.Triggers;

[CustomEntity("BreadHelper/FlagOnToggleSettingTrigger")]

public class FlagOnToggleSettingTrigger : Trigger 
{
    private enum ToggleOptions
    {
        Rumble,
        GrabMode,
        CrouchDashMode,
        Fullscreen,
        VSync,
        ScreenShake,
        Timer,
        MirrorMode,
        Dashing360,
        InvisibleMotion,
        NoGrabbing,
        LowFriction,
        SuperDashing,
        Hiccups,
        OtherSelf,
        InfiniteStamina,
        DashAssist,
        Invincibility
    }

    private enum Options
    {
        On,
        Off,
        Half,
        Hold,
        Invert,
        Toggle,
        Press,
        Chapter,
        File
    }

    private ToggleOptions setting;

    private Options option;

    private string flag;

    public FlagOnToggleSettingTrigger(EntityData data, Vector2 offset) : base(data, offset) 
    {
        setting = data.Enum<ToggleOptions>("setting");
        option = data.Enum<Options>("option");
        flag = data.String("flagName");
    }

    public override void OnEnter(Player player)
    {
        
        base.OnEnter(player);
        Session session = (Scene as Level).Session;
        if (!string.IsNullOrEmpty(flag))
        {
            switch (setting)
            {
                case ToggleOptions.Rumble:
                    session.SetFlag(flag, Settings.Instance.Rumble.ToString() == option.ToString());
                    break;
                case ToggleOptions.GrabMode:
                    session.SetFlag(flag, Settings.Instance.GrabMode.ToString() == option.ToString());
                    break;
                case ToggleOptions.CrouchDashMode:
                    session.SetFlag(flag, Settings.Instance.CrouchDashMode.ToString() == option.ToString());
                    break;
                case ToggleOptions.Fullscreen:
                    session.SetFlag(flag, Settings.Instance.Fullscreen == (option == Options.On));
                    break;
                case ToggleOptions.VSync:
                    session.SetFlag(flag, Settings.Instance.VSync == (option == Options.On));
                    break;
                case ToggleOptions.ScreenShake:
                    session.SetFlag(flag, Settings.Instance.ScreenShake.ToString() == option.ToString());
                    break;
                case ToggleOptions.Timer:
                    session.SetFlag(flag, Settings.Instance.SpeedrunClock.ToString() == option.ToString());
                    break;
                case ToggleOptions.MirrorMode:
                    session.SetFlag(flag, SaveData.Instance.Assists.MirrorMode == (option == Options.On));
                    break;
                case ToggleOptions.Dashing360:
                    session.SetFlag(flag, SaveData.Instance.Assists.ThreeSixtyDashing == (option == Options.On));
                    break;
                case ToggleOptions.InvisibleMotion:
                    session.SetFlag(flag, SaveData.Instance.Assists.InvisibleMotion == (option == Options.On));
                    break;
                case ToggleOptions.NoGrabbing:
                    session.SetFlag(flag, SaveData.Instance.Assists.NoGrabbing == (option == Options.On));
                    break;
                case ToggleOptions.LowFriction:
                    session.SetFlag(flag, SaveData.Instance.Assists.LowFriction == (option == Options.On));
                    break;
                case ToggleOptions.SuperDashing:
                    session.SetFlag(flag, SaveData.Instance.Assists.SuperDashing == (option == Options.On));
                    break;
                case ToggleOptions.Hiccups:
                    session.SetFlag(flag, SaveData.Instance.Assists.Hiccups == (option == Options.On));
                    break;
                case ToggleOptions.OtherSelf:
                    session.SetFlag(flag, SaveData.Instance.Assists.PlayAsBadeline == (option == Options.On));
                    break;
                case ToggleOptions.InfiniteStamina:
                    session.SetFlag(flag, SaveData.Instance.Assists.InfiniteStamina == (option == Options.On));
                    break;
                case ToggleOptions.DashAssist:
                    session.SetFlag(flag, SaveData.Instance.Assists.DashAssist == (option == Options.On));
                    break;
                case ToggleOptions.Invincibility:
                    session.SetFlag(flag, SaveData.Instance.Assists.Invincible == (option == Options.On));
                    break;
            }
        }
    }

    public override void OnStay(Player player)
    {
        base.OnStay(player);
        Session session = (Scene as Level).Session;
        if (!string.IsNullOrEmpty(flag))
        {
            switch (setting)
            {
                case ToggleOptions.Rumble:
                    session.SetFlag(flag, Settings.Instance.Rumble.ToString() == option.ToString());
                    break;
                case ToggleOptions.GrabMode:
                    session.SetFlag(flag, Settings.Instance.GrabMode.ToString() == option.ToString());
                    break;
                case ToggleOptions.CrouchDashMode:
                    session.SetFlag(flag, Settings.Instance.CrouchDashMode.ToString() == option.ToString());
                    break;
                case ToggleOptions.Fullscreen:
                    session.SetFlag(flag, Settings.Instance.Fullscreen == (option == Options.On));
                    break;
                case ToggleOptions.VSync:
                    session.SetFlag(flag, Settings.Instance.VSync == (option == Options.On));
                    break;
                case ToggleOptions.ScreenShake:
                    session.SetFlag(flag, Settings.Instance.ScreenShake.ToString() == option.ToString());
                    break;
                case ToggleOptions.Timer:
                    session.SetFlag(flag, Settings.Instance.SpeedrunClock.ToString() == option.ToString());
                    break;
                case ToggleOptions.MirrorMode:
                    session.SetFlag(flag, SaveData.Instance.Assists.MirrorMode == (option == Options.On));
                    break;
                case ToggleOptions.Dashing360:
                    session.SetFlag(flag, SaveData.Instance.Assists.ThreeSixtyDashing == (option == Options.On));
                    break;
                case ToggleOptions.InvisibleMotion:
                    session.SetFlag(flag, SaveData.Instance.Assists.InvisibleMotion == (option == Options.On));
                    break;
                case ToggleOptions.NoGrabbing:
                    session.SetFlag(flag, SaveData.Instance.Assists.NoGrabbing == (option == Options.On));
                    break;
                case ToggleOptions.LowFriction:
                    session.SetFlag(flag, SaveData.Instance.Assists.LowFriction == (option == Options.On));
                    break;
                case ToggleOptions.SuperDashing:
                    session.SetFlag(flag, SaveData.Instance.Assists.SuperDashing == (option == Options.On));
                    break;
                case ToggleOptions.Hiccups:
                    session.SetFlag(flag, SaveData.Instance.Assists.Hiccups == (option == Options.On));
                    break;
                case ToggleOptions.OtherSelf:
                    session.SetFlag(flag, SaveData.Instance.Assists.PlayAsBadeline == (option == Options.On));
                    break;
                case ToggleOptions.InfiniteStamina:
                    session.SetFlag(flag, SaveData.Instance.Assists.InfiniteStamina == (option == Options.On));
                    break;
                case ToggleOptions.DashAssist:
                    session.SetFlag(flag, SaveData.Instance.Assists.DashAssist == (option == Options.On));
                    break;
                case ToggleOptions.Invincibility:
                    session.SetFlag(flag, SaveData.Instance.Assists.Invincible == (option == Options.On));
                    break;
            }
        }
    }

}