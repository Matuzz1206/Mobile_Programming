public enum UpgradeType { Lives, Speed, Magnet, Multiplier }

public static class Upgrades
{
    public const int MaxLevel = 5;

    public static int GetLevel(UpgradeType t)
    {
        var d = SaveManager.Data;
        switch (t)
        {
            case UpgradeType.Lives: return d.livesLevel;
            case UpgradeType.Speed: return d.speedLevel;
            case UpgradeType.Magnet: return d.magnetLevel;
            default: return d.multLevel;
        }
    }

    static void SetLevel(UpgradeType t, int v)
    {
        var d = SaveManager.Data;
        switch (t)
        {
            case UpgradeType.Lives: d.livesLevel = v; break;
            case UpgradeType.Speed: d.speedLevel = v; break;
            case UpgradeType.Magnet: d.magnetLevel = v; break;
            default: d.multLevel = v; break;
        }
    }

    public static bool IsMaxed(UpgradeType t) { return GetLevel(t) >= MaxLevel; }
    public static int Cost(UpgradeType t) { return 25 * (GetLevel(t) + 1); }

    public static bool TryBuy(UpgradeType t)
    {
        if (IsMaxed(t)) return false;
        int cost = Cost(t);
        if (SaveManager.Data.totalCoins < cost) return false;
        SaveManager.Data.totalCoins -= cost;
        SetLevel(t, GetLevel(t) + 1);
        SaveManager.Save();
        return true;
    }
    public static int ExtraLives => GetLevel(UpgradeType.Lives);
    public static float SpeedBonus => GetLevel(UpgradeType.Speed) * 1.5f;
    public static float MagnetRadius => GetLevel(UpgradeType.Magnet) * 1.2f;
    public static float CoinMultiplier => 1f + GetLevel(UpgradeType.Multiplier) * 0.25f;
}