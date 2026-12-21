using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 侧边栏奖励弹窗：看激励视频领取金币奖励并跳转侧边栏（每 24 小时可领取一次）
/// </summary>
public class AdSliderBar : MonoBehaviour
{
    private static AdSliderBar instance;
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnConfirm;
    [SerializeField] private GameObject awardPanel;
    private Action onCompleted;
    private bool showAward = false;

    public static void Show(Action callBack)
    {
        if (instance == null)
        {
            // 加载 AdSliderBar 预制体
            GameObject prefab = Resources.Load<GameObject>("AdSliderBar");
            if (prefab == null)
            {
                Debug.LogError("AdSliderBar 预制体未找到，请确保其位于 Resources 文件夹中。");
                return;
            }

            // 实例化弹窗
            GameObject adConfirmInstance = Instantiate(prefab);
            instance = adConfirmInstance.GetComponent<AdSliderBar>();

            if (instance == null)
            {
                Debug.LogError("AdSliderBar 脚本未附加到预制体上，请检查预制体设置。");
                Destroy(adConfirmInstance);
                return;
            }
        }

        // 设置回调并显示弹窗
        instance.onCompleted = callBack;
        instance.gameObject.SetActive(true);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        gameObject.SetActive(false);
        btnClose?.onClick.AddListener(this.OnClose);
        btnConfirm?.onClick.AddListener(this.OnConfirm);
    }

    private void OnEnable()
    {
        // 如果超过24小时 不显示awardPanel：
        this.showAward = this.CheckAwardState();
        if (this.awardPanel != null)
        {
            this.awardPanel.SetActive(this.showAward);
        }
    }

    private void OnClose()
    {
        this.gameObject.SetActive(false);
    }

    private void OnConfirm()
    {
        bool shouldShowAd = this.showAward;
        this.OnClose();

        if (!shouldShowAd)
        {
            Debug.Log("[广告] 侧边栏奖励未满 24 小时，直接跳转侧边栏");
            this.NavigateToSidebar(null);
            return;
        }

#if UNITY_EDITOR
        // 编辑器下没有真实广告，直接走发奖流程便于调试
        this.OnRewardedAdCompleted();
#else
        if (AdManager.Instance == null)
        {
            Debug.LogError("[广告] 场景里没有 AdManager，无法播放激励视频");
            return;
        }
        AdManager.Instance.ShowRewardedVideoAd(this.OnRewardedAdCompleted, this.OnRewardedAdFailed);
#endif
    }

    /// <summary>激励视频完整播放：发放奖励并跳转侧边栏</summary>
    private void OnRewardedAdCompleted()
    {
        Debug.Log("[广告] 侧边栏激励视频观看完成，发放奖励");
        AdRewardManager.AddCoins(AdRewardManager.RewardCoinsPerAd);
        PlayerPrefs.SetString(GetAwardKey(), DateTime.UtcNow.ToString("o")); // 使用 ISO 8601 格式
        PlayerPrefs.Save();
        this.showAward = false;
        if (this.awardPanel != null)
        {
            this.awardPanel.SetActive(false);
        }

        this.NavigateToSidebar(() =>
        {
            this.onCompleted?.Invoke();
        });
    }

    private void OnRewardedAdFailed(string errorMessage)
    {
        Debug.LogWarning($"[广告] 侧边栏激励视频未完成，不发放奖励：{errorMessage}");
    }

    private void NavigateToSidebar(Action onSuccess)
    {
        if (AdManager.Instance == null)
        {
            Debug.LogError("[广告] 场景里没有 AdManager，无法跳转侧边栏");
            return;
        }

        AdManager.Instance.NavigateToScene(() =>
        {
            Debug.Log("进入侧边栏成功！");
            onSuccess?.Invoke();
        }, (errMsg) =>
        {
            Debug.LogWarning($"[广告] 进入侧边栏失败：{errMsg}");
        });
    }

    private string GetAwardKey()
    {
        string appId = AdManager.Instance != null ? AdManager.Instance.AppId : "";
        return appId + "Award";
    }

    private bool CheckAwardState()
    {
        string awardKey = GetAwardKey();
        string lastDisplayTimeStr = PlayerPrefs.GetString(awardKey, null);
        if (string.IsNullOrEmpty(lastDisplayTimeStr))
        {
            return true;
        }
        if (DateTime.TryParse(lastDisplayTimeStr, out DateTime lastDisplayTime))
        {
            TimeSpan timeSinceLastDisplay = DateTime.UtcNow - lastDisplayTime;
            return timeSinceLastDisplay.TotalHours >= 24;
        }
        return true;
    }
}
