using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    private GameObject player;
    private float playerBoundaryX;

    public EnemyPool enemyPool;
    public int rows = 5;
    public int cols = 11;
    public float spacing = 1.5f;
    public float _stepDistance = 0.5f;
    public float stepDistanceVertical = 1f;

    public Vector2 startPosition = new Vector2 (-6.5f, 7.5f);

    private GameObject[,] enemies;
    private bool isPaused = false;
    private bool isExploding = false;

    private int remainingEnemies;

    private enum MoveState { MoveRight, MoveLeft }
    private MoveState currentState = MoveState.MoveRight;

    public GameObject[] missilePrefabs;

    public Transform missilePoint;
    public float missileInterval = 2.0f;

    public AudioClip speed1sound;
    public AudioClip speed2sound;
    public AudioClip speed3sound;

    [SerializeField]
    private float baseStepDistance = 0.5f;

    private float currentStepDistance;

    private void Start()
    {
        playerBoundaryX = player.GetComponent<PlayerScript>().boundary;
        enemies = new GameObject[rows, cols];
    }

    private void Sound()
    {
        if (remainingEnemies > 40)
        {
            SoundManager.Instance.PlaySFX(speed1sound);
        }
        else if (remainingEnemies > 20)
        {
            SoundManager.Instance.PlaySFX(speed2sound);
        }
        else
        {
            SoundManager.Instance.PlaySFX(speed3sound);
        }
    }

    private void SpawnEnemies()
    {
        var enemyTypes = enemyPool.GetEnemyTypes();

        for (int row = 0; row < rows; row++)
        {
            var enemyType = GetEnemyTypeForRow(row, enemyTypes);
            
            for (int col = 0; col < cols; col++)
            {
                GameObject enemy = enemyPool.GetEnemy(enemyType.prefab);

                if (enemy != null)
                {
                    float xPos = startPosition.x + (col * spacing);
                    float yPos = startPosition.y - (row * spacing);

                    Debug.Log($"[EnemyManager] {enemy.name} est Ã  la position X: {xPos}; Y: {yPos}");

                    enemy.transform.position = new Vector3(xPos, yPos, 0);

                    EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
                    if (enemyScript != null)
                    {
                        enemyScript.EnemyType = enemyType;
                        enemyScript.ScoreData = enemyType.points;
                        enemyScript.ScoreData += (GameManager.Instance.currentLevel - 1) * 10;
                    }

                    enemies[row, col] = enemy;
                    remainingEnemies++;
                }
            }
        }
    }

    IEnumerator HandleEnemyMovement()
    {
        while (GameManager.Instance.gameOver == false)
        {
            yield return new WaitUntil(() => !GameManager.Instance.IsPaused && !isExploding);

            bool boundaryReached = false;

            for (int row = rows - 1; row >= 0; row--)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (enemies[row, col] != null && enemies[row, col].activeSelf)
                    {
                        Vector3 direction = currentState == MoveState.MoveRight ? Vector3.right : Vector3.left;

                        MoveEnemy(enemies[row, col], direction, currentStepDistance);

                        EnemyScript enemyScript = enemies[row, col].GetComponent<EnemyScript>();
                        if (enemyScript != null) enemyScript.ChangeSprite();

                        if (ReachedBoundery(enemies[row, col])) boundaryReached = true;

                        yield return null;
                    }
                }
            }

            Sound();

            if (boundaryReached)
            {
                yield return MoveAllEnemiesDown();
                currentState = currentState == MoveState.MoveRight ? MoveState.MoveLeft : MoveState.MoveRight;
            }
        }
    }

    IEnumerator MoveAllEnemiesDown()
    {
        for (int row = rows - 1; row >= 0; row--)
        {
            for (int col = 0; col < cols; col++)
            {
                if (enemies[row, col] != null && enemies[row, col].activeSelf)
                {
                    Vector3 direction = Vector3.down;

                    MoveEnemy(enemies[row, col], direction, stepDistanceVertical);

                    yield return null;
                }
            }
        }
    }

    IEnumerator EnemyShooting()
    {
        while (true)
        {
            yield return new WaitUntil(() => !GameManager.Instance.IsPaused
                && !isExploding);

            yield return new WaitForSeconds(Random.Range(missileInterval, missileInterval*2));

            List<GameObject> shooters = GetBottomEnemies();

            if (shooters.Count > 0 && !GameManager.Instance.IsPaused && !isExploding)
            {
                GameObject shooter = shooters[Random.Range(0, shooters.Count)];

                FireMissile(shooter);
            }
        }
    }

    public void StartNextLevel(int level)
    {
        StopAllCoroutines();

        ClearAllEnemies();

        currentState = MoveState.MoveRight;

        missileInterval = Mathf.Max(0.5f, 2.0f - (level * 0.3f));
        currentStepDistance = baseStepDistance + (level - 1) * 0.1f;

        remainingEnemies = 0;

        SpawnEnemies();

        StartCoroutine(HandleEnemyMovement());
        StartCoroutine(EnemyShooting());
    }

    public void ClearAllEnemies()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                GameObject enemy = enemies[row, col];

                if (enemy != null)
                {
                    enemyPool.ReturnToPool(enemy, enemy.GetComponent<EnemyScript>().EnemyType.prefab);

                    enemies[row, col] = null;
                }
            }
        }

        remainingEnemies = 0;

        isExploding = false;
    }

    private List<GameObject> GetBottomEnemies()
    {
        List<GameObject> bottomEnemies = new List<GameObject>();
        
        for (int col = 0; col < cols; col++)
        {
            for (int row = rows - 1; row >= 0; row--)
            {
                if (enemies[row, col] != null && enemies[row, col].activeSelf)
                {
                    bottomEnemies.Add(enemies[row, col]);
                    break;
                }
            }
        }

        return bottomEnemies;
    }

    private void FireMissile(GameObject shooter)
    {
        Transform firePoint = shooter.transform.Find("FirePoint");

        if (firePoint == null)
            return;

        int randomIndex = Random.Range(0, missilePrefabs.Length);

        Instantiate(
            missilePrefabs[randomIndex],
            firePoint.position,
            Quaternion.identity
        );
    }

    private void MoveEnemy(GameObject enemy, Vector3 direction, float stepDistance)
    {
        Vector3 newPosition = enemy.transform.position + direction * stepDistance;

        newPosition.x = Mathf.Round(newPosition.x * 100f) / 100f;
        newPosition.y = Mathf.Round(newPosition.y * 100f) / 100f;
        newPosition.z = Mathf.Round(newPosition.z * 100f) / 100f;

        enemy.transform.position = newPosition;
    }

    public void ReturnEnemy(GameObject enemy, GameObject prefab)
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (enemies[row, col] == enemy)
                {
                    enemies[row, col] = null;
                }
            }
        }

        GameManager.Instance.AddScore(enemy.GetComponent<EnemyScript>().ScoreData);

        enemyPool.ReturnToPool(enemy, prefab);

        remainingEnemies--;

        if (remainingEnemies <= 0)
        {
            GameManager.Instance.CompletedLevel();
        }

        if (!isExploding)
        {
            StartCoroutine(ExplosionCoroutine());
        }

    }

    private bool ReachedBoundery(GameObject enemy)
    {
        float xPos = enemy.transform.position.x;

        if (currentState == MoveState.MoveRight && xPos >= playerBoundaryX)
        {
            return true;
        }

        if (currentState == MoveState.MoveLeft && xPos <= -playerBoundaryX)
        {
            return true;
        }

        return false;
    }

    private EnemyData.EnemyType GetEnemyTypeForRow(int row, List<EnemyData.EnemyType> enemyTypes)
    {
        if (row == 0)
        {
            return enemyTypes[2];
        }
        else if (row <= 2)
        {
            return enemyTypes[1];
        }
        else
        {
            return enemyTypes[0];
        }
    }

    IEnumerator ExplosionCoroutine()
    {
        isExploding = true;
        int d = 17;

        while (d > 0)
        {
            d--;
            yield return new WaitForEndOfFrame();
        }

        isExploding = false;
    }
}