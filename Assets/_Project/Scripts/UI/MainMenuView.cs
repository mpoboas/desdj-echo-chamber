using System;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Full-screen title menu (background, logo, Continuar / Novo jogo / Sair).
    /// Layout and style live in Prefabs/UI/MainMenu.prefab; this only shows, hides and wires the buttons.
    /// </summary>
    public class MainMenuView : MonoBehaviour
    {
        public static MainMenuView Instance { get; private set; }
        public bool IsOpen => root != null && root.activeSelf;

        [SerializeField] private GameObject root;
        [SerializeField] private MainMenuButton continueButton;
        [SerializeField] private MainMenuButton newGameButton;
        [SerializeField] private MainMenuButton quitButton;

        private Action onContinue;
        private Action onNewGame;

        private void Awake()
        {
            Instance = this;
            continueButton.Button.onClick.AddListener(() => Pick(onContinue));
            newGameButton.Button.onClick.AddListener(() => Pick(onNewGame));
            quitButton.Button.onClick.AddListener(() => Pick(Quit));
#if UNITY_WEBGL && !UNITY_EDITOR
            quitButton.gameObject.SetActive(false); // a browser tab can't be quit
#endif
            root.SetActive(false);
        }

        /// <summary>Shows the menu. Continuar is greyed out when <paramref name="canContinue"/> is false.</summary>
        public void Show(bool canContinue, Action continueGame, Action newGame)
        {
            onContinue = continueGame;
            onNewGame = newGame;
            root.SetActive(true);
            continueButton.SetInteractable(canContinue);
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = true;
            if (TooltipView.Instance != null) TooltipView.Instance.Hide();
        }

        public void Hide()
        {
            root.SetActive(false);
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = false;
        }

        /// <summary>Same as clicking Novo Jogo (used by the QA bot).</summary>
        public void NewGame() => Pick(onNewGame);

        private void Pick(Action a)
        {
            Hide();
            GameAudio.Click();
            a?.Invoke();
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
