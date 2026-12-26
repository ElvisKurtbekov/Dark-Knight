using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    public static ActiveWeapon Instance { get; private set; }
    public bool FacingLeft { get; private set; }

    [SerializeField] private Sword sword;
    private const float SwingSeconds = .17f;
    private float lockedUntil;

    private void Awake()
    {
        Instance = this;
        sword.OnSwordSwing += FaceAttack;
    }

    private void OnDestroy()
    {
        if (sword != null) sword.OnSwordSwing -= FaceAttack;
    }

    public Sword GetActiveWeapon() => sword;

    private void FaceAttack(object sender, System.EventArgs args)
    {
        // Commit the body and blade to the direction chosen on the attack frame.
        FaceCursor();
        lockedUntil = Time.time + SwingSeconds;
    }

    private void Update()
    {
        if (!Player.Instance.IsAlive() || Time.time < lockedUntil) return;
        var move = GameInput.Instance.GetMovementVector();
        if (Mathf.Abs(move.x) > .1f)
            Face(move.x < 0f);
        else if (Mathf.Abs(move.y) <= .1f)
            FaceCursor();
        // Keep the last facing while running straight up or down.
    }

    private void FaceCursor()
    {
        Face(GameInput.Instance.GetMousePosition().x < Player.Instance.GetPlayerScreenPosition().x);
    }

    private void Face(bool left)
    {
        FacingLeft = left;
        transform.rotation = Quaternion.Euler(0, left ? 180 : 0, 0);
    }
}
