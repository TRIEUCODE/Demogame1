using UnityEngine;

public class Blinking : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Lấy SpriteRenderer của chính object này
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Bật / tắt sprite liên tục mỗi frame
        spriteRenderer.enabled = !spriteRenderer.enabled;
    }
}
