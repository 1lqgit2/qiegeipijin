using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 侧边栏面板（Resources/cebianPanel）控制脚本
/// </summary>
public class cebian : MonoBehaviour
{
    private static cebian instance;

    //前往按钮
    public Button btn_Go;
    //关闭按钮
    public Button btn_Close;

    /// <summary>
    /// 打开侧边栏面板
    /// </summary>
    public static void Show()
    {
        if (instance == null)
        {
            // 加载 cebianPanel 预制体
            GameObject prefab = Resources.Load<GameObject>("cebianPanel");
            if (prefab == null)
            {
                Debug.LogError("cebianPanel 预制体未找到，请确保其位于 Resources 文件夹中。");
                return;
            }

            // 实例化 cebianPanel
            GameObject panelInstance = Instantiate(prefab);
            instance = panelInstance.GetComponent<cebian>();

            if (instance == null)
            {
                Debug.LogError("cebian 脚本未附加到预制体上，请检查预制体设置。");
                Destroy(panelInstance);
                return;
            }
        }

        instance.gameObject.SetActive(true);
    }

    /// <summary>
    /// 关闭侧边栏面板
    /// </summary>
    public static void Close()
    {
        if (instance != null)
        {
            instance.gameObject.SetActive(false);
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        btn_Go?.onClick.AddListener(NavigateToSideBar);
        btn_Close?.onClick.AddListener(OnClose);
    }

    private void OnClose()
    {
        Close();
    }

    /// <summary>
    /// 点击「前往侧边栏」按钮：通过 AdManager 调用抖音小游戏侧边栏跳转接口
    /// </summary>
    public void NavigateToSideBar()
    {
        if (AdManager.Instance == null)
        {
            Debug.LogError("[侧边栏] 场景里没有 AdManager，无法跳转侧边栏");
            return;
        }

        AdManager.Instance.NavigateToScene(
            () =>
            {
                Debug.Log("[侧边栏] 跳转侧边栏成功");
                Close();
            },
            (errMsg) =>
            {
                Debug.LogWarning($"[侧边栏] 跳转侧边栏失败：{errMsg}");
            });
    }
}
