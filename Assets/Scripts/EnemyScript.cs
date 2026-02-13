using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public EnemyData.EnemyType EnemyType;
    public int ScoreData;
    public Sprite sprite01;
    public Sprite sprite02;
    private SpriteRenderer spriteRenderer;
    private bool isSprite01;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite01;
            isSprite01 = true;
            isSprite01 = true;
        }
    }

    public void ChangeSprite()
    {
        isSprite01 = !isSprite01;
        spriteRenderer.sprite = isSprite01 ? sprite01 : sprite02;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.gameObject.SetActive(false);
            GameManager.Instance.GameOver();
        }
    }
}