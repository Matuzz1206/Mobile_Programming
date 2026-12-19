using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TMP_Text totalCoinsText;
    public TMP_Text bestText;
    public UpgradeRow[] rows;

    void Start()
    {
        RefreshAll();
        if (AdsManager.Instance != null) AdsManager.Instance.ShowBanner();
    }

    public void RefreshAll()
    {
        var d = SaveManager.Data;
        if (totalCoinsText) totalCoinsText.text = "Coins: " + d.totalCoins;
        if (bestText) bestText.text = "Best time: " + d.bestTime.ToString("F1") + "s";
        foreach (var r in rows) if (r != null) r.Refresh();
    }

    public void Play() { SceneManager.LoadScene("SampleScene"); }

    public void ResetProgress()
    {
        SaveManager.Reset();
        RefreshAll();
    }
}