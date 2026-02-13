using UnityEngine;

public class PixelPerfectCollision : MonoBehaviour
{
    public SpriteRenderer shieldSprite;
    private Texture2D shieldTexture;
    public GameObject maskPrefab;
    public float yOffset = 0f;
    private Texture2D originalTexture;

    void Start()
    {
        originalTexture = shieldSprite.sprite.texture;

        shieldTexture = Instantiate(originalTexture);

        shieldSprite.sprite =
            Sprite.Create(shieldTexture,
            shieldSprite.sprite.rect,
            new Vector2(0.5f, 0.5f),
            shieldSprite.sprite.pixelsPerUnit);

        if (!shieldTexture.isReadable)
        {
            Debug.LogError("La texture du bouclier doit etre lisible !");
        }
    }

    public void ResetShield()
    {
        // On recrée une texture propre
        shieldTexture = Instantiate(originalTexture);

        shieldSprite.sprite =
            Sprite.Create(shieldTexture,
            shieldSprite.sprite.rect,
            new Vector2(0.5f, 0.5f),
            shieldSprite.sprite.pixelsPerUnit);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Missile"))
        {
            BoxCollider2D missileCollider = collision.GetComponent<BoxCollider2D>();

            if (missileCollider == null)
            {
                Debug.Log("Le missile n'a pas de Collider2D");
                return;
            }

            if (IsPixelHitAndModify(missileCollider, out Vector2 worldInpactPoint, out Vector2 uvImpactPoint))
            {
                InstantiateMaskAtPosition(worldInpactPoint);

                collision.gameObject.GetComponent<MissilePlayer>()?.ResetMissile();
                collision.gameObject.GetComponent<EnemyMissile>()?.ResetMissile();
            }
        }
    }

    private bool IsPixelHitAndModify(
        BoxCollider2D missileCollider,
        out Vector2 worldInpactPoint,
        out Vector2 uvImpactPoint)
    {
        worldInpactPoint = Vector2.zero;
        uvImpactPoint = Vector2.zero;

        Bounds missileBounds = missileCollider.bounds;

        Vector3 bottomLeft = shieldSprite.transform.InverseTransformPoint(missileBounds.min);
        Vector3 TopRight = shieldSprite.transform.InverseTransformPoint(missileBounds.max);

        bottomLeft.y += yOffset;
        TopRight.y += yOffset;

        Bounds spriteBounds = shieldSprite.sprite.bounds;
        Rect textureRect = shieldSprite.sprite.textureRect;

        float uMin = Mathf.Clamp01((bottomLeft.x - spriteBounds.min.x) / spriteBounds.size.x);
        float vMin = Mathf.Clamp01((bottomLeft.y - spriteBounds.min.y) / spriteBounds.size.y);
        float uMax = Mathf.Clamp01((TopRight.x - spriteBounds.min.x) / spriteBounds.size.x);
        float vMax = Mathf.Clamp01((TopRight.y - spriteBounds.min.y) / spriteBounds.size.y);

        uvImpactPoint = new Vector2((uMin + uMax) / 2f, (vMin + vMax) / 2f);

        worldInpactPoint = shieldSprite.transform.TransformPoint(new Vector3(
            spriteBounds.min.x + uvImpactPoint.x * spriteBounds.size.x,
            spriteBounds.min.y + uvImpactPoint.y * spriteBounds.size.y,
            0)
        );

        bool pixelModified = false;

        for (float u = uMin; u <= uMax; u += 1.0f / shieldTexture.width)
        {
            for (float v = vMin; v <= vMax; v += 1.0f / shieldTexture.height)
            {
                int x = Mathf.FloorToInt(textureRect.x + u * textureRect.width);
                int y = Mathf.FloorToInt(textureRect.y + v * textureRect.height);

                if (x >= 0 && x < shieldTexture.width
                    && y >= 0 && y < shieldTexture.height)
                {
                    Color pixel = shieldTexture.GetPixel(x, y);

                    if (pixel.a > 0)
                    {
                        shieldTexture.SetPixel(x, y, new Color(0, 0, 0, 0));
                        pixelModified = true;
                    }
                }
            }
        }

        if (pixelModified)
        {
            shieldTexture.Apply();
        }

        return pixelModified;
    }

    private void InstantiateMaskAtPosition(Vector2 worldPosition)
    {
        GameObject maskInstance = Instantiate(maskPrefab,
        worldPosition, Quaternion.identity);

        maskInstance.transform.position =
            new Vector3 (worldPosition.x, worldPosition.y, shieldSprite.transform.position.z);
    }
}
