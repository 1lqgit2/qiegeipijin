using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BandManager : MonoBehaviour
{
    public static BandManager instance;

    // public float rayOffset;
    // public List<Animator> endAnimation;
    // public bool ballObject;
    // public GameObject balloonParticle;
    public GameObject vBand, hBand;

    public Transform myTarget;  // drag the target here
    public List<GameObject> bands;
    public int totalBands;
    public float heightMul;
    private float shootAngle = 90f;
    private GameObject[] hBands;
    private GameObject[] vBands;
    private GameObject[] dBands;
    private GameObject[] balloons;
    
    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        TotalBandsPresent();
    }

    // Update is called once per frame
    void Update()
    {
        totalBands = bands.Count;
        bands.RemoveAll(item => !item.activeInHierarchy);
    }

    public void TotalBandsPresent()
    {
        switch (LevelManager.instance.thisLevelType)
        {
            case LevelManager.LevelType.Normal:
                hBands = GameObject.FindGameObjectsWithTag("Horizontal");
                vBands = GameObject.FindGameObjectsWithTag("Vertical");
                dBands = GameObject.FindGameObjectsWithTag("Diagonal");

                var tempbands = hBands.Concat(vBands).ToArray();
                var totalbands = tempbands.Concat(dBands).ToArray();

                bands = totalbands.ToList();

                totalBands = bands.Count;
                break;
            case LevelManager.LevelType.Numbers:
                break;
            case LevelManager.LevelType.ShapesIdentifier:
                break;
            case LevelManager.LevelType.Balls:
                break;

        }
    }

    Vector3 BallisticVel(Transform target, float angle)
    {
        var dir = target.position - transform.position; // get target direction
        var h = dir.y;  // get height difference
        dir.y = 0;  // retain only the horizontal direction
        var dist = dir.magnitude;  // get horizontal distance
        dir.y = dist;  // set elevation to 45 degrees
        dist += h;  // correct for different heights
        var vel = Mathf.Sqrt(dist * Physics.gravity.magnitude);
        return vel * dir.normalized;  // returns Vector3 velocity
    }

    public void SpawnVerticalRubberband( Vector3 point, Color color)
    {
        GameObject band = Instantiate(vBand, point, Quaternion.identity);
        band.SetActive(true);
        band.GetComponent<RubberBand>().rb.isKinematic = false;
       // print(new Vector3(BallisticVel(myTarget, shootAngle).x , BallisticVel(myTarget, shootAngle).y * heightMul, 0));
        band.GetComponent<RubberBand>().rb.velocity = new Vector3(BallisticVel(myTarget, shootAngle).x - 2f, BallisticVel(myTarget, shootAngle).y * heightMul, 0);
        band.GetComponent<RubberBand>().mycolor = color;
        band.GetComponent<RubberBand>().skinnedMeshRenderer.material.color = color;
        band.SetActive(true);
        Vibrate();
       // print(BallisticVel(myTarget, shootAngle));
    }

    Vector3 BallisticVel_Horizontal(Transform target, float angle)
    {
        var dir = target.position - transform.position; // get target direction
        var h = dir.y;  // get height difference
        dir.y = 0;  // retain only the horizontal direction
        var dist = dir.magnitude;  // get horizontal distance
        dir.y = dist;  // set elevation to 45 degrees
        dist += h;  // correct for different heights
        var vel = Mathf.Sqrt(dist * Physics.gravity.magnitude);
        return vel * dir.normalized;  // returns Vector3 velocity
    }

    public void SpawnHorizontalRubberband( Vector3 point, Color color)
    {
        GameObject band = Instantiate(hBand, point, Quaternion.Euler(90f,0,0));
        band.GetComponent<RubberBand>().rb.isKinematic = false;
        band.GetComponent<RubberBand>().rb.velocity = new Vector3(BallisticVel(myTarget, shootAngle).x - 2f, 0 , BallisticVel(myTarget, shootAngle).z);
        band.GetComponent<RubberBand>().mycolor = color;
        band.GetComponent<RubberBand>().skinnedMeshRenderer.material.color = color;
        band.SetActive(true);
        Vibrate();
        // print(BallisticVel(myTarget, shootAngle));
    }

    public void Vibrate()
    {
        if (Application.platform == RuntimePlatform.Android)
            Vibration.Vibrate(20);
    }
}
