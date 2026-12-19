using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD")]
    public TMP_Text coinText;
    public TMP_Text livesText;

    [Header("Results")]
    public GameObject resultsPanel;
    public TMP_Text resultsCoinsText;
    public TMP_Text resultsBestText;
    public Button doubleCoinsButton;

    public int startingLives = 3;

    public bool IsPlaying { get; private set; }
    public float RunTime { get; private set; }
    public int RunCoins { get; private set; }
    public int Lives { get; private set; }
    public int EarnedCoins { get; private set; }
    public float BonusMultiplier { get; set; } = 1f;

    bool rewardUsed;

    void Awake() { Instance = this; }

    void Start() { StartRun(); }

    public void StartRun()
    {
        RunTime = 0f;
        RunCoins = 0;
        BonusMultiplier = 1f;
        rewardUsed = false;
        Lives = startingLives + Upgrades.ExtraLives;
        IsPlaying = true;
        if (resultsPanel) resultsPanel.SetActive(false);
        if (AdsManager.Instance != null) AdsManager.Instance.HideBanner();
        UpdateUI();
    }

    void Update()
    {
        if (IsPlaying) RunTime += Time.deltaTime;
        if (!IsPlaying && resultsPanel && resultsPanel.activeSelf && doubleCoinsButton)
        {
            doubleCoinsButton.interactable =
                !rewardUsed && AdsManager.Instance != null && AdsManager.Instance.RewardedReady;
        }
    }

    public void AddCoins(int amount)
    {
        RunCoins += amount;
        UpdateUI();
    }

    public void HitPlayer()
    {
        if (!IsPlaying) return;
        Lives--;
        UpdateUI();
        if (Lives <= 0) GameOver();
    }

    void GameOver()
    {
        IsPlaying = false;

        EarnedCoins = Mathf.RoundToInt(RunCoins * Upgrades.CoinMultiplier * BonusMultiplier);

        var d = SaveManager.Data;
        d.totalCoins += EarnedCoins;
        d.runsPlayed++;
        if (RunCoins > d.bestCoins) d.bestCoins = RunCoins;
        if (RunTime > d.bestTime) d.bestTime = RunTime;
        SaveManager.Save();

        ShowResults();
    }

    void ShowResults()
    {
        if (!resultsPanel) return;
        resultsPanel.SetActive(true);
        if (AdsManager.Instance != null) AdsManager.Instance.ShowBanner();

        var d = SaveManager.Data;
        if (resultsCoinsText) resultsCoinsText.text = "Coins earned: " + EarnedCoins;
        if (resultsBestText) resultsBestText.text =
            "Time: " + RunTime.ToString("F1") + "s\nBest: " + d.bestTime.ToString("F1") + "s";
    }

    void UpdateUI()
    {
        if (coinText) coinText.text = "Coins: " + RunCoins;
        if (livesText) livesText.text = "Lives: " + Lives;
    }
    public void WatchAdForDoubleCoins()
    {
        Debug.Log("REWARD GRANTED. Earned was " + EarnedCoins);
        if (AdsManager.Instance == null || rewardUsed) return;

        AdsManager.Instance.ShowRewarded(
            () =>
            {
                rewardUsed = true;
                SaveManager.Data.totalCoins += EarnedCoins;   
                SaveManager.Save();
                EarnedCoins *= 2;
                if (resultsCoinsText) resultsCoinsText.text = "Coins earned: " + EarnedCoins;
                if (doubleCoinsButton) doubleCoinsButton.interactable = false;
            },
            () => { });
    }
    public void Retry()
    {
        LeaveRun(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    public void ToMenu()
    {
        LeaveRun(() => SceneManager.LoadScene("MainMenu"));
    }

    void LeaveRun(System.Action go)
    {
        if (AdsManager.Instance != null) AdsManager.Instance.TryShowInterstitial(go);
        else go();
    }

    void OnApplicationPause(bool paused) { if (paused) SaveManager.Save(); }
}