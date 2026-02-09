using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crusher : MonoBehaviour
{
    public Millstone Millstone;

    public List<Transform> ListPointsSpawn => Millstone.ListPointsSpawn;

    public GameObject Coin_1 => GameController.Controller.Config.PrefabCoin_1;
    public GameObject Coin_2 => GameController.Controller.Config.PrefabCoin_2;
    public GameObject Coin_3 => GameController.Controller.Config.PrefabCoin_3;

    public int CountCurrentCube = 0;
    public int CountCubePerLevel = 0;

    private int _indexCurrentPointSpawn;
    public void Init()
    {
        CountCurrentCube = 0;
        CountCubePerLevel = 0;

        StartCoroutine(GenerateCoins());
    }

    private void FixedUpdate()
    {
        Millstone.UpdateScale(CountCurrentCube);
    }

    private IEnumerator GenerateCoins()
    {
        while (true)
        {
            GameController.Controller.UiController.PlGame.SetIncome(CountCurrentCube * DataController.CoinValue * DataController.MultiplierMoney);
            while (CountCurrentCube > 0)
            {
                if(CountCurrentCube >= 3)
                {
                    SpawnCoin(Coin_3, 3);
                }
                else if (CountCurrentCube >= 2)
                {
                    SpawnCoin(Coin_2, 2);
                }
                else
                {
                    SpawnCoin(Coin_1, 1);
                }
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private void SpawnCoin(GameObject coin, int countCube)
    {
        CountCurrentCube -= countCube;
        GameData.AddCoins(countCube * DataController.CoinValue * DataController.MultiplierMoney);

        Instantiate(coin, ListPointsSpawn[_indexCurrentPointSpawn].position, Quaternion.identity, transform);

        _indexCurrentPointSpawn++;

        if (_indexCurrentPointSpawn >= ListPointsSpawn.Count)
            _indexCurrentPointSpawn = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        //if (other.tag == Irlix.Constants.TAG_PLAYER)
        //{
        //    Destroy(other.gameObject);
        //}
        if (other.tag == Irlix.Constants.TAG_CUBE)
        {
            CountCurrentCube++;
            CountCubePerLevel++;
            Destroy(other.gameObject);
        }
    }
}
