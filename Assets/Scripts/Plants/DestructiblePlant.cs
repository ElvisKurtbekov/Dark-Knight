using System;

using NavMeshPlus.Components;
using UnityEngine;

public class DestructiblePlant : MonoBehaviour
{
    public event EventHandler OnDestructibleTakeDamage;

    private bool _destroyed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_destroyed && collision.TryGetComponent<Sword>(out _))
        {
            _destroyed = true;
            if (TryGetComponent(out NavMeshModifierVolume volume) && NavMeshSurfaceManagement.Instance != null)
                NavMeshSurfaceManagement.Instance.RemoveObstacle(volume);

            OnDestructibleTakeDamage?.Invoke(this, EventArgs.Empty);
            GoldPickup.Drop(transform.position);
            Destroy(gameObject);
        }
    }
}