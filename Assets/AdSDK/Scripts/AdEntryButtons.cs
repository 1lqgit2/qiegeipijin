using UnityEngine;

/// <summary>
/// HUD 上的广告入口按钮：打开侧边栏面板 / 激励广告确认弹窗
/// </summary>
public class AdEntryButtons : MonoBehaviour
{
    /// <summary>
    /// 打开侧边栏面板（Resources/cebianPanel）
    /// </summary>
    public void OpenCebianPanel()
    {
        cebian.Show();
    }

    /// <summary>
    /// 打开激励广告确认弹窗（Resources/AdConfirm）
    /// 看完激励视频后发放金币奖励
    /// </summary>
    public void OpenAdConfirm()
    {
        AdConfirm.Show(() =>
        {
            Debug.Log("[广告] 激励视频观看完成，发放奖励");
            AdRewardManager.AddCoins(AdRewardManager.RewardCoinsPerAd);
        });
    }
}
