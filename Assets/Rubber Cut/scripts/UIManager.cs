using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject ingame, levelcomplete,levelfail,specialLevel_Number,PrivacyPolicy;
    public TextMeshProUGUI levelnumbertext ;
    public Text levelfailLvlNumTxt;
    public TextMeshProUGUI coinText;

    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
    {
        // 订阅金币变化，激励视频发奖后实时刷新 HUD 上的金币数量
        AdRewardManager.OnCoinsChanged += RefreshCoinText;
        RefreshCoinText(AdRewardManager.GetCoins());
    }

    private void OnDisable()
    {
        AdRewardManager.OnCoinsChanged -= RefreshCoinText;
    }

    private void RefreshCoinText(int coins)
    {
        if (coinText != null)
        {
            coinText.text = "金币: " + coins;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        levelnumbertext.text = "第 " + PlayerPrefs.GetInt("levelnumber", 1) + " 关";
        levelfailLvlNumTxt.text = "第 " + PlayerPrefs.GetInt("levelnumber", 1) + " 关";
        if (SceneManager.GetActiveScene().name.Contains("SL"))
        {
            levelnumbertext.gameObject.SetActive(false);
            specialLevel_Number.gameObject.SetActive(true);
        }
    }

    public void Next()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName.Contains("SLB"))
        {
            PlayerPrefs.SetInt("LastScene", 0);
            PlayerPrefs.SetInt("SLB", PlayerPrefs.GetInt("SLB", 1)+1);
            SceneManager.LoadScene((PlayerPrefs.GetInt("normal",1) + 1).ToString());
        }
        else if(sceneName.Contains("SLMS"))
        {
            PlayerPrefs.SetInt("LastScene", 1);
            PlayerPrefs.SetInt("SLMS", PlayerPrefs.GetInt("SLMS", 1)+1);
            SceneManager.LoadScene((PlayerPrefs.GetInt("normal", 1) + 1).ToString());
        }
        else if (sceneName.Contains("SLN"))
        {
            PlayerPrefs.SetInt("LastScene", 2);
            PlayerPrefs.SetInt("SLN", PlayerPrefs.GetInt("SLN", 1)+1);
            SceneManager.LoadScene((PlayerPrefs.GetInt("normal", 1) + 1).ToString());
        }
        else
        {
            int sceneNum = int.Parse(SceneManager.GetActiveScene().name);
            PlayerPrefs.SetInt("normal", sceneNum);
            if (sceneNum % 5 == 0)
            {
                int lastScene = PlayerPrefs.GetInt("LastScene", 0);
                switch (lastScene)
                {
                    case 0:
                        if (PlayerPrefs.GetInt("SLMS", 1) >= 5)
                        {
                            PlayerPrefs.SetInt("SLMS", 1);
                            SceneManager.LoadScene("SLMS" + PlayerPrefs.GetInt("SLMS", 1));
                        }
                        else
                        {
                            SceneManager.LoadScene("SLMS" + PlayerPrefs.GetInt("SLMS", 1));
                            PlayerPrefs.SetInt("SLMS", PlayerPrefs.GetInt("SLMS", 1) + 1);
                        }
                        break;
                        
                    case 1:
                        if (PlayerPrefs.GetInt("SLN", 1) >= 10 )
                        {
                            PlayerPrefs.SetInt("SLN", 1);
                            SceneManager.LoadScene("SLN" + PlayerPrefs.GetInt("SLN", 1));
                        }
                        else
                        {
                            SceneManager.LoadScene("SLN" + PlayerPrefs.GetInt("SLN", 1));
                            PlayerPrefs.SetInt("SLN", PlayerPrefs.GetInt("SLN", 1) + 1);
                        }
                        break;
                    case 2:
                        if (PlayerPrefs.GetInt("SLB", 1) >= 5)
                        {
                            PlayerPrefs.SetInt("SLB", 1);
                            SceneManager.LoadScene("SLB" + PlayerPrefs.GetInt("SLB", 1));
                        }
                        else
                        {
                            SceneManager.LoadScene("SLB" + PlayerPrefs.GetInt("SLB", 1));
                            PlayerPrefs.SetInt("SLB", PlayerPrefs.GetInt("SLB", 1) + 1);
                        }
                        break;
                }
            }
            else
            {
                if ((sceneNum + 1) < 62)
                {
                    SceneManager.LoadScene((sceneNum + 1).ToString());
                    PlayerPrefs.SetInt("normal", PlayerPrefs.GetInt("normal",1) + 1);
                }
                else
                {
                    PlayerPrefs.SetInt("normal", 1);
                    SceneManager.LoadScene("1");
                }
            }
        }

        

        // 过关进入下一关时按间隔展示抖音插屏广告（平台自身仍限制 15s 启动期 / 30s 间隔）
        if (AdManager.Instance != null)
            AdManager.Instance.ShowInterstitialOnNextLevel();

        PlayerPrefs.SetInt("levelnumber", PlayerPrefs.GetInt("levelnumber", 1) + 1);
    }

    public void Restart()
    {
        // 失败/游戏内重试时按间隔展示抖音插屏广告（默认每 3 次重试尝试一次）
        if (AdManager.Instance != null)
            AdManager.Instance.ShowInterstitialOnRetry();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LevelCompleted()
    {
        ingame.SetActive(false);
        levelcomplete.SetActive(true);
    }
    public void LevelFail()
    {
        ingame.SetActive(false);
        levelfail.SetActive(true);
    }
    public void PP()
    {
        Application.OpenURL("https://unconditionalgames.blogspot.com/2020/01/privacy-policy-this-privacy-policy.html");
    }
}
