using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    public enum LevelType {Normal, Numbers, ShapesIdentifier, Balls };
    public LevelType thisLevelType;
    public GameObject levelObj;
    public ParticleSystem confettiBlast, explosionPurple;
    public bool stopIt, rotateIt;
    private Vector3 defaultRot;

    private void Awake()
    {
        instance = this;
        defaultRot = levelObj.transform.eulerAngles;

        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName.Contains("SLN"))
        {
            thisLevelType = LevelType.Numbers;
        }
        else if (sceneName.Contains("SLMS"))
        {
            thisLevelType = LevelType.ShapesIdentifier;
        }
        else if (sceneName.Contains("SLB"))
        {
            thisLevelType = LevelType.Balls;
        }
        else
        {
            thisLevelType = LevelType.Normal;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (levelObj.activeInHierarchy && rotateIt)
            levelObj.transform.Rotate(Vector3.up * 25f * Time.deltaTime);
    }

    public void checkForLevelComplete()
    {
        if (stopIt)
            return;

        switch (thisLevelType)
        {
            case LevelType.Normal:
                if (BandManager.instance.totalBands == 0 && !stopIt)
                {
                    stopIt = true;
                    if (levelObj)
                    {
                        levelObj.transform.eulerAngles = defaultRot;
                        levelObj.GetComponent<Animator>().enabled = true;
                    }
                    confettiBlast.Play();
                    explosionPurple.Play();

                    UIManager.instance.Invoke("LevelCompleted", 2f);
                }
                break;
            case LevelType.Numbers:
                if (SpecialLevel.instance.correctBandManager.totalBands == 0 && !stopIt)
                {
                    stopIt = true;
                    confettiBlast.Play();
                    explosionPurple.Play();
                    levelObj.GetComponent<Animator>().enabled = true;
                    UIManager.instance.Invoke("LevelCompleted", 2f);
                }
                else if (SpecialLevel.instance.wrongBandManager.totalBands == 0 && !stopIt)
                {
                    stopIt = true;
                    UIManager.instance.Invoke("LevelFail", 2f);
                }
                break;
            case LevelType.ShapesIdentifier:
                if (SpecialLevel.instance.correctBandManager.totalBands == 0 && !stopIt)
                {
                    stopIt = true;
                    confettiBlast.Play();
                    explosionPurple.Play();
                    levelObj.GetComponent<Animator>().enabled = true;
                    UIManager.instance.Invoke("LevelCompleted", 1.5f);
                }
                else if (SpecialLevel.instance.wrongBandManager.totalBands == 0 && !stopIt)
                {
                    stopIt = true;
                    UIManager.instance.Invoke("LevelFail", 0.75f);
                }
                break;
            case LevelType.Balls:
                if (CollectTheBalls.instance.balls.Length == CollectTheBalls.instance.ballReachedTin)
                {
                    stopIt = true;
                    confettiBlast.Play();
                    explosionPurple.Play();
                    UIManager.instance.Invoke("LevelCompleted", 2f);
                }
                if (CollectTheBalls.instance.bombBlast)
                {
                    stopIt = true;
                    UIManager.instance.Invoke("LevelFail", 2f);
                }
                break;
        }
       
    }
}
