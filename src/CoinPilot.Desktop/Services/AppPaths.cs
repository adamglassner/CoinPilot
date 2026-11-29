using System.IO;

namespace CoinPilot.Services;

/// <summary>
/// Where LedgerHawk keeps its settings and data: %AppData%\LedgerHawk. The app used to be called WillowWallet (and
/// CoinPilot before that), so the first time it runs after a rename it moves the old folder here (and keeps using the
/// old folder if it can't).
/// </summary>
public static class AppPaths
{
    public static readonly string Root = Resolve();

    private static string Resolve()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string root = Path.Combine(appData, "LedgerHawk");
        if (Directory.Exists(root)) return root;
        foreach (var name in new[] { "WillowWallet", "CoinPilot" })
        {
            string old = Path.Combine(appData, name);
            if (!Directory.Exists(old)) continue;
            try { Directory.Move(old, root); }
            catch (Exception) { return old; } // in use or no permission: keep working from the old folder
            break;
        }
        return root;
    }
}
