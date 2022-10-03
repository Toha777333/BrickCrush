using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crusher : MonoBehaviour
{
    public List<Transform> ListPointsSpawn;

    public GameObject Coin_1 => GameController.Controller.Config.PrefabCoin_1;
    public GameObject Coin_3 => GameController.Controller.Config.PrefabCoin_3;
    public GameObject Coin_10 => GameController.Controller.Config.PrefabCoin_10;

    public int CountCurrentCube = 0;

    private int _indexCurrentPointSpawn;
    public void Init()
    {
        CountCurrentCube = 0;

        StartCoroutine(GenerateCoins());
    }

    private IEnumerator GenerateCoins()
    {
        while (true)
        {
            while(CountCurrentCube > 0)
            {
                if(CountCurrentCube >= 10)
                {
                    CountCurrentCube -= 10;
                    SpawnCoin(Coin_10);
                }
                else if (CountCurrentCube >= 3)
                {
                    CountCurrentCube -= 3;
                    SpawnCoin(Coin_3);
                }
                else
                {
                    CountCurrentCube -= 1;
                    SpawnCoin(Coin_1);
                }
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private void SpawnCoin(GameObject coin)
    {
        Instantiate(coin, ListPointsSpawn[_indexCurrentPointSpawn].position, Quaternion.identity, transform);

        _indexCurrentPointSpawn++;

        if (_indexCurrentPointSpawn >= ListPointsSpawn.Count)
            _indexCurrentPointSpawn = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == Irlix.Constants.TAG_PLAYER)
        {
            Destroy(other.gameObject);
        }
        if (other.tag == Irlix.Constants.TAG_CUBE)
        {
            CountCurrentCube++;
            Destroy(other.gameObject);
        }
    }
}
