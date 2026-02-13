using System.Collections;
using UnityEngine;

public class MissilePlayer : MonoBehaviour
{
    public float speed = 10f;
    public float maxHeight = 10f;
    public float greenHeight = 10f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private string targetTag = "Enemy";
    [SerializeField] private AudioClip enemyDeadSFX;
    [SerializeField] private GameObject explosionProjectile;
    [SerializeField] private GameObject spriteDeadEnemyPrefab;

    public void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        if (transform.position.y > greenHeight)
        {
            spriteRenderer.color = Color.white;
        }
        else
        {
            spriteRenderer.color = Color.green;
        }


        if (transform.position.y > maxHeight)
        {
            ExplosionProjectileShow();
            ResetMissile();
        }
    }

    private void ExplosionProjectileShow()
    {
        Instantiate(explosionProjectile, transform.position, Quaternion.identity);
    }

    public void ResetMissile()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("UFO"))
        {
            collision.GetComponent<UFOScript>().TakeDamage();
            ResetMissile();
            return;
        }

        if (collision.CompareTag(targetTag))
        {
            EnemyManager enemyManager = FindFirstObjectByType<EnemyManager>();
            if (enemyManager != null)
            {
                GameObject go = collision.GetComponent<EnemyScript>().EnemyType.prefab;
                enemyManager.ReturnEnemy(collision.gameObject, go);
                Instantiate(spriteDeadEnemyPrefab, collision.transform.position, Quaternion.identity);
                SoundManager.Instance.PlaySFX(enemyDeadSFX);
            }
            
            ResetMissile();
        }
    }
}
