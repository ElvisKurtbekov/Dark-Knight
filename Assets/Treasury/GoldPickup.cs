using UnityEngine;

public sealed class GoldPickup : MonoBehaviour
{
    private Vector3 origin;
    private float age;
    private bool attracted;
    private const float PopTime = .42f;

    public static void Drop(Vector3 position)
    {
        var sprite = KnightHud.CoinSprite;
        if (!sprite) return;
        var item = new GameObject("Gold coin");
        item.transform.position = position;
        var art = item.AddComponent<SpriteRenderer>();
        art.sprite = sprite;
        art.sortingOrder = 6;
        item.AddComponent<GoldPickup>().origin = position;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        age += dt;
        float t = Mathf.Clamp01(age / PopTime);
        float spin = .25f + .75f * Mathf.Abs(Mathf.Cos(t * Mathf.PI * 2f));
        transform.localScale = new Vector3(spin, 1, 1);
        if (!attracted)
        {
            float y = .32f + 3.2f * t * (1f - t) + .065f * Mathf.Sin(age * 4f);
            transform.position = origin + Vector3.up * y;
        }
        var player = Player.Instance;
        if (age < PopTime || !player || !player.IsAlive()) return;
        Vector3 target = player.transform.position + Vector3.up * .74f;
        if (!attracted && ((Vector2)(player.transform.position - origin)).sqrMagnitude > 2.4f * 2.4f) return;
        attracted = true;
        transform.position = Vector3.MoveTowards(transform.position, target, 15f * dt);
        if ((target - transform.position).sqrMagnitude > .025f) return;
        player.CollectCoin();
        Destroy(gameObject);
    }
}
