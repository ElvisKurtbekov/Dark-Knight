using UnityEngine;
using UnityEngine.UI;

public sealed class KnightHud : MonoBehaviour
{
    public static Sprite CoinSprite { get; private set; }
    private Player player;
    private Canvas canvas;
    private RectTransform root, life, damage, highlight, coin;
    private Text total, hp;
    private int lastHP = -1, lastGold = -1;
    private float trail, pulse;
    private const float Width = 220f;
    private static readonly Color32 Brass = new Color32(184, 142, 78, 255);
    private static readonly Color32 Ink = new Color32(23, 18, 24, 246);

    private RectTransform Box(string title, float x, float y, float w, float h)
    {
        var rect = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(root, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x + w * .5f, -y - h * .5f);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    private RectTransform Art(string title, float x, float y, float w, float h, Color tint, Sprite sprite = null)
    {
        var rect = Box(title, x, y, w, h);
        var image = rect.gameObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.sprite = sprite;
        image.color = tint;
        return rect;
    }

    private Text Label(string title, float x, float y, float w, float h, int size, TextAnchor align)
    {
        var label = Box(title, x, y, w, h).gameObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.alignment = align;
        label.color = new Color32(255, 234, 187, 255);
        label.raycastTarget = false;
        label.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1,-1);
        return label;
    }

    private void Awake()
    {
        player = GetComponent<Player>();
        CoinSprite = Resources.Load<Sprite>("Treasury/Coin");
        var portrait = Resources.Load<Sprite>("Treasury/Portrait");
        canvas = new GameObject("Knight HUD", typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
        var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.matchWidthOrHeight = .65f;
        root = canvas.GetComponent<RectTransform>();
        Art("Gold backing", 78, 34, 128, 52, Brass);
        Art("Purse", 79, 35, 126, 50, Ink);
        Art("Bar shadow", 78, 27, 249, 30, Ink);
        Art("Brass rim", 80, 29, 245, 26, Brass);
        Art("Empty", 82, 31, 241, 22, new Color32(49, 24, 31, 255));
        damage = Art("Recent damage", 101, 33, Width, 18, new Color32(224, 152, 72, 255));
        life = Art("Life", 101, 33, Width, 18, new Color32(159, 34, 44, 255));
        highlight = Art("Glint", 101, 33, Width, 4, new Color32(218, 74, 64, 255));
        Art("Clasp", 319, 36, 12, 12, Brass).localRotation = Quaternion.Euler(0,0,45);
        Art("Garnet", 322, 39, 6, 6, new Color32(101,20,30,255)).localRotation = Quaternion.Euler(0,0,45);
        hp = Label("HP", 104, 29, 214, 25, 15, TextAnchor.MiddleCenter);
        coin = Art("Coin", 111, 58, 24, 24, Color.white, CoinSprite);
        total = Label("Gold", 140, 55, 64, 30, 18, TextAnchor.MiddleLeft);
        Art("Knight", 17, 12, 94, 94, Color.white, portrait);
        canvas.enabled = false;
    }

    private static void Fill(RectTransform rect, float fraction)
    {
        float w = Width * Mathf.Clamp01(fraction);
        rect.sizeDelta = new Vector2(w, rect.sizeDelta.y);
        rect.anchoredPosition = new Vector2(101f + w * .5f, rect.anchoredPosition.y);
    }

    private void LateUpdate()
    {
        canvas.enabled = Time.timeScale > 0f && player.IsAlive();
        if (!canvas.enabled) return;
        float ratio = player.CurrentHealth / (float)Mathf.Max(1, player.MaxHealth);
        if (lastHP != player.CurrentHealth)
        {
            lastHP = player.CurrentHealth;
            hp.text = lastHP + " / " + player.MaxHealth;
            Fill(life, ratio);
            Fill(highlight, ratio);
            trail = Mathf.Max(trail, ratio);
        }
        trail = Mathf.MoveTowards(trail, ratio, .55f * Time.deltaTime);
        Fill(damage, trail);
        if (lastGold != player.Coins)
        {
            if (lastGold >= 0) pulse = 1f;
            lastGold = player.Coins;
            total.text = lastGold.ToString();
        }
        pulse = Mathf.MoveTowards(pulse, 0f, 4f * Time.deltaTime);
        coin.localScale = Vector3.one * (1f + .24f * pulse);
    }

    private void OnDestroy()
    {
        if (canvas) Destroy(canvas.gameObject);
    }
}
