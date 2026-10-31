namespace Celeste.Mod.BreadHelper;

public class BreadHelperModuleSettings : EverestModuleSettings 
{
    [SettingNumberInput]
    public float Rumble { get; set; } = Settings.Instance.Rumble == RumbleAmount.Off ? 0 : (Settings.Instance.Rumble == RumbleAmount.Half ? 0.5f : 1);

    public void CreateRumbleEntry(TextMenu menu, bool inGame)
    {
        TextMenu.Option<float> menuItem = new(Dialog.Clean("modoptions_BreadHelper_Rumble"));
        for (int i = 0; i <= 20; i++)
        {
            float num = i / 10f;
            menuItem.Add(num.ToString(), num, Rumble == num);
        }

        menuItem.Change(newValue => Rumble = newValue);
        menu.Add(menuItem);
    }

    [SettingName("modoptions_BreadHelper_ReplaceVanillaRumble")]
    public bool ReplaceVanillaRumble { get; set; }
}