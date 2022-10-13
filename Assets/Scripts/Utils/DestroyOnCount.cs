using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOnCount : MonoBehaviour
{
    [SerializeField] private float destroyTime = 5;

    private void Awake()
    {
        Invoke("DestroyThis", destroyTime);
    }

    private void DestroyThis()
    {
        Destroy(this.gameObject);
    }
}
