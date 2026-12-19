using System;
using UnityEngine;
using UnityEngine.Advertisements;

public class AdsManager : MonoBehaviour,
    IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    public static AdsManager Instance { get; private set; }

    [SerializeField] string androidGameId = "800541645";
    [SerializeField] bool testMode = true;
    [SerializeField] string bannerId = "BP_Banner_Android";
    [SerializeField] string interstitialId = "BP_Interstitial_Android";
    [SerializeField] string rewardedId = "BP_Rewarded_Android";
    public int runsBetweenInterstitials = 3;

    bool interstitialLoaded, rewardedLoaded, bannerWanted;
    bool interstitialLoading, rewardedLoading, showing;
    float interstitialLoadStart, rewardedLoadStart, nextCheck;
    int runsSinceAd;
    Action afterInterstitial, onRewardGranted, onRewardFailed;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start() { TryInit(); }

    void TryInit()
    {
        if (!Advertisement.isInitialized && Advertisement.isSupported)
            Advertisement.Initialize(androidGameId, testMode, this);
    }

    void Update()
    {
        if (!Advertisement.isInitialized || showing) return;
        if (Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + 3f;

        if (rewardedLoading && Time.unscaledTime - rewardedLoadStart > 15f) rewardedLoading = false;
        if (interstitialLoading && Time.unscaledTime - interstitialLoadStart > 15f) interstitialLoading = false;

        if (!rewardedLoaded && !rewardedLoading)
        {
            Debug.Log("ADS: watchdog requesting rewarded");
            LoadRewarded();
        }
        if (!interstitialLoaded && !interstitialLoading)
        {
            Debug.Log("ADS: watchdog requesting interstitial");
            LoadInterstitial();
        }
    }
    public void OnInitializationComplete()
    {
        Debug.Log("ADS: initialized OK");
        LoadInterstitial();
        LoadRewarded();
        if (bannerWanted) LoadBanner();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.LogWarning("Ads init failed: " + error + " " + message + " (retry in 10s)");
        CancelInvoke(nameof(TryInit));
        Invoke(nameof(TryInit), 10f);
    }
    public void ShowBanner()
    {
        bannerWanted = true;
        if (Advertisement.isInitialized) LoadBanner();
    }

    public void HideBanner()
    {
        bannerWanted = false;
        if (Advertisement.isInitialized) Advertisement.Banner.Hide();
    }

    void LoadBanner()
    {
        Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
        Advertisement.Banner.Load(bannerId, new BannerLoadOptions
        {
            loadCallback = () =>
            {
                Debug.Log("ADS: banner loaded");
                if (bannerWanted) Advertisement.Banner.Show(bannerId);
            },
            errorCallback = msg => Debug.Log("Banner load error: " + msg)
        });
    }
    void LoadInterstitial()
    {
        interstitialLoading = true;
        interstitialLoadStart = Time.unscaledTime;
        Advertisement.Load(interstitialId, this);
    }

    public void TryShowInterstitial(Action after)
    {
        runsSinceAd++;
        if (runsSinceAd >= runsBetweenInterstitials && interstitialLoaded)
        {
            runsSinceAd = 0;
            interstitialLoaded = false;
            afterInterstitial = after;
            showing = true;
            Advertisement.Show(interstitialId, this);
        }
        else after?.Invoke();
    }
    void LoadRewarded()
    {
        rewardedLoading = true;
        rewardedLoadStart = Time.unscaledTime;
        Advertisement.Load(rewardedId, this);
    }

    public bool RewardedReady => rewardedLoaded;

    public void ShowRewarded(Action onReward, Action onFail)
    {
        if (!rewardedLoaded)
        {
            Debug.Log("Rewarded not ready");
            onFail?.Invoke();
            return;
        }
        rewardedLoaded = false;
        onRewardGranted = onReward;
        onRewardFailed = onFail;
        showing = true;
        Advertisement.Show(rewardedId, this);
    }
    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("ADS: loaded " + placementId);
        if (placementId == interstitialId) { interstitialLoaded = true; interstitialLoading = false; }
        if (placementId == rewardedId) { rewardedLoaded = true; rewardedLoading = false; }
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log("Ad load failed " + placementId + ": " + error + " " + message);
        // loading flags clear here, so the watchdog retries within 3 seconds
        if (placementId == interstitialId) interstitialLoading = false;
        if (placementId == rewardedId) rewardedLoading = false;
    }
    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState state)
    {
        Debug.Log("ADS: show complete " + placementId + " state=" + state);
        showing = false;

        if (placementId == rewardedId)
        {
            var ok = onRewardGranted; var fail = onRewardFailed;
            onRewardGranted = onRewardFailed = null;
            Invoke(nameof(LoadRewarded), 1f);
            if (state == UnityAdsShowCompletionState.COMPLETED) ok?.Invoke(); else fail?.Invoke();
        }
        else if (placementId == interstitialId) FinishInterstitial();
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.Log("Ad show failed " + placementId + ": " + error + " " + message);
        showing = false;

        if (placementId == rewardedId)
        {
            var fail = onRewardFailed;
            onRewardGranted = onRewardFailed = null;
            Invoke(nameof(LoadRewarded), 1f);
            fail?.Invoke();
        }
        else if (placementId == interstitialId) FinishInterstitial();
    }

    void FinishInterstitial()
    {
        var a = afterInterstitial;
        afterInterstitial = null;
        Invoke(nameof(LoadInterstitial), 1f);
        a?.Invoke();
    }

    public void OnUnityAdsShowStart(string placementId) { }
    public void OnUnityAdsShowClick(string placementId) { }
}