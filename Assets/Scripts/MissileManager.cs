using UnityEngine;
using UnityEngine.InputSystem;

public class MissileManager : MonoBehaviour
{
    [Header("Missile Settings")]
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int poolSize = 5;
    [SerializeField] private AudioClip shootSFX;

    private GameObject[] missilePool;
    private InputSystem_Actions controls;

    private void Awake()
    {
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Player.Fire.performed += FireMissile;
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Fire.performed -= FireMissile;
        controls.Disable();
    }

    private void Start()
    {
        missilePool = new GameObject[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            GameObject missile = Instantiate(missilePrefab);
            missile.SetActive(false);
            missilePool[i] = missile;
        }
    }

    private void FireMissile(InputAction.CallbackContext ctx)
    {
        GameManager.Instance.playerShots++;

        for (int i = 0; i < missilePool.Length; i++)
        {
            if (!missilePool[i].activeSelf)
            {
                missilePool[i].transform.position = firePoint.position;
                missilePool[i].transform.rotation = firePoint.rotation;

                missilePool[i].SetActive(true);
                SoundManager.Instance.PlaySFX(shootSFX);

                return;
            }
        }
    }
}