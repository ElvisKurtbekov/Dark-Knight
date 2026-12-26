using UnityEngine;

// Locomotion and death stay on the original animator. Short actions overlay its sprite.
public sealed class KnightActions : MonoBehaviour
{
    private readonly Sprite[] poses = new Sprite[24];
    private SpriteRenderer body;
    private Player player;
    private Sword sword;
    private float attackEnd, hitEnd, dashEnd, dashLength;

    private void Awake()
    {
        body = GetComponent<SpriteRenderer>();
        foreach (var sprite in Resources.LoadAll<Sprite>("Cast/Knight"))
        {
            if (int.TryParse(sprite.name.Substring(6), out int i) && i >= 0 && i < poses.Length)
                poses[i] = sprite;
        }
        player = Player.Instance;
        sword = ActiveWeapon.Instance.GetActiveWeapon();
        player.OnDashStarted += Dash;
        player.OnFlashBlink += Hit;
        player.OnPlayerDeath += Die;
        sword.OnSwordSwing += Attack;
    }

    private void Attack(object sender, System.EventArgs args) => attackEnd = Time.time + .17f;
    private void Hit(object sender, System.EventArgs args) => hitEnd = Time.time + .22f;
    private void Dash(float duration)
    {
        dashLength = duration;
        dashEnd = Time.time + duration;
    }

    private void Die(object sender, System.EventArgs args)
    {
        foreach (var part in sword.GetComponentsInChildren<SpriteRenderer>(true))
            part.forceRenderingOff = true;
    }

    private void LateUpdate()
    {
        if (!player.IsAlive()) return;
        if (hitEnd > Time.time) Pose(16, hitEnd, .22f);
        else if (dashEnd > Time.time) Pose(12, dashEnd, dashLength);
        else if (attackEnd > Time.time) Pose(8, attackEnd, .17f);
    }

    private void Pose(int start, float end, float duration)
    {
        int frame = Mathf.Clamp((int)(4f * (1f - (end - Time.time) / duration)), 0, 3);
        if (poses[start + frame]) body.sprite = poses[start + frame];
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.OnDashStarted -= Dash;
            player.OnFlashBlink -= Hit;
            player.OnPlayerDeath -= Die;
        }
        if (sword != null) sword.OnSwordSwing -= Attack;
    }
}
