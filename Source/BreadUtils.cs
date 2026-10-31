

namespace Celeste.Mod.BreadHelper;

public static class BreadUtils 
{
    public static void Log(this object obj, string message)
    {
        Logger.Debug($"{nameof(BreadHelperModule)}/{obj?.GetType().Name ?? "null"}", message);
    }

    public static void Log<T>(string message)
    {
        Logger.Debug($"{nameof(BreadHelperModule)}/{typeof(T).Name}", message);
    }
}