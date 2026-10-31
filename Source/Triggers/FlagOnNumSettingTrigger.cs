using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.BreadHelper.Triggers;

[CustomEntity("BreadHelper/FlagOnNumSettingTrigger")]

public class FlagOnNumSettingTrigger : Trigger 
{
    private enum NumOptions
    {
        Music,
        Sounds,
        GameSpeed,
        AirDashes
    }

    private NumOptions setting;

    private int num;

    private string flag;

    private Assists.DashModes dashMode;

    public FlagOnNumSettingTrigger(EntityData data, Vector2 offset) : base(data, offset) 
    {
        setting = data.Enum<NumOptions>("setting");
        num = data.Int("num");
        flag = data.String("flagName");
        dashMode = (num == 2) ? Assists.DashModes.Two : (num > 2) ? Assists.DashModes.Infinite : Assists.DashModes.Normal;
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        this.Log($"{SaveData.Instance.Assists.GameSpeed}, {num}");
        Session session = (Scene as Level).Session;
        if(!string.IsNullOrEmpty(flag))
        {
            switch (setting)
            {
                case NumOptions.Music:
                    session.SetFlag(flag, Settings.Instance.MusicVolume == num);
                    break;
                case NumOptions.Sounds:
                    session.SetFlag(flag, Settings.Instance.SFXVolume == num);
                    break;
                case NumOptions.GameSpeed:
                    session.SetFlag(flag, SaveData.Instance.Assists.GameSpeed == num);
                    break;
                case NumOptions.AirDashes:
                    session.SetFlag(flag, SaveData.Instance.Assists.DashMode == dashMode);
                    break;
            }
        }
    }

    public override void OnStay(Player player)
    {
        base.OnEnter(player);
        Session session = (Scene as Level).Session;
        if (!string.IsNullOrEmpty(flag))
        {
            switch (setting)
            {
                case NumOptions.Music:
                    session.SetFlag(flag, Settings.Instance.MusicVolume == num);
                    break;
                case NumOptions.Sounds:
                    session.SetFlag(flag, Settings.Instance.SFXVolume == num);
                    break;
                case NumOptions.GameSpeed:
                    session.SetFlag(flag, SaveData.Instance.Assists.GameSpeed == num);
                    break;
                case NumOptions.AirDashes:
                    session.SetFlag(flag, SaveData.Instance.Assists.DashMode == dashMode);
                    break;
            }
        }
    }
}