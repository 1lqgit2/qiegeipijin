using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectTheBalls : MonoBehaviour
{
    public static CollectTheBalls instance;
    public ParticleSystem bombblast;
    public GameObject[] balls;
    public int ballReachedTin = 0;
    public bool bombBlast;


    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        ballReachedTin = 0;
        balls = GameObject.FindGameObjectsWithTag("Ball");
        SpecialLevel_UI.instance.ballsCount.text = "0/" + balls.Length;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag.Equals("Ball"))
        {
            ballReachedTin++;
            SpecialLevel_UI.instance.ballsCount.text = ballReachedTin + "/" + balls.Length;
            LevelManager.instance.Invoke("checkForLevelComplete", 1.5f);

        }

        if (other.tag.Equals("Bomb"))
        {
            bombBlast = true;
            bombblast.Play();
            LevelManager.instance.Invoke("checkForLevelComplete", 1f);
        }
    }
}
