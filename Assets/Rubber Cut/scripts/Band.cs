using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Band : MonoBehaviour
{
    public GameObject band;

    public Transform myTarget ;  // drag the target here
    float shootAngle  = 90f;  // elevation angle

    private void Start()
    {
        
    }

    Vector3 BallisticVel(Transform target, float angle) {
        var dir = target.position - transform.position; // get target direction
        var h = dir.y;  // get height difference
        dir.y = 0;  // retain only the horizontal direction
        var dist = dir.magnitude;  // get horizontal distance
        dir.y = dist;  // set elevation to 45 degrees
        dist += h;  // correct for different heights
        var vel = Mathf.Sqrt(dist * Physics.gravity.magnitude);
        return vel * dir.normalized;  // returns Vector3 velocity
    }

    public

    void Update()
    {
        if (Input.GetKeyDown("b"))
        {  // press b to shoot
            GameObject ball  = Instantiate(band, new Vector3(0,5,0), Quaternion.identity);
            ball.GetComponent<Rigidbody>().isKinematic = false;
            print(BallisticVel(myTarget, shootAngle));
            ball.GetComponent<Rigidbody>().velocity =new Vector3( BallisticVel(myTarget, shootAngle).x - 2f, BallisticVel(myTarget, shootAngle).y*2f, BallisticVel(myTarget, shootAngle).z )  ;

            Destroy(ball, 10);
        }
    }
}
