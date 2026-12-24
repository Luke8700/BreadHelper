using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.BreadHelper.Triggers;

[CustomEntity("BreadHelper/FlipSpeedTrigger")]

public class FlipSpeedTrigger : Trigger 
{

    public FlipSpeedTrigger(EntityData data, Vector2 offset) : base(data, offset) { }

    public override void OnEnter(Player player)
    {
        
        base.OnEnter(player);
        player.Speed *= -1;
    }
}