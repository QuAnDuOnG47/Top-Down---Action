using UnityEngine;

public class TranparentDetection : MonoBehaviour
{   
    private SpriteRenderer spriteRenderer;
    [Range(0f,1f)]
    public float transparentAlpha = 0.5f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found on " + gameObject.name);
        }

      

    }

    public void SetSpriteAlpha(float alpha)
    {
        if(spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerControll>())
        {
           SetSpriteAlpha(transparentAlpha);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerControll>())
        {
            SetSpriteAlpha(1f);
        }
    }
}
