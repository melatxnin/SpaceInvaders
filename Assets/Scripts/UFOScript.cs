using UnityEngine;

public class UFOScript : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public float baseSpeed = 4f;
    private float speed;

    private bool movingRight;

    private void OnEnable()
    {
        currentHealth = maxHealth;

        speed = baseSpeed + 
                (GameManager.Instance.currentLevel - 1) * 0.5f;

        movingRight = Random.value > 0.5f;

        float startX = movingRight ? -11f : 11f;
        transform.position = new Vector3(startX, 8f, 0);
    }

    void Update()
    {
        if (GameManager.Instance.IsPaused) return;

        Vector3 dir = movingRight ? Vector3.right : Vector3.left;
        transform.Translate(dir * speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x) > 12f)
        {
            gameObject.SetActive(false);
        }
    }

    public void TakeDamage()
    {
        currentHealth--;

        if (currentHealth <= 0)
        {
            AwardPoints();
            gameObject.SetActive(false);
        }
    }

    private void AwardPoints()
    {
        int hitsTaken = maxHealth - currentHealth;

        int points;

        if (hitsTaken == 1)
            points = 300;
        else if (hitsTaken == 2)
            points = 200;
        else
            points = 100;

        GameManager.Instance.AddScore(points);
    }
}
