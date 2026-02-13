using System.Collections;
using UnityEngine;

public class UFOManager : MonoBehaviour
{
    public GameObject ufoPrefab;

    private int nextSpawnThreshold = 15;

    private GameObject currentUFO;
    private int shotsAtLastSpawn = 0;
    private int shotsRequired = 15;

    void Update()
    {
        if (currentUFO != null && currentUFO.activeInHierarchy)
            return;

        int shotsSinceLastSpawn = GameManager.Instance.playerShots - shotsAtLastSpawn;

        if (shotsSinceLastSpawn >= shotsRequired)
        {
            currentUFO = Instantiate(ufoPrefab);

            shotsAtLastSpawn = GameManager.Instance.playerShots;

            shotsRequired = Random.Range(12, 20);
        }
    }
}
