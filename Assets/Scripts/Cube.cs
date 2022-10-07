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
    private float _currentDurability;
    private float _time;
        
    public void Init(Color color, float sizeCube)
    {
        TrCube.localScale = Vector3.one * sizeCube;
        RenderCube.material.color = color;
        _currentDurability = GameController.Controller.Config.CubeDurability;
        _time = 0;
    }

    private void OnTriggerStay(Collider other)
    {
        //if (other.tag == Irlix.Constants.TAG_TRANSPORTER)
        //{
        //    RbCube.AddForce(2,5, 0);
        //}

        if (other.tag != Irlix.Constants.TAG_PLAYER)
            return;

        if (_time == 0)
        {
            _time = Time.time;
            return;
        }

        _currentDurability -= (Time.time - _time) * DataController.DamageSaw;
        _time = Time.time;

        if (_currentDurability <= 0)
            DisableTrigget();
    }

    private void OnCollisionStay(Collision collision)
    {
        var temp = collision.transform;
        if (temp.tag == Irlix.Constants.TAG_TRANSPORTER)
        {
            if(temp.position.x < 0)
                RbCube.AddForce(DataController.TreadmillSpeed, 5, 0);
            else
                RbCube.AddForce(-DataController.TreadmillSpeed, 5, 0);
        }
    }


    private void DisableTrigget()
    {
        CoCube.isTrigger = false; // отключает внутренний триггер чтобы пила поулчила данные
        RbCube.isKinematic = false;
        RbCube.constraints = RigidbodyConstraints.None;
        GameController.Controller.LevelController.CurrentLevel.KnockCubes();

        Invoke("DisableCollider", .1f);
    }

    private void DisableCollider()
    {
        CoCube.gameObject.SetActive(false);
    }
}
