using System.Collections;
using UnityEngine;

public class TransparencyDetection : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float transparencyAmount = 0.8f;
    [SerializeField] private float fadeTime = 0.5f;
    private SpriteRenderer _spriteRenderer;
    private float _originalAlpha;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalAlpha = _spriteRenderer.color.a;
    }

    private void OnTriggerEnter2D(Collider2D other) => Fade(other, transparencyAmount);
    private void OnTriggerExit2D(Collider2D other) => Fade(other, _originalAlpha);

    private void Fade(Collider2D other, float target)
    {
        // Physics can dispatch a final exit after the tree has been deactivated.
        if (!isActiveAndEnabled || !gameObject.activeInHierarchy || !_spriteRenderer) return;
        if (!(other is CapsuleCollider2D) || !other.TryGetComponent<Player>(out _)) return;
        StopAllCoroutines();
        if (fadeTime <= 0f) SetAlpha(target);
        else StartCoroutine(FadeRoutine(target));
    }

    private IEnumerator FadeRoutine(float target)
    {
        float start = _spriteRenderer.color.a;
        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            SetAlpha(Mathf.Lerp(start, target, elapsed / fadeTime));
            yield return null;
        }
        SetAlpha(target);
    }

    private void SetAlpha(float alpha)
    {
        var color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (_spriteRenderer) SetAlpha(_originalAlpha);
    }
}
