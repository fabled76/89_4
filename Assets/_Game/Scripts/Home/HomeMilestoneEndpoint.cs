using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

namespace Game894
{
    // Focused development endpoint; does not redefine the story's ending or travel to an archive scene.
    public sealed class HomeMilestoneEndpoint : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private string titleKey = "home.endpoint.title";
        [SerializeField] private string bodyKey = "home.endpoint.body";
        [SerializeField] private string restartScenePath = "Assets/_Game/Scenes/JournalistHome.unity";
        private InputAction restart;
        private bool restarting;
        public bool IsOpen { get; private set; }

        private void Awake() => restart = new InputAction("RestartHomeMilestone", InputActionType.Button, "<Keyboard>/r");
        private void OnEnable()
        {
            restart.Enable(); LocalizationSettings.SelectedLocaleChanged += OnLocale;
            if (panel != null) panel.SetActive(false);
        }
        private void OnDisable()
        {
            restart.Disable(); LocalizationSettings.SelectedLocaleChanged -= OnLocale;
            StopAllCoroutines(); IsOpen = false;
        }
        private void OnDestroy() => restart.Dispose();
        public void Show()
        {
            if (IsOpen) return;
            IsOpen = true; panel.SetActive(true); StartCoroutine(RenderAfterLocale());
        }
        private void OnLocale(Locale _) { if (IsOpen) StartCoroutine(RenderAfterLocale()); }
        private IEnumerator RenderAfterLocale()
        {
            yield return LocalizationSettings.InitializationOperation;
            if (!IsOpen) yield break;
            heading.text = PrototypeText.Get(titleKey); body.text = PrototypeText.Get(bodyKey);
        }
        private void Update()
        {
            if (!IsOpen || restarting || !restart.WasPressedThisFrame()) return;
            restarting = true; SceneManager.LoadSceneAsync(restartScenePath);
        }
    }
}
