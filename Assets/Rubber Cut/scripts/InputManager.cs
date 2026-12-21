using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    public SpriteRenderer aimCursor;
    public GameObject blade_Pivot, cutter;
    public float speed, speedMul;
    public bool onHold;
    Vector3 defaultPos, defaultRot, startPos, endPos, prevPos;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        prevPos = cutter.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        }
        if (Input.GetMouseButton(0))
        {
           if(HasMouseMoved())
                onHold = true;
            endPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            Vector3 diff = endPos - startPos;
            cutter.transform.position += new Vector3(0, diff.y, diff.x) * speedMul * speed * Time.deltaTime;
            Vector3 clampedPos = new Vector3(cutter.transform.position.x,
                                             Mathf.Clamp(cutter.transform.position.y, 1f, 13f),
                                             Mathf.Clamp(cutter.transform.position.z, -4f, 4f));
            cutter.transform.position = clampedPos;
            
            startPos = endPos;

            blade_Pivot.transform.right = Vector3.MoveTowards(blade_Pivot.transform.right,(cutter.transform.position - prevPos).normalized,100*Time.deltaTime);
                                         
        }

        if (Input.GetMouseButtonUp(0))
        {
            onHold = false;
        }

    }

    bool HasMouseMoved()
    {
        // 关键修复：用 isMobilePlatform 区分，而不是 platform != WindowsEditor。
        // 在 Mac 编辑器里 platform 是 OSXEditor/MacEditor，不等于 WindowsEditor，
        // 原逻辑会错误进入 Touch 分支（编辑器鼠标没有 touches），导致 onHold 永远为 false、切割射线从不发射。
        if (Application.isMobilePlatform)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Moved)
                    return true;
                if (touch.phase == TouchPhase.Stationary)
                    return false;
            }
            return false;
        }
        else
        {
            return ((Input.GetAxis("Mouse X") != 0) || (Input.GetAxis("Mouse Y") != 0));
        }
    }
}
