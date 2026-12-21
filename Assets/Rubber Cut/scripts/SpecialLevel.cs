using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialLevel : MonoBehaviour
{
    public static SpecialLevel instance;
    public BandManager correctBandManager, wrongBandManager;

    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

}
