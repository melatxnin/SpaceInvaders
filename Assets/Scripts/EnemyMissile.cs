using UnityEngine;

public class EnemyMissile : MonoBehaviour
{
    public float speed = 10f;
    public float minHeight = -10f;
    public float greenHeight = -10f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private string targetTag = "Player";

    public void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y > greenHeight)
        {
            spriteRenderer.color = Color.white;
        }
        else
        {
            spriteRenderer.color = Color.green;
        }

        if (transform.position.y < minHeight) ResetMissile();
    }

    public void ResetMissile()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            collision.gameObject.SetActive(false);
            ResetMissile();
            GameManager.Instance.ConsumeLife();
        }
    }
}
