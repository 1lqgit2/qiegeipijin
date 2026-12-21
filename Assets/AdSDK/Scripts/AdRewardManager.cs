using System;
using UnityEngine;

/// <summary>
/// 激励视频广告奖励发放：金币余额持久化到 PlayerPrefs，并通知界面刷新。
/// </summary>
public static class AdRewardManager
{
    /// <summary>看一次激励视频发放的金币数量（与 AdConfirm 弹窗提示的「添加金币 100」一致）</summary>
    public const int RewardCoinsPerAd = 100;

    private const string CoinsKey = "Coins";

    /// <summary>金币变化事件，参数为最新金币总数</summary>
    public static event Action<int> OnCoinsChanged;

    /// <summary>当前金币数量</summary>
    public static int GetCoins()
    {
        return PlayerPrefs.GetInt(CoinsKey, 0);
    }

    /// <summary>
    /// 发放金币奖励，仅在激励视频完整播放（或编辑器调试）后调用。
    /// </summary>
    public static void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int coins = GetCoins() + amount;
        PlayerPrefs.SetInt(CoinsKey, coins);
        PlayerPrefs.Save();
        Debug.Log($"[广告] 发放奖励：金币 +{amount}，当前金币 {coins}");
        OnCoinsChanged?.Invoke(coins);
    }
}
