using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public Transform TrCube;
    public Collider CoCube;
    public Rigidbody RbCube;
    public MeshRenderer RenderCube;

    public bool isTrigget = false;
    void Start()
    {
        
    }

    //private void Update()
    //{
    //    if (transform.position.y < 0)
    //        Destroy(gameObject);
    //}

    private void OnCollisionEnter(Collision collision)
    {
        //if (isTrigget || collision.transform.tag != Irlix.Constants.TAG_PLAYER)
        //    return;

        //isTrigget = true;

        //Invoke("DisableTrigget", 1);
        //Debug.Log($"Cube OnCollisionEnter {collision.contacts}");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isTrigget || other.tag != Irlix.Constants.TAG_PLAYER)
            return;

        isTrigget = true;
        Invoke("DisableTrigget",.1f);
        //Debug.Log($"Cube OnTriggerEnter");

    }

    private void DisableTrigget()
    {
        //transform.position += Vector3.forward;
        CoCube.isTrigger = false;
        RbCube.isKinematic = false;

        Invoke("DisableCollider", .1f);
    }

    private void DisableCollider()
    {
        CoCube.gameObject.SetActive(false);
    }
}
