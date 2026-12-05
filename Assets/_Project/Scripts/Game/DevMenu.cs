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
        private Rect rect = new Rect(12, 12, 320, 10);
        private GUIStyle title, small;
        private Vector2 scroll;
        private int signalPerson;

        private static readonly (FeedSignal signal, string label)[] Signals =
        {
            (FeedSignal.StaysHome, "Fica em casa"), (FeedSignal.HeadDown, "Cabeça baixa"),
            (FeedSignal.ArguesInSquare, "Discute"), (FeedSignal.AvoidsNeighbour, "Evita"),
            (FeedSignal.VisitsAndSmiles, "Visita"), (FeedSignal.GoesToCafe, "Café")
        };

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

        private static readonly (string label, System.Action<StreetState> force)[] Events =
        {
            ("Mercearia fecha", s => { s.MerceariaShut = true; s.Mercearia = 0f; }),
            ("Protesto", s => s.Protest = true),
            ("PSP", s => s.Police = true),
            ("Cartaz do fundo", s => s.FundPoster = true),
            ("Livraria fecha", s => { s.BookshopClosed = true; s.BookshopResists = false; s.Bookshop = 0f; }),
            ("Livraria resiste", s => { s.BookshopResists = true; s.BookshopClosed = false; }),
            ("Praça cheia", s => s.SquareFull = true)
        };

        private string Name(Ending ending)
        {
            var f = game.content.content.Final(ending);
            return f != null ? f.title : ending.ToString();
        }

        private void Draw(int id)
        {
            // taller than the window now: scroll
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Width(300f), GUILayout.Height(Mathf.Min(760f, Screen.height - 60f)));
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

            GUILayout.Space(6);
            GUILayout.Label("Sinais na rua (abre os estores; F1 fecha o menu)", title);
            var people = game.content.content.profiles;
            var names = new string[people.Count];
            for (int i = 0; i < names.Length; i++) names[i] = people[i].key;
            signalPerson = GUILayout.SelectionGrid(Mathf.Clamp(signalPerson, 0, names.Length - 1), names, 3);
            for (int row = 0; row < Signals.Length; row += 3)
            {
                GUILayout.BeginHorizontal();
                for (int i = row; i < row + 3; i++)
                    if (GUILayout.Button(Signals[i].label))
                        game.DevShowSignal(names[signalPerson], Signals[i].signal);
                GUILayout.EndHorizontal();
            }
            if (GUILayout.Button("Repor os sinais reais")) game.DevRealSignals();

            GUILayout.Space(6);
            GUILayout.Label("Acontecimentos na rua (um de cada vez)", title);
            for (int row = 0; row < Events.Length; row += 2)
            {
                GUILayout.BeginHorizontal();
                for (int i = row; i < row + 2 && i < Events.Length; i++)
                    if (GUILayout.Button(Events[i].label)) game.DevShowEvent(Events[i].force);
                GUILayout.EndHorizontal();
            }
            if (GUILayout.Button("Repor a rua real")) game.DevRealSignals();

            GUILayout.Space(6);
            GUILayout.Label("Finais (F2 salta a vista da praça)", title);
            GUILayout.Label("Se acabasse agora: " + Name(game.CurrentEnding(Mathf.Min(c.Day, game.tuning.dayGoals.Length)))
                            + "   à janela " + game.SecondsLooked.ToString("0") + " s", small);
            var endings = (Ending[])System.Enum.GetValues(typeof(Ending));
            for (int row = 0; row < endings.Length; row += 2)
            {
                GUILayout.BeginHorizontal();
                for (int i = row; i < row + 2 && i < endings.Length; i++)
                    if (GUILayout.Button(Name(endings[i]))) game.DevShowEnding(endings[i]);
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();

            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }
    }
}
