using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoChamber
{
    /// <summary>
    /// Pause menu opened with Esc at the desk: translucent backdrop over the room, logo and two buttons in the centre.
    /// While open, game time, audio and the feed videos are paused.
    /// Layout and style live in Prefabs/UI/PauseMenu.prefab.
    /// </summary>
    public class PauseMenuView : MonoBehaviour
    {
        public static PauseMenuView Instance { get; private set; }
        /// <summary>Raised with true when the menu opens and false when it closes.</summary>
        public static event Action<bool> PauseChanged;
        public bool IsOpen => root != null && root.activeSelf;

        [SerializeField] private GameObject root;
        [SerializeField] private MainMenuButton continueButton;
        [SerializeField] private MainMenuButton menuButton;

        private Action onBackToMenu;
        private int openedFrame;
        private int closedFrame = -1;

        /// <summary>True on the frame the menu closed, so the same Esc press does not reopen it.</summary>
        public bool ClosedThisFrame => Time.frameCount == closedFrame;

        private void Awake()
        {
            Instance = this;
            continueButton.Button.onClick.AddListener(() => Pick(null));
            menuButton.Button.onClick.AddListener(() => Pick(onBackToMenu));
            root.SetActive(false);
        }

        public void Show(Action backToMenu)
        {
            onBackToMenu = backToMenu;
            openedFrame = Time.frameCount;
            root.SetActive(true);
            Time.timeScale = 0f;
            AudioListener.pause = true;
            PauseChanged?.Invoke(true);
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = true;
            if (TooltipView.Instance != null) TooltipView.Instance.Hide();
        }

        public void Hide()
        {
            root.SetActive(false);
            closedFrame = Time.frameCount;
            Time.timeScale = 1f;
            AudioListener.pause = false;
            PauseChanged?.Invoke(false);
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = false;
        }

        private void Update()
        {
            if (!IsOpen || Time.frameCount == openedFrame || Keyboard.current == null) return;
            if (Keyboard.current.escapeKey.wasPressedThisFrame) Pick(null);
        }

        private void Pick(Action a)
        {
            Hide();
            GameAudio.Click();
            a?.Invoke();
        }
    }
}
