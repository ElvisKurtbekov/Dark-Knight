using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GameInput))]
public sealed class ForestScore : MonoBehaviour
{
    private const float EnterSeconds = 1.15f;
    private const float LeaveSeconds = 2.4f;
    private const float ReleaseDelay = 1.1f;
    private const float ForestVolume = .34f;
    private const float HuntVolume = .32f;
    private static readonly HashSet<EnemyAi> enemies = new HashSet<EnemyAi>();
    private AudioSource forest;
    private AudioSource hunt;
    private float hold;
    private float mix;
    private float gain;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEnemies() => enemies.Clear();

    public static void Register(EnemyAi enemy) => enemies.Add(enemy);
    public static void Unregister(EnemyAi enemy) => enemies.Remove(enemy);

    private static bool InCombat()
    {
        foreach (var enemy in enemies)
            if (enemy != null && enemy.IsEngaged) return true;
        return false;
    }

    private AudioSource CreateTrack(string track)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
        source.clip = Resources.Load<AudioClip>("DarkKnightMusic/" + track);
        if (!source.clip) Debug.LogError("Missing music: " + track);
        return source;
    }

    private void Start()
    {
        forest = CreateTrack("Forest");
        hunt = CreateTrack("Hunt");
        if (forest.clip) forest.Play();
    }

    private void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        bool alive = Player.Instance != null && Player.Instance.IsAlive();
        bool playing = alive && Time.timeScale > 0f;
        if (!playing) hold = 0f;
        else if (InCombat()) hold = ReleaseDelay;
        else hold = Mathf.Max(0f, hold - dt);

        bool danger = hold > 0f && hunt.clip != null;
        if (danger && mix == 0f) hunt.Play();
        mix = Mathf.MoveTowards(mix, danger ? 1f : 0f, dt / (danger ? EnterSeconds : LeaveSeconds));
        if (!danger && mix == 0f && hunt.isPlaying) hunt.Stop();

        // Leave the forest timeline running under combat. Fade even when the menu pauses time.
        gain = Mathf.MoveTowards(gain, playing ? 1f : alive ? .55f : .22f, dt * .8f);
        float angle = mix * Mathf.PI * .5f;
        forest.volume = ForestVolume * gain * Mathf.Max(0f, Mathf.Cos(angle));
        hunt.volume = HuntVolume * gain * Mathf.Sin(angle);
    }
}
