using System;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(EnemyAi))]
public class EnemyEntity : MonoBehaviour
{
    public event EventHandler OnTakeHit;
    public event EventHandler OnDeath;

    [SerializeField] private EnemySO enemySO;
    private PolygonCollider2D _polygonCollider2D;
    private BoxCollider2D _boxCollider2D;
    private EnemyAi _enemyAi;

    private int _currentHealth;
    private HealthBar _healthBar;

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _enemyAi = GetComponent<EnemyAi>();
    }

    private void Start()
    {
        _currentHealth = enemySO.enemyHealth;
        _healthBar = HealthBar.Attach(transform, _currentHealth, hero: false);
    }

    // The short sword window can last only one physics step.
    private void OnTriggerEnter2D(Collider2D collision) => TryContactDamage(collision);
    private void OnTriggerStay2D(Collider2D collision) => TryContactDamage(collision);

    private void TryContactDamage(Collider2D collision)
    {
        if (_currentHealth > 0 && collision.TryGetComponent(out Player player))
        {
            player.TakeDamage(transform, enemySO.enemyDamageAmount);
        }
    }

    public void TakeDamage(int damage)
    {
        if (_currentHealth <= 0) return;
        _currentHealth = Mathf.Max(0, _currentHealth - damage);
        _healthBar.SetHealth(_currentHealth);
        // A hit can interrupt the animation before its blade-off event.
        PolygonColliderTurnOff();
        OnTakeHit?.Invoke(this, EventArgs.Empty);
        DetectDeath();
    }
    public void PolygonColliderTurnOff()
    {
        _polygonCollider2D.enabled = false;
    }

    public void PolygonColliderTurnOn()
    {
        _polygonCollider2D.enabled = _currentHealth > 0;
    }

    private void DetectDeath() 
    {
        if (_currentHealth == 0)
        {
            _boxCollider2D.enabled = false;
            _polygonCollider2D.enabled = false;

            _enemyAi.SetDeathState();

            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}
