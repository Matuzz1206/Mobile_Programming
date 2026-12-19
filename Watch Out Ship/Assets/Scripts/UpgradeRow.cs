using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeRow : MonoBehaviour
{
    public UpgradeType type;
    public string displayName;
    public TMP_Text nameText, levelText, costText;
    public Button buyButton;
    public MenuManager menu;

    void Start()
    {
        buyButton.onClick.AddListener(() => { if (Upgrades.TryBuy(type)) menu.RefreshAll(); });
        Refresh();
    }

    public void Refresh()
    {
        nameText.text = displayName;
        levelText.text = "Lv " + Upgrades.GetLevel(type) + "/" + Upgrades.MaxLevel;
        bool maxed = Upgrades.IsMaxed(type);
        costText.text = maxed ? "MAX" : Upgrades.Cost(type).ToString();
        buyButton.interactable = !maxed && SaveManager.Data.totalCoins >= Upgrades.Cost(type);
    }
}