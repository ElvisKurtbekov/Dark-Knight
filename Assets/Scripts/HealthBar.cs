using UnityEngine;

// Bar dimensions use the 16-pixel world grid.
public sealed class HealthBar : MonoBehaviour
{
    private const float Pixel = 1f / 16f;
    private static Sprite square;
    private Transform frame;
    private Transform fill;
    private int maximum;
    private int width;
    private bool alive;

    public static HealthBar Attach(Transform owner, int maxHealth, bool hero)
    {
        var bar = owner.gameObject.AddComponent<HealthBar>();
        bar.maximum = Mathf.Max(1, maxHealth);
        bar.width = hero ? 18 : 15;
        // Anchor to the feet so animation frames and weapon swings cannot move the bar.
        bar.frame = new GameObject("Health").transform;
        bar.frame.SetParent(owner, false);
        bar.frame.localPosition = Vector3.up * ((hero ? 38 : 41) * Pixel);
        bar.Strip("Rim", bar.width + 2, 4, new Color32(30, 25, 38, 210), 10);
        bar.Strip("Track", bar.width, 2, new Color32(71, 51, 57, 245), 11);
        bar.fill = bar.Strip("Life", bar.width, 2, hero
            ? new Color32(138, 178, 141, 245)
            : new Color32(177, 94, 83, 242), 12);
        bar.SetHealth(maxHealth);
        return bar;
    }

    private Transform Strip(string title, int w, int h, Color32 tint, int order)
    {
        if (square == null)
        {
            var texture = Texture2D.whiteTexture;
            square = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0, .5f), texture.width, 0, SpriteMeshType.FullRect);
            square.name = "Health pixel";
        }
        var part = new GameObject(title).AddComponent<SpriteRenderer>();
        part.transform.SetParent(frame, false);
        part.transform.localPosition = Vector3.left * (w * Pixel / 2f);
        part.transform.localScale = new Vector3(w * Pixel, h * Pixel, 1);
        part.sprite = square;
        part.sortingOrder = order;
        part.color = tint;
        return part.transform;
    }

    public void SetHealth(int current)
    {
        alive = current > 0;
        int pixels = Mathf.Clamp(Mathf.RoundToInt(width * (float)current / maximum), 1, width);
        fill.localScale = new Vector3(pixels * Pixel, 2 * Pixel, 1);
        UpdateVisibility();
    }

    private void LateUpdate() => UpdateVisibility();

    private void UpdateVisibility()
    {
        bool visible = alive && Time.timeScale > 0f;
        if (frame.gameObject.activeSelf != visible) frame.gameObject.SetActive(visible);
    }
}
