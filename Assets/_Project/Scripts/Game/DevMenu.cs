using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoChamber
{
    /// <summary>
    /// In-game debug panel (IMGUI). F1 opens or closes it. Only added by FeedGameController when Debug.isDebugBuild (Editor and development builds).
    /// Hotkeys work with the panel closed: F2 skip dialogue or card, F3 next post, F4 finish day.
    /// </summary>
    public class DevMenu : MonoBehaviour
    {
        private static readonly float[] Speeds = { 1f, 2f, 4f, 8f, 16f };

        private FeedGameController game;
        private bool open;
        private Rect rect = new Rect(12, 12, 280, 10);
        private GUIStyle title, small;

        /// <summary>True while the panel is open and the mouse is over it, so the game ignores that click.</summary>
        public static bool Blocking { get; private set; }

        private void Awake()
        {
            game = GetComponent<FeedGameController>();
        }

        private void Update()
        {
            var k = Keyboard.current;
            if (k != null && game != null)
            {
                if (k.f1Key.wasPressedThisFrame) open = !open;
                if (k.f2Key.wasPressedThisFrame) game.DevSkipHud();
                if (k.f3Key.wasPressedThisFrame) game.DevNextPost();
                if (k.f4Key.wasPressedThisFrame) game.DevFinishDay();
            }
            Blocking = false;
            var m = Mouse.current;
            if (open && m != null)
            {
                var p = m.position.ReadValue();
                // IMGUI y runs top to bottom, the input system's bottom to top
                Blocking = rect.Contains(new Vector2(p.x, Screen.height - p.y));
            }
        }

        private void OnDisable()
        {
            Blocking = false;
        }

        private void OnGUI()
        {
            if (!open || game == null || game.Career == null) return;
            if (title == null)
            {
                title = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = 13 };
                small = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            }
            rect.height = 10;
            rect = GUILayout.Window(7431, rect, Draw, "Dev (F1)");
        }

        private void Draw(int id)
        {
            var c = game.Career;
            var d = c.Current;
            GUILayout.Label("Dia " + c.Day + "   " + d.Time.ToString("0") + "/" + game.tuning.dayLength.ToString("0") + " s   " + (d.Running ? "a correr" : "parado"), title);
            GUILayout.Label("Minutos " + d.Minutes.ToString("0.0") + " / meta " + d.Goal.ToString("0") + "   avisos " + c.Warnings + "   dock " + d.Dock.Count, small);
            float next = d.NextPostIn;
            GUILayout.Label("Próximo post: " + (next < 0f ? "nenhum" : "daqui a " + next.ToString("0") + " s") + "   velocidade " + game.timeScale.ToString("0.#") + "x", small);

            GUILayout.Space(6);
            GUILayout.Label("Velocidade", title);
            GUILayout.BeginHorizontal();
            foreach (var s in Speeds)
                if (GUILayout.Button(s.ToString("0") + "x")) game.timeScale = s;
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            GUILayout.Label("Avançar", title);
            if (GUILayout.Button("Saltar cartão / diálogo / toque (F2)")) game.DevSkipHud();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("+10 s")) game.DevSkipTime(10f);
            if (GUILayout.Button("+30 s")) game.DevSkipTime(30f);
            if (GUILayout.Button("Próx. post (F3)")) game.DevNextPost();
            GUILayout.EndHorizontal();
            if (GUILayout.Button("Fim do dia (F4)")) game.DevFinishDay();

            GUILayout.Space(6);
            GUILayout.Label("Meta", title);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("+2 min")) game.DevAddMinutes(2f);
            if (GUILayout.Button("-2 min")) game.DevAddMinutes(-2f);
            if (GUILayout.Button("Cumprir meta")) game.DevAddMinutes(Mathf.Max(0f, d.Goal - d.Minutes) + 0.1f);
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            GUILayout.Label("Ir para o dia (recomeça o dia)", title);
            GUILayout.BeginHorizontal();
            for (int day = 1; day <= game.tuning.dayGoals.Length; day++)
                if (GUILayout.Button(day.ToString())) game.DevJumpToDay(day);
            GUILayout.EndHorizontal();
            if (GUILayout.Button("Reiniciar o dia atual (mantém avisos)")) game.DevJumpToDay(c.Day, false);

            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }
    }
}
