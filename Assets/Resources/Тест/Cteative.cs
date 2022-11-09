using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cteative : MonoBehaviour
{
    public GameObject Target;
    public Animator HandAnimator;

    public Transform TrArrow;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
            Target.SetActive(true);

        if (Input.GetKeyDown(KeyCode.S))
            HandAnimator.SetTrigger("Click");

        if (Input.GetKeyDown(KeyCode.D))
            Target.SetActive(false);
    }

    public void OnClickToSaw()
    {
        Vector3 pos = GameController.Controller.LevelController.CurrentLevel.PointSpawnSaw.transform.position;
        pos.z = 0;
        pos.y += 2;
        Instantiate(TrArrow, pos, Quaternion.identity);
        GameController.Controller.UiController.PlMenu.ShopDefault.BuySizeSaw();

    }
}
