using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpecialLevel_UI : MonoBehaviour
{
    public static SpecialLevel_UI instance;
    public Image leftNum, rightNum, operationSign, equalTo;
    public Sprite[] numbers, operationSigns;
    public GameObject[] numbersPrefab;
    public TextMeshPro timeCountDown;
    public Text ballsCount;
    private float timeLimit = 12f;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    //void Update()
    //{
    //    timeLimit -= Time.deltaTime;
    //    if (timeLimit <= 0)
    //    {
    //        operationSign.sprite = numbers[Random.Range(0, operationSigns.Length)];
    //        timeLimit = 10f;
    //        timeCountDown.text = "00:" + timeLimit;
    //    }
    //    timeCountDown.text = "00:" + Mathf.Abs(timeLimit);
    //}
}
