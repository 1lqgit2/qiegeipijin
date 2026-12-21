using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FIMSpace.FTail;

public class Ground : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.collider.tag.Equals("Bone"))
        {
            StartCoroutine(StopCollision(collision));
        }
    }

    IEnumerator StopCollision(Collision collision)
    {
        yield return new WaitForSeconds(1f);
        
        //print(collision.gameObject.tag);
        if (collision.collider.tag != "Ball")
            collision.transform.root.GetComponent<RubberBand>().tailAnimator.enabled = false;
    }
}
