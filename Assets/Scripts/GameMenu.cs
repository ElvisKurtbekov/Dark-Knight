using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameMenu : MonoBehaviour
{
    private enum ScreenState { Title, Playing, Defeat, Loading }
    private static bool retry;
    private ScreenState state;
    private Player player;
    private GameInput input;
    private int selected;
    private Vector2 lastMouse;
    private float oldScale;
    private GUIStyle label;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() => retry = false;

    private void Awake()
    {
        input = GetComponent<GameInput>();
        oldScale = Time.timeScale;
        if (retry)
        {
            retry = false;
            Play();
        }
        else Time.timeScale = 0f;
    }

    private void Start()
    {
        player = Player.Instance;
        if (player != null) player.OnPlayerDeath += OnDeath;
    }

    private void OnDestroy()
    {
        if (player != null) player.OnPlayerDeath -= OnDeath;
        if (Visible) Time.timeScale = oldScale;
    }

    private bool Visible => state == ScreenState.Title || state == ScreenState.Defeat;

    private void OnDeath(object sender, System.EventArgs args) => StartCoroutine(ShowDefeat());

    private IEnumerator ShowDefeat()
    {
        // Allow Death.anim (1.2 s) and the animator transition to finish.
        yield return new WaitForSeconds(1.5f);
        selected = 0;
        oldScale = Time.timeScale;
        Time.timeScale = 0f;
        state = ScreenState.Defeat;
    }

    private void Play()
    {
        state = ScreenState.Playing;
        Time.timeScale = oldScale;
        input.EnableGameplay();
    }

    private void Choose(int index)
    {
        if (state == ScreenState.Defeat)
        {
            retry = index == 0;
            state = ScreenState.Loading;
            Time.timeScale = oldScale;
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }
        else if (index == 0) Play();
        else
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    private static void Fill(Rect area, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
    }

    private void Caption(Rect area, string value, int size, Color color)
    {
        GUI.color = Color.white;
        label.fontSize = size;
        label.normal.textColor = color;
        GUI.Label(area, value, label);
    }

    private void OnGUI()
    {
        if (!Visible) return;
        if (label == null)
            label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold, padding = new RectOffset(), wordWrap = false };

        var matrix = GUI.matrix;
        var tint = GUI.color;
        float scale = Mathf.Min(Screen.width / 760f, Screen.height / 640f);
        if (scale <= 0f) return;
        bool lost = state == ScreenState.Defeat;
        Color accent = lost ? new Color(1f, .43f, .36f) : new Color(1f, .79f, .42f);
        Color ink = new Color(.045f, .05f, .10f);
        Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(.02f, .025f, .07f, lost ? .74f : .89f));
        GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width * .5f, Screen.height * .5f, 0),
            Quaternion.identity, Vector3.one * scale);

        // Pixel sword and crossguard.
        Fill(new Rect(-5,-226,10,78), Color.white);
        Fill(new Rect(0,-226,5,78), new Color(.52f,.61f,.75f));
        Fill(new Rect(-2,-232,4,6), Color.white);
        Fill(new Rect(-3,-145,6,26), accent);
        Fill(new Rect(-24,-151,48,6), accent);
        Fill(new Rect(-6,-123,12,8), accent);
        Fill(new Rect(-160,-149,120,2), accent);
        Fill(new Rect(40,-149,120,2), accent);
        Caption(new Rect(-360,-105,720,94), lost ? "ВЫ ПОГИБЛИ" : "DARK KNIGHT", 70, lost ? accent : Color.white);

        Event e = Event.current;
        bool moved = e.type == EventType.Repaint && e.mousePosition != lastMouse;
        if (moved) lastMouse = e.mousePosition;
        int choice = -1;
        if (e.type == EventType.KeyDown)
        {
            if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.DownArrow)
            {
                selected = 1 - selected;
                e.Use();
            }
            else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
            {
                choice = selected;
                e.Use();
            }
        }
        for (int i = 0; i < 2; i++)
        {
            Rect box = new Rect(-167, 32 + 78 * i, 334, 62);
            if (moved && box.Contains(e.mousePosition)) selected = i;
            Fill(box, accent);
            Fill(new Rect(box.x + 2, box.y + 2, 330, 58), selected == i ? accent : ink);
            string title = i == 0 ? (lost ? "Ещё раз" : "Начать игру") : (lost ? "Главное меню" : "Выход");
            Caption(box, title, 26, selected == i ? ink : Color.white);
            if (GUI.Button(box, GUIContent.none, GUIStyle.none)) choice = i;
        }
        Caption(new Rect(-300,196,600,40), "↑  ↓   Выбор       Enter   Подтвердить", 17, Color.white);
        GUI.matrix = matrix;
        GUI.color = tint;
        if (choice >= 0) Choose(choice);
    }
}
