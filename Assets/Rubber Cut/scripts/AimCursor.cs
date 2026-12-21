using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimCursor : MonoBehaviour
{
    public static AimCursor instance;
    public Transform aim;
    public float rayDistance;
    public LayerMask layerMask;
    RaycastHit hit;

    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.instance.onHold)
        {
            // 关键：刀固定在 X=3 平面，带子分布在 X≈0，中间隔着约 3 个单位。
            // 必须用世界 -X 方向的射线从刀的位置跨过这段 X 空隙，才能扫到带子。
            // 同时沿 Y/Z 各偏移一点多发几道射线，降低“必须精确对齐”的门槛。
            Vector3 origin = aim.position;
            Vector3 dir = new Vector3(-1, 0, 0);
            Vector3[] offsets = new Vector3[] {
                new Vector3(0, 0, 0),
                new Vector3(0, 0.6f, 0), new Vector3(0, -0.6f, 0),
                new Vector3(0, 0, 0.6f), new Vector3(0, 0, -0.6f)
            };
            for (int i = 0; i < offsets.Length; i++)
            {
                Ray ray = new Ray(origin + offsets[i], dir);
                if (Physics.Raycast(ray, out hit, rayDistance, layerMask))
                {
                    TryCut(hit);
                    return;
                }
            }
        }
    }

    void TryCut(RaycastHit hit)
    {
        if (hit.collider.tag.Equals("Vertical") || hit.collider.tag.Equals("Diagonal"))
        {
            Color mycolor = hit.collider.GetComponent<MeshRenderer>().material.color;
            BandManager.instance.SpawnVerticalRubberband(hit.point, mycolor);
            BandManager.instance.bands.Remove(hit.collider.gameObject);
            hit.collider.gameObject.SetActive(false);
            LevelManager.instance.Invoke("checkForLevelComplete", 2.5f);
        }
        else if (hit.collider.tag.Equals("Horizontal"))
        {
            Color mycolor = hit.collider.GetComponent<MeshRenderer>().material.color;
            BandManager.instance.SpawnHorizontalRubberband(hit.point, mycolor);
            BandManager.instance.bands.Remove(hit.collider.gameObject);
            hit.collider.gameObject.SetActive(false);
            LevelManager.instance.Invoke("checkForLevelComplete", 2.5f);
        }
    }

   
}
