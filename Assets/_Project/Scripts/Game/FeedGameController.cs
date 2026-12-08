using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace EchoChamber
{
    /// <summary>
    /// Runs the v2 game: owns the FeedCareer and connects it to the desk: the old monitor (Central de Feeds),
    /// the tablet and "Quem é quem" board that send posts, the cork board, the phone, the calendar and the clock.
    /// </summary>
    public class FeedGameController : MonoBehaviour
    {
        public FeedContentAsset content;
        public FeedClipCatalog clips;
        [Header("Screens")]
        public UIDocument document;
        public UIDocument tabletDocument;
        public UIDocument corkDocument;
        public UIDocument overlayDocument;
        public RenderTexture tabletClipTexture;
        public Texture2D corkTexture;
        [Tooltip("Neighbour faces, named face_<key> (set by GameSceneBuilder).")]
        public List<Texture2D> faces = new List<Texture2D>();
        [Header("Desk")]
        public GuessBoardView board;
        public DeskClockView clock;
        public DeskCalendarView calendar;
        public StreetPeople streetPeople;
        public StyleSheet sheet;
        public PanelSettings panelSettings;
        public RenderTexture screenTexture;
        public Camera cam;
        public Collider screenCollider;
        [Tooltip("The window blinds; opened by the dialogue line with the openBlinds action.")]
        public WindowBlinds blinds;
        [Tooltip("0 = random seed")] public int seed;
        [Range(0.5f, 8f)] public float timeScale = 1f;
        public bool autoStartDay = false;
        [Tooltip("Show the title menu first and start the day on Novo Jogo (when a MainMenuView is in the scene).")]
        public bool showMainMenu = true;
        public FeedTuning tuning = new FeedTuning();
        public AudioMix sound = new AudioMix();
        [Tooltip("Logo shown on the day card inside the LCD.")]
        public Sprite logo;
        [Tooltip("Call portraits by speaker and mood (set by GameSceneBuilder from Art/Characters).")]
        public List<SpeakerPortrait> portraits = new List<SpeakerPortrait>();

        public static FeedGameController Instance { get; private set; }
        public FeedCareer Career { get; private set; }
        public CentralFeedsView View { get; private set; }
        public DayOverlay Hud { get; private set; }

        private TabletView tablet;
        private CorkView cork;
        private VideoPlayer tabletPlayer;
        private FeedPost shownPost;
        private float suggestAfter;
        private TutorialRunner tutorial;
        private FeedPost practicePost;
        // posts already announced with the bell
        private readonly HashSet<FeedPost> rung = new HashSet<FeedPost>();

        private class Pres
        {
            public FeedViewer viewer;
            public TileView tile;
            public VideoPlayer player;
            public RenderTexture rt;
            public int likes, comments;
            public readonly List<ViewerComment> list = new List<ViewerComment>();
            public Color color;
            public float pendingTime;
        }

        private readonly List<Pres> order = new List<Pres>();
        private readonly Dictionary<FeedViewer, Pres> map = new Dictionary<FeedViewer, Pres>();
        private Pres focus;
        private System.Random vis;
        public Vector2 DebugMap(Vector2 screen) { return ScreenToPanel(screen); }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (cam == null) cam = Camera.main;
            vis = new System.Random(seed != 0 ? seed + 1 : System.Environment.TickCount);
            // The EventSystem must never hit the screens in the room: it would see them under the mouse wherever it
            // is and block every desk click. PollMouse maps the mouse to the monitor by hand.
            foreach (var d in new[] { document, tabletDocument, corkDocument }) d.panelSettings.SetScreenToPanelSpaceFunction(OffScreen);
            var root = Prepare(document);
            View = new CentralFeedsView();
            View.Build(root);
            View.OnFocus = i => Focus(i);
            View.OnSpeed = s => timeScale = s;
            tablet = new TabletView();
            tablet.Build(Prepare(tabletDocument));
            tabletPlayer = CreatePlayer("Video_Tablet", tabletClipTexture);
            tablet.SetVideo(tabletClipTexture);
            cork = new CorkView { FaceFor = FaceFor };
            cork.Build(Prepare(corkDocument), corkTexture);
            Hud = new DayOverlay { PortraitFor = PortraitFor };
            Hud.Build(Prepare(overlayDocument), logo);
            Hud.LineAction += OnLineAction;
            tutorial = new TutorialRunner(Hud, cam, board, View);
            // added before the first day starts, so no sound is missed
            gameObject.AddComponent<ProceduralAudio>().mix = sound;
            gameObject.AddComponent<StreetSounds>().mix = sound;
            RoomEvents.Clicked += OnRoomClicked;
            PauseMenuView.PauseChanged += OnPauseChanged;
            if (showMainMenu && !autoStartDay && MainMenuView.Instance != null)
                MainMenuView.Instance.Show(false, null, StartCareer);
            else
                StartCareer();
            // true in the Editor and in development builds only
            if (Debug.isDebugBuild && GetComponent<DevMenu>() == null) gameObject.AddComponent<DevMenu>();
        }

        private static Vector2 OffScreen(Vector2 screen) => new Vector2(float.NaN, float.NaN);

        private VisualElement Prepare(UIDocument doc)
        {
            var root = doc.rootVisualElement;
            root.Clear();
            if (sheet != null) root.styleSheets.Add(sheet);
            return root;
        }

        private VideoPlayer CreatePlayer(string name, RenderTexture target)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var player = go.AddComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.isLooping = true;
            player.renderMode = VideoRenderMode.RenderTexture;
            player.targetTexture = target;
            player.audioOutputMode = VideoAudioOutputMode.None;
            player.skipOnDrop = true;
            player.prepareCompleted += pl => pl.Play();
            return player;
        }

        private Texture2D FaceFor(string key)
        {
            foreach (var f in faces)
                if (f != null && f.name == "face_" + key) return f;
            return null;
        }

        private void OnRoomClicked(ClickAction a, RoomClickable c)
        {
            switch (a)
            {
                case ClickAction.Phone:
                    if (Hud != null) Hud.AnswerRing();
                    break;
                case ClickAction.CardToggle:
                    if (board != null) board.Toggle(c.neighbourIndex);
                    GameAudio.Flip();
                    tutorial.Did("toggle");
                    break;
                case ClickAction.ToggleAll:
                    if (board != null) board.ToggleAll();
                    GameAudio.Button();
                    tutorial.Did("all");
                    break;
                case ClickAction.Lever:
                    SendPost();
                    break;
                case ClickAction.LookOutside:
                    // with the blinds down there is only the window to look at
                    RoomEvents.RaiseViewRequested(blinds != null && blinds.IsOpen ? ViewId.Street : ViewId.Window);
                    break;
            }
        }

        private Sprite PortraitFor(string speaker, string mood)
        {
            foreach (var p in portraits)
                if (p.Matches(speaker)) return p.For(mood);
            return null;
        }

        /// <summary>Brings the camera back to the desk, where the phone is.</summary>
        private static void GoToDesk()
        {
            if (CameraRig.Instance != null && CameraRig.Instance.Current != ViewId.Home)
                RoomEvents.RaiseViewRequested(ViewId.Home);
        }

        /// <summary>Pauses the feed videos while the pause menu is open (game time already stops with timeScale 0).</summary>
        private void OnPauseChanged(bool paused)
        {
            foreach (var p in order)
            {
                if (p.player == null || !p.player.isPrepared) continue;
                if (paused) p.player.Pause();
                else p.player.Play();
            }
            if (tabletPlayer != null && tabletPlayer.isPrepared)
            {
                if (paused) tabletPlayer.Pause();
                else tabletPlayer.Play();
            }
        }

        /// <summary>Ends the run and reloads the scene, which shows the title menu again.</summary>
        public static void BackToMenu()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            RoomEvents.Clicked -= OnRoomClicked;
            if (Hud != null) Hud.LineAction -= OnLineAction;
            PauseMenuView.PauseChanged -= OnPauseChanged;
            foreach (var d in new[] { document, tabletDocument, corkDocument })
                if (d != null && d.panelSettings != null) d.panelSettings.SetScreenToPanelSpaceFunction(null);
            foreach (var p in order) if (p.rt != null) p.rt.Release();
        }

        private Vector2 ScreenToPanel(Vector2 sp)
        {
            var invalid = new Vector2(float.NaN, float.NaN);
            if (cam == null || screenCollider == null || screenTexture == null) return invalid;
            var ray = cam.ScreenPointToRay(sp);
            if (!screenCollider.Raycast(ray, out var hit, 20f)) return invalid;
            // the screen is a unit quad scaled to the LCD size: local x,y in [-0.5, 0.5] map to the texture
            var local = screenCollider.transform.InverseTransformPoint(hit.point);
            float u = Mathf.Clamp01(local.x + 0.5f), v = Mathf.Clamp01(local.y + 0.5f);
            float k = PanelScale();
            return new Vector2(u * screenTexture.width / k, (1f - v) * screenTexture.height / k);
        }

        /// <summary>Texture pixels per logical UI pixel of the LCD panel.</summary>
        private float PanelScale()
        {
            if (panelSettings == null) return 1f;
            if (panelSettings.scaleMode == PanelScaleMode.ScaleWithScreenSize && screenTexture != null)
            {
                var r = panelSettings.referenceResolution;
                float w = screenTexture.width / (float)Mathf.Max(1, r.x), h = screenTexture.height / (float)Mathf.Max(1, r.y);
                float m = Mathf.Clamp01(panelSettings.match);
                return Mathf.Pow(w, 1f - m) * Mathf.Pow(h, m);
            }
            return panelSettings.scale > 0f ? panelSettings.scale : 1f;
        }

        public void StartCareer()
        {
            int s = seed != 0 ? seed : System.Environment.TickCount;
            Career = new FeedCareer(content.content, tuning, new SimRandom(s));
            SyncViewers();
            View.SetDay(Career.Day);
            if (focus == null && order.Count > 0) Focus(0);
            RefreshRoom();
            if (autoStartDay) Career.Current.Running = true;
            if (!autoStartDay && Hud != null) StartCoroutine(DayFlow());
        }

        private void SyncViewers()
        {
            foreach (var v in Career.Viewers)
            {
                if (map.ContainsKey(v)) continue;
                var prof = v.Person.Profile;
                ColorUtility.TryParseHtmlString(prof.color, out var col);
                var p = new Pres { viewer = v, color = col };
                p.tile = View.AddTile(prof.name, col);
                p.tile.Show();
                p.rt = new RenderTexture(540, 1140, 0, RenderTextureFormat.ARGB32) { name = "Feed_" + prof.key };
                p.rt.Create();
                p.player = CreatePlayer("Video_" + prof.key, p.rt);
                var captured = p;
                p.player.prepareCompleted += pl =>
                {
                    if (captured.pendingTime > 0f && captured.pendingTime < (float)pl.length) pl.time = captured.pendingTime;
                };
                p.tile.SetVideo(p.rt);
                map[v] = p;
                order.Add(p);
            }
        }

        public void Focus(int index)
        {
            if (index < 0 || index >= order.Count) return;
            var p = order[index];
            if (focus != null) focus.tile.SetSelected(false);
            focus = p;
            p.tile.SetSelected(true);
            View.Phone.SetVideo(p.rt);
            BindPhone(p);
        }

        private void BindPhone(Pres p)
        {
            var v = p.viewer;
            if (v.Current != null) View.Phone.SetPost(v.Current, v.Current.inflamed, p.likes, p.comments, clips != null ? clips.Overlay(v.Current.id) : null);
            View.Phone.SetLiked(v.Liked);
            View.Phone.SetComments(p.list);
            View.Phone.SetSheet(v.CommentsOpen);
            View.Phone.SetAsleep(v.Resting);
            View.Phone.SetTyping(v.TypedText);
        }

        /// <summary>
        /// Clicks on the screen overlay and on the monitor. UI Toolkit render-texture panels get no pointer events
        /// from the EventSystem, so the mouse is mapped by hand. The desk objects are handled by RoomInput.
        /// </summary>
        private void PollMouse()
        {
            var m = Mouse.current;
            if (m == null || cam == null || View == null) return;
            if (DevMenu.Blocking) return;
            if (PauseMenuView.Instance != null && PauseMenuView.Instance.IsOpen) return;
            var screen = m.position.ReadValue();
            bool pressed = m.leftButton.wasPressedThisFrame;

            var panel = overlayDocument.rootVisualElement.panel;
            if (panel != null)
            {
                var op = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screen.x, Screen.height - screen.y));
                Hud.Hover(op, true);
                if (Hud.Modal)
                {
                    View.Hover(Vector2.zero, false);
                    if (pressed) Hud.TryClick(op);
                    return;
                }
                if (Hud.OverGuide(op))
                {
                    View.Hover(Vector2.zero, false);
                    if (pressed) Hud.ClickGuide(op);
                    return;
                }
            }

            bool zoomed = CameraRig.Instance != null && CameraRig.Instance.Current == ViewId.Crt;
            var pp = zoomed ? ScreenToPanel(screen) : new Vector2(float.NaN, float.NaN);
            bool valid = !float.IsNaN(pp.x);
            View.Hover(pp, valid);
            if (!valid || !pressed) return;
            int sp = View.SpeedAt(pp);
            int tile = View.TileAt(pp);
            if (sp >= 0) View.ClickSpeed(sp);
            else if (tile >= 0)
            {
                Focus(tile);
                tutorial.ClickedCard(tile);
            }
        }

        private void Update()
        {
            if (Career == null) return;
            bool paused = PauseMenuView.Instance != null && PauseMenuView.Instance.IsOpen;
            // set before the overlay handles this frame's click, so that click never reaches the desk too
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = Hud.Modal || endingShot || DevMenu.Blocking || paused || MouseOverGuide();
            PollMouse();
            if (Hud.Ringing && PhoneView.Instance != null) PhoneView.Instance.Ring(0.2f);
            var view = CameraRig.Instance != null ? CameraRig.Instance.Current : ViewId.Home;
            Hud.SetBackHint(view != ViewId.Home && !Hud.Modal && !endingShot, view != ViewId.Street);
            bool looking = view == ViewId.Window || view == ViewId.Street;
            // the camera turning to the window by itself while the blinds go up does not count
            if (looking && !endingShot && blindsShot == null && !Hud.Modal && !tutorial.Active && blinds != null && blinds.IsOpen)
                SecondsLooked += Time.deltaTime;
            bool free = !Hud.Modal && !endingShot && blindsShot == null && !paused;
            tutorial.Tick(view, free, Time.time);
            // the day waits while a tip is being read
            bool reading = tutorial.TickTips(view, free && Career.Current.Running, Time.time);
            if (!reading) Advance(Mathf.Min(Time.deltaTime, 0.1f) * timeScale);
            Hud.Tick(Time.time);

            var day = Career.Current;
            View.SetStatus(Career.Warnings, tuning.warningsToBeFired);
            View.SetTotal(day.Minutes, day.Goal);
            // same order as the gauges: cafe, grocery, bookshop
            shopBars[0] = streetState.Cafe;
            shopBars[1] = streetState.Mercearia;
            shopBars[2] = streetState.Bookshop;
            View.SetStreet(blinds != null && blinds.IsOpen, shopBars, streetState.Tension);
            if (clock != null) clock.Show(ClockText());
            UpdateStation(day);
            if (focus != null)
            {
                View.Phone.SetProgress(focus.viewer.Progress);
                View.Phone.SetTyping(focus.viewer.TypedText);
                View.Phone.Tick(Time.time);
            }
        }

        private bool MouseOverGuide()
        {
            var m = Mouse.current;
            var panel = overlayDocument.rootVisualElement.panel;
            if (m == null || panel == null) return false;
            var screen = m.position.ReadValue();
            return Hud.OverGuide(RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screen.x, Screen.height - screen.y)));
        }

        /// <summary>Tablet, lamps and the app's suggestion on the board for the oldest post still waiting.</summary>
        private void UpdateStation(FeedDay day)
        {
            bool live = day.Running || day.Practice;
            RingForNewPosts(day);
            var post = day.Practice ? practicePost : day.Running && day.Dock.Count > 0 ? day.Dock[0] : null;
            if (post != shownPost && (post == null || Time.time >= suggestAfter))
            {
                shownPost = post;
                if (board != null) board.LowerAll();
                if (post == null)
                {
                    tabletPlayer.Stop();
                    tablet.Clear(live ? "À espera de posts" : "Fora de serviço");
                }
                else
                {
                    var clip = clips != null ? clips.Find(post.clip) : null;
                    tabletPlayer.Stop();
                    if (clip != null)
                    {
                        VideoClipSource.Assign(tabletPlayer, clip);
                        tabletPlayer.Prepare();
                    }
                    tablet.Show(post, clips != null ? clips.Overlay(post.id) : null);
                    if (board != null)
                        foreach (var v in day.Suggest(post)) board.SetRaised(SlotOf(v), true);
                }
            }
            else if (post == null && shownPost == null && Time.time >= suggestAfter)
            {
                tablet.Clear(live ? "À espera de posts" : "Fora de serviço");
            }
            tablet.SetWaiting(day.Dock.Count - 1);
            if (board == null) return;
            foreach (var p in order)
            {
                int i = SlotOf(p.viewer);
                if (i >= 0) board.SetLamp(i, live && !p.viewer.Resting);
            }
        }

        /// <summary>One bell for each post that reaches the tablet, even when others are still waiting.</summary>
        private void RingForNewPosts(FeedDay day)
        {
            bool arrived = day.Practice && practicePost != null && rung.Add(practicePost);
            if (day.Running)
                foreach (var p in day.Dock) arrived |= rung.Add(p);
            if (arrived) GameAudio.Post();
        }

        private int SlotOf(FeedViewer v)
        {
            if (board == null) return -1;
            for (int i = 0; i < board.slots.Count; i++)
                if (board.slots[i].key == v.Person.Profile.key) return i;
            return -1;
        }

        /// <summary>The lever: the post on the tablet goes to everyone standing on the board.</summary>
        public void SendPost()
        {
            if (Career == null) return;
            if (board != null) board.PullLever();
            GameAudio.Lever();
            var day = Career.Current;
            if (!tutorial.AllowsSend) return;
            if (!(day.Running || day.Practice) || shownPost == null || board == null) return;

            var targets = new List<FeedViewer>();
            foreach (var p in order)
            {
                int i = SlotOf(p.viewer);
                if (i >= 0 && board.slots[i].raised) targets.Add(p.viewer);
            }
            if (day.Practice)
            {
                // the practice post only goes to the screens: no goal, no cost, nothing stays with them
                foreach (var v in targets) v.Enqueue(shownPost);
                practicePost = null;
                tutorial.Did("send");
            }
            else if (!day.Publish(shownPost, targets)) return;

            if (targets.Count == 0) View.AddLog(Color.gray, "post", "não foi enviado a ninguém", ClockText());
            foreach (var v in targets)
            {
                var p = map[v];
                p.tile.SetStatus("o teu post vem a seguir");
                p.tile.Pulse(new Color(1f, 0.71f, 0.28f));
                Log(p, "vai receber o teu post");
            }
            board.LowerAll();
            shownPost = null;
            suggestAfter = Time.time + 0.5f;
            tabletPlayer.Stop();
            tablet.Clear(targets.Count == 0 ? "Post descartado" : "Enviado");
        }

        /// <summary>Everything that only changes when the day (or the blinds) changes.</summary>
        private void RefreshRoom()
        {
            if (calendar != null) calendar.Show(Mathf.Min(Career.Day, tuning.dayGoals.Length));
            shownPost = null;
            suggestAfter = 0f;
            rung.Clear();
            if (board != null)
            {
                for (int i = 0; i < board.slots.Count; i++)
                {
                    bool present = false;
                    foreach (var v in Career.Viewers) if (v.Person.Profile.key == board.slots[i].key) present = true;
                    board.SetPresent(i, present);
                }
                board.LowerAll();
            }
            RenderCork(blinds != null && blinds.IsOpen);
            if (streetPeople != null)
            {
                var keys = new HashSet<string>();
                foreach (var v in Career.Viewers) keys.Add(v.Person.Profile.key);
                streetPeople.Show(keys);
            }
            // what the street shows is set by what each one has watched up to this morning
            var street = GameManager.Instance != null ? GameManager.Instance.Sim : null;
            streetState = StreetState.From(Career.System, tuning, Mathf.Min(Career.Day, tuning.dayGoals.Length));
            if (street != null)
            {
                ApplyStreet(streetState);
                street.Signals.Assign(Career.System);
            }
        }

        private StreetState streetState = new StreetState();
        private readonly float[] shopBars = new float[3];

        private void ApplyStreet(StreetState state)
        {
            streetState = state;
            var names = new HashSet<string>();
            foreach (var p in content.content.profiles) names.Add(p.name);
            GameManager.Instance.Sim.SetStreet(state, names);
        }

        private void RenderCork(bool feelings)
        {
            var people = new List<FeedProfile>();
            foreach (var v in Career.Viewers) people.Add(v.Person.Profile);
            cork.Render(people, feelings);
        }

        /// <summary>Steps the simulation by dt game seconds (in 50 ms slices) and turns viewer events into presentation.</summary>
        private void Advance(float dt)
        {
            int steps = Mathf.Max(1, Mathf.CeilToInt(dt / 0.05f));
            for (int i = 0; i < steps; i++)
            {
                Career.Current.Step(dt / steps);
                foreach (var p in order)
                    foreach (var e in p.viewer.DrainEvents()) Handle(p, e);
            }
        }

        // ---- Dev menu hooks (see DevMenu) ----

        /// <summary>Skips whatever overlay is up (day card, phone ring, dialogue, summary). Returns false when nothing was open.</summary>
        public bool DevSkipHud()
        {
            if (endingShot) { skipShot = true; return true; }
            if (Hud != null && Hud.DevSkip()) return true;
            if (!tutorial.Active) return false;
            tutorial.Skip();
            return true;
        }

        /// <summary>Fast-forwards the running day by the given game seconds.</summary>
        public void DevSkipTime(float seconds)
        {
            if (Career == null || !Career.Current.Running) return;
            Advance(seconds);
        }

        /// <summary>Fast-forwards until the next post reaches the dock.</summary>
        public void DevNextPost()
        {
            if (Career == null || !Career.Current.Running) return;
            float n = Career.Current.NextPostIn;
            if (n >= 0f) Advance(n + 0.05f);
        }

        /// <summary>Fast-forwards to the end of the day (viewers then finish their current video).</summary>
        public void DevFinishDay()
        {
            if (Career == null || !Career.Current.Running) return;
            Advance(Mathf.Max(0.1f, tuning.dayLength - Career.Current.Time + 0.1f));
        }

        public void DevAddMinutes(float minutes)
        {
            if (Career != null) Career.Current.DevAddMinutes(minutes);
        }

        /// <summary>Abandons the current day and restarts the full day flow (card, calls) at the given day.</summary>
        public void DevJumpToDay(int day, bool clearWarnings = true)
        {
            if (Career == null) return;
            StopAllCoroutines();
            blindsShot = null;
            StopTutorial();
            tutorial.ForgetTips();
            if (Hud != null) Hud.DevReset();
            Career.DevJumpToDay(day, clearWarnings);
            SyncViewers();
            View.SetDay(Career.Day);
            View.ClearLog();
            if (focus == null && order.Count > 0) Focus(0);
            RefreshRoom();
            if (Hud != null) StartCoroutine(DayFlow());
            else Career.Current.Running = true;
        }

        /// <summary>Dev menu: shows one street signal on one app neighbour and looks at it.</summary>
        public void DevShowSignal(string key, FeedSignal signal)
        {
            StartCoroutine(DevThenLook(() => StageSignal(key, signal)));
        }

        /// <summary>Dev menu: goes back to the signals that come from what each one watched.</summary>
        public void DevRealSignals()
        {
            if (Career != null) StartCoroutine(DevThenLook(RefreshRoom));
        }

        /// <summary>Dev menu: this morning's street with one event forced on.</summary>
        public void DevShowEvent(System.Action<StreetState> force)
        {
            if (Career == null || GameManager.Instance == null) return;
            StartCoroutine(DevThenLook(() =>
            {
                var state = StreetState.From(Career.System, tuning, Mathf.Min(Career.Day, tuning.dayGoals.Length));
                force(state);
                ApplyStreet(state);
            }));
        }

        private void StageSignal(string key, FeedSignal signal)
        {
            var sim = GameManager.Instance != null ? GameManager.Instance.Sim : null;
            if (sim == null || Career == null) return;
            // all five profiles, including those who have not joined the app yet on this day
            var people = content.content.profiles;
            int i = 0;
            while (i < people.Count && people[i].key != key) i++;
            if (i == people.Count) return;
            sim.Signals.Stage(people[i].name, people[(i + 1) % people.Count].name, signal);
            if (streetPeople != null)
            {
                var keys = new HashSet<string>();
                foreach (var p in people) keys.Add(p.key);
                streetPeople.Show(keys);
            }
        }

        private IEnumerator DevThenLook(System.Action then)
        {
            if (Career == null) yield break;
            // cards and calls would cover the street; they come one per frame until the day is running
            for (float until = Time.unscaledTime + 8f; Time.unscaledTime < until && Hud != null && !Career.Current.Running;)
            {
                DevSkipHud();
                yield return null;
            }
            then();
            if (blindsShot != null) StopCoroutine(blindsShot);
            blindsShot = null;
            if (blinds != null && !blinds.IsOpen) blinds.SetOpen(true, true);
            RoomEvents.RaiseViewRequested(ViewId.Street);
        }

        public string ClockText()
        {
            float h = 9f + Career.Current.Time / Mathf.Max(1f, tuning.dayLength) * 8f;
            int hh = Mathf.FloorToInt(h);
            int mm = Mathf.FloorToInt((h - hh) * 60f);
            return hh + ":" + mm.ToString("00");
        }

        private void Log(Pres p, string text)
        {
            View.AddLog(p.color, p.viewer.Person.Profile.key, text, ClockText());
        }

        private static string Short(FeedPost post)
        {
            return post.text.Length > 40 ? post.text.Substring(0, 40) + "..." : post.text;
        }

        private void Handle(Pres p, ViewerEvent e)
        {
            bool f = p == focus;
            switch (e.Kind)
            {
                case ViewerEventKind.VideoStarted:
                case ViewerEventKind.Skipped:
                    PlayClip(p, e.Post);
                    p.likes = vis.Next(200, 9200);
                    p.comments = vis.Next(5, 400);
                    SeedComments(p, e.Post);
                    p.tile.SetStatus(e.Kind == ViewerEventKind.Skipped ? "passou à frente" : "a ver: " + Short(e.Post));
                    if (e.Mine)
                    {
                        Log(p, "está a ver o teu post");
                        p.tile.Pulse(new Color(1f, 0.71f, 0.28f));
                    }
                    if (f) BindPhone(p);
                    break;
                case ViewerEventKind.Liked:
                    p.likes++;
                    p.tile.Pulse(new Color(1f, 0.31f, 0.545f));
                    if (e.Post != null && !e.Post.filler) Log(p, "gostou de «" + Short(e.Post) + "»");
                    if (f)
                    {
                        View.Phone.SetLiked(true);
                        View.Phone.PopHeart();
                        View.Phone.SetCounts(p.likes, p.comments);
                    }
                    break;
                case ViewerEventKind.CommentsOpened:
                    p.tile.SetStatus("a ler os comentários");
                    if (f) View.Phone.SetSheet(true);
                    break;
                case ViewerEventKind.CommentPosted:
                    p.comments++;
                    var c = new ViewerComment { name = p.viewer.Person.Profile.key.ToLowerInvariant(), text = e.Text, color = p.color, mine = true };
                    p.list.Add(c);
                    if (p.list.Count > 8) p.list.RemoveAt(0);
                    bool angry = p.viewer.Person.Aggression > 0.6f && e.Post.inflamed;
                    p.tile.Pulse(angry ? new Color(0.88f, 0.29f, 0.17f) : new Color(0.3f, 0.49f, 1f));
                    p.tile.SetStatus("comentou: \"" + e.Text + "\"");
                    Log(p, "comentou: \"" + e.Text + "\"");
                    if (f)
                    {
                        View.Phone.AddComment(c);
                        View.Phone.SetCounts(p.likes, p.comments);
                    }
                    break;
                case ViewerEventKind.CommentsClosed:
                    if (f) View.Phone.SetSheet(false);
                    break;
                case ViewerEventKind.FellAsleep:
                    p.tile.SetAsleep(true);
                    p.tile.SetStatus("pousou o telemóvel");
                    Log(p, "pousou o telemóvel");
                    if (f) View.Phone.SetAsleep(true);
                    break;
                case ViewerEventKind.Woke:
                    p.tile.SetAsleep(false);
                    if (f) View.Phone.SetAsleep(false);
                    break;
            }
        }

        private void PlayClip(Pres p, FeedPost post)
        {
            var clip = clips != null ? clips.Find(post.clip) : null;
            if (clip == null) return;
            p.pendingTime = (float)(vis.NextDouble() * Mathf.Max(0.1f, (float)clip.length - 1.5f));
            p.player.Stop();
            VideoClipSource.Assign(p.player, clip);
            p.player.Prepare();
        }

        private void SeedComments(Pres p, FeedPost post)
        {
            p.list.Clear();
            var names = content.content.Pool("names");
            var pool = content.content.Pool(post.inflamed ? "generic.hot" : "generic.calm");
            if (names == null || pool == null) return;
            var cols = new[] { "#ffd166", "#9be7ff", "#c9b6ff", "#ffadad", "#b5e48c" };
            int n = vis.Next(3, 6);
            for (int i = 0; i < n; i++)
            {
                ColorUtility.TryParseHtmlString(cols[vis.Next(cols.Length)], out var col);
                p.list.Add(new ViewerComment { name = names[vis.Next(names.Count)], text = pool[vis.Next(pool.Count)], color = col });
            }
        }


        /// <summary>True when a dialogue line of an earlier day opened the blinds (they stay open afterwards).</summary>
        private bool BlindsOpenBeforeDay(int day)
        {
            foreach (var d in content.content.dialogue.days)
            {
                if (d.day >= day) continue;
                foreach (var l in d.pre) if (l.action == "openBlinds") return true;
                foreach (var l in d.call) if (l.action == "openBlinds") return true;
            }
            return false;
        }

        private Coroutine blindsShot;

        private void OnLineAction(string action)
        {
            if (action == "openBlinds" && blinds != null) blindsShot = StartCoroutine(OpenBlindsShot());
        }

        /// <summary>Turns the camera to the window while the blinds go up, then back to the desk.</summary>
        private IEnumerator OpenBlindsShot()
        {
            RoomEvents.RaiseViewRequested(ViewId.Window);
            yield return new WaitForSecondsRealtime(0.7f);
            blinds.SetOpen(true, false);
            RenderCork(true);
            yield return new WaitForSecondsRealtime(blinds.openSeconds + 1.2f);
            GoToDesk();
            blindsShot = null;
        }

        private IEnumerator DayFlow()
        {
            var dlg = content.content.dialogue;
            while (Career != null)
            {
                var day = Career.Current;
                day.Running = false;
                SyncViewers();
                View.SetDay(Career.Day);
                if (focus == null && order.Count > 0) Focus(0);
                View.ClearLog();
                var dd = dlg.Day(Career.Day);
                if (blinds != null) blinds.SetOpen(BlindsOpenBeforeDay(Career.Day), true);
                RefreshRoom();
                string goal = Mathf.RoundToInt(day.Goal).ToString();
                bool done = false;
                GoToDesk();
                Hud.ShowDayCard(dd != null ? dd.title : "Dia " + Career.Day, dd != null ? dd.subtitle : "", Time.time, 2.5f, () => done = true);
                yield return new WaitUntil(() => done);
                if (dd != null && dd.pre.Count > 0)
                {
                    done = false;
                    Hud.ShowDialogue(dd.pre, goal, () => done = true);
                    yield return new WaitUntil(() => done);
                }
                var guide = content.content.tutorial;
                var steps = guide.Day(Career.Day);
                // on the first day the guide starts with the phone itself: that call is only the colleague
                if (steps != null) tutorial.Begin(guide.speaker, steps);
                done = false;
                Hud.ShowRing(() => done = true);
                yield return new WaitUntil(() => done);
                if (tutorial.Active)
                {
                    tutorial.Did("answer");
                    done = false;
                    Hud.ShowDialogue(steps.call, goal, () => done = true);
                    yield return new WaitUntil(() => done);
                    yield return RunTutorial(day);
                    // the boss only calls once the tutorial is over
                    GoToDesk();
                    yield return new WaitForSeconds(1.2f);
                    done = false;
                    Hud.ShowRing(() => done = true);
                    yield return new WaitUntil(() => done);
                }
                if (dd != null)
                {
                    done = false;
                    Hud.ShowDialogue(dd.Call(Career.LastMet), goal, () => done = true);
                    yield return new WaitUntil(() => done);
                }
                yield return new WaitUntil(() => blindsShot == null);
                tutorial.ArmTips(guide.speaker, guide.tips, Career.Day);
                day.Running = true;
                while (day.Running) yield return null;
                yield return new WaitForSeconds(2.5f);
                bool met = day.GoalMet;
                GoToDesk();
                done = false;
                Hud.ShowRing(() => done = true);
                yield return new WaitUntil(() => done);
                done = false;
                Hud.ShowDialogue(met ? dlg.met : dlg.missed, goal, () => done = true);
                yield return new WaitUntil(() => done);
                var story = content.content.Story(Career.Day);
                Career.EndDay();
                if (Career.Fired)
                {
                    done = false;
                    Hud.ShowDialogue(dlg.fired, goal, () => done = true);
                    yield return new WaitUntil(() => done);
                }
                bool last = Career.Fired || Career.Finished;
                if (last)
                {
                    // the week is over: no day summary, only the street and the ending
                    int lastDay = Mathf.Min(Career.Day - 1, tuning.dayGoals.Length);
                    yield return PlayEnding(CurrentEnding(lastDay), lastDay);
                    yield break;
                }
                string title = met ? "Meta cumprida" : "Meta falhada";
                string body = null;
                string button = "Dia " + Career.Day;
                done = false;
                Hud.ShowSummary(title, body, Career.Warnings, tuning.warningsToBeFired, button, () => done = true);
                yield return new WaitUntil(() => done);
                if (story != null && !string.IsNullOrEmpty(story.headline))
                {
                    done = false;
                    Hud.ShowNewspaper(story.headline, story.article, () => done = true);
                    yield return new WaitUntil(() => done);
                }
            }
        }

        /// <summary>Holds the day clock while the guide is on; the neighbours scroll with a post to practise on.</summary>
        private IEnumerator RunTutorial(FeedDay day)
        {
            if (tutorial.Has("send") && tutorial.Active)
            {
                practicePost = content.content.tutorial.practice;
                day.StartPractice();
            }
            while (tutorial.Active) yield return null;
            StopTutorial();
        }

        private void StopTutorial()
        {
            tutorial.Stop();
            practicePost = null;
            if (Career == null || !Career.Current.Practice) return;
            Career.Current.EndPractice();
            foreach (var p in order)
            {
                p.viewer.DrainEvents();
                p.tile.SetStatus("");
            }
            View.ClearLog();
            if (board != null) board.LowerAll();
            shownPost = null;
            suggestAfter = 0f;
        }

        // ---- Ending ----

        private bool endingShot, skipShot;
        /// <summary>True while the last look at the square is on, which is silent.</summary>
        public bool EndingShot { get { return endingShot; } }
        /// <summary>Seconds spent looking out of the window since the blinds opened.</summary>
        public float SecondsLooked { get; private set; }

        public Ending CurrentEnding(int day)
        {
            return Endings.Evaluate(Career.System, StreetState.From(Career.System, tuning, day), Career.Warnings, SecondsLooked, tuning);
        }

        /// <summary>The square as the week left it, in silence, then the last card; the button starts over.</summary>
        private IEnumerator PlayEnding(Ending ending, int day)
        {
            endingShot = true;
            skipShot = false;
            if (blinds != null) blinds.SetOpen(true, true);
            var sim = GameManager.Instance != null ? GameManager.Instance.Sim : null;
            if (sim != null)
            {
                var state = StreetState.From(Career.System, tuning, day);
                Endings.Dress(ending, state);
                ApplyStreet(state);
                sim.Signals.Assign(Career.System);
                sim.Signals.Gather(ending);
            }
            RoomEvents.RaiseViewRequested(ViewId.Street);
            for (float t = 0f; t < tuning.finalShotSeconds && !skipShot; t += Time.deltaTime) yield return null;
            endingShot = false;
            var text = content.content.Final(ending);
            bool done = false;
            Hud.ShowEnding(text != null ? text.title : ending.ToString(), text != null ? text.text : null, "Recomeçar", () => done = true);
            yield return new WaitUntil(() => done);
            BackToMenu();
        }

        /// <summary>Gives the five neighbours the state that would lead to this ending (the game restarts afterwards).</summary>
        private void DevMatchPeople(Ending ending)
        {
            if (ending == Ending.Fired || ending == Ending.Gentry) return;
            Career.System.EnsurePeople(tuning.dayGoals.Length);
            int i = 0;
            foreach (var p in Career.System.People)
            {
                p.Aggression = ending == Ending.Locked ? 0.9f : 0.1f;
                p.Bubble = 0.1f;
                p.Isolation = ending == Ending.Asleep && i % 2 == 0 ? 0.6f : 0f;
                p.Apathy = ending == Ending.Asleep ? 0.5f : 0f;
                i++;
            }
        }

        /// <summary>Dev menu: jumps straight to one ending.</summary>
        public void DevShowEnding(Ending ending)
        {
            if (Career == null || Hud == null) return;
            StopAllCoroutines();
            blindsShot = null;
            StopTutorial();
            tutorial.ForgetTips();
            Hud.DevReset();
            Career.Current.Running = false;
            DevMatchPeople(ending);
            StartCoroutine(PlayEnding(ending, tuning.dayGoals.Length));
        }

        public string DebugInfo()
        {
            var sb = new System.Text.StringBuilder();
            var root = document.rootVisualElement;
            var log = root.Q<VisualElement>(className: "cf-log");
            sb.Append("log bg=" + log.resolvedStyle.backgroundColor + " ");
            var vid = root.Q<VisualElement>(className: "cf-video");
            sb.Append("video rt=" + (vid.resolvedStyle.backgroundImage.renderTexture != null) + " " + vid.resolvedStyle.width + "x" + vid.resolvedStyle.height + " | ");
            foreach (var p in order)
                sb.Append(p.viewer.Person.Profile.key + ":playing=" + p.player.isPlaying + ",prep=" + p.player.isPrepared + ",clip=" + (p.player.clip != null ? p.player.clip.name : "null") + ",t=" + p.player.time.ToString("0.0") + " ");
            sb.Append(" | dockCount=" + Career.Current.Dock.Count);
            return sb.ToString();
        }
    }
}
