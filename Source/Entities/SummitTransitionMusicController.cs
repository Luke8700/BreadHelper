using Celeste.Mod.Entities;
using Monocle;

namespace Celeste.Mod.BreadHelper.Entities;

[CustomEntity("BreadHelper/SummitTransitionMusicController")]
[Tracked]
public class SummitTransitionMusicController : Entity
{
	public SummitTransitionMusicController() : base() { }

    public static void Load()
    {
        On.Celeste.HeightDisplay.StepAudioProgression += NoAudioProgression;
    }

    public static void Unload()
    {
        On.Celeste.HeightDisplay.StepAudioProgression -= NoAudioProgression;
    }

    private static void NoAudioProgression(On.Celeste.HeightDisplay.orig_StepAudioProgression orig, HeightDisplay self)
    {
        SummitTransitionMusicController controller = self.Scene.Tracker.GetEntity<SummitTransitionMusicController>();
        if (controller is not null)
        {
            return;
        }

        orig(self);
    }
}
