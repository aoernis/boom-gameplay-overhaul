using System;
using System.Collections;
using System.IO;
using HarmonyLib;
using ManagedDoom;
using Timberborn.GameSceneLoading;
using Timberborn.PlatformUtilities;
using Timberborn.SceneLoading;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

namespace Aoernis.Boom
{
    /// <summary>
    /// Runs the engine on top of the main menu, which is never left: no settlement is loaded, so
    /// no Timberborn save can be touched. Quitting BOOM simply uncovers the menu again.
    /// </summary>
    internal sealed class BoomGame : MonoBehaviour
    {
        private const float MinimumLoadingSeconds = 1.5f;
        private const float TicSeconds = 1f / 35f;

        public static bool IsRunning { get; private set; }

        private LoadingScreen _loadingScreen;
        private BaseInputModule _menuInput;
        private CursorLockMode _previousLockMode;
        private float _previousTimeScale;
        private bool _previousAudioPause;

        private Config _config;
        private GameContent _content;
        private UnityVideo _video;
        private UnitySound _sound;
        private UnityUserInput _input;
        private ManagedDoom.Doom _doom;
        private float _elapsed;
        private int _frames;

        public static void Launch(GameSceneLoader gameSceneLoader)
        {
            if (IsRunning)
            {
                return;
            }
            var sceneLoader = AccessTools.Field(typeof(GameSceneLoader), "_sceneLoader").GetValue(gameSceneLoader);
            var loadingScreen = (LoadingScreen)AccessTools.Field(sceneLoader.GetType(), "_loadingScreen").GetValue(sceneLoader);

            IsRunning = true;
            var host = new GameObject("Boom");
            DontDestroyOnLoad(host);
            host.AddComponent<BoomGame>()._loadingScreen = loadingScreen;
        }

        private IEnumerator Start()
        {
            _previousLockMode = UnityEngine.Cursor.lockState;
            _previousTimeScale = Time.timeScale;
            _previousAudioPause = AudioListener.pause;
            AudioListener.pause = true;
            _menuInput = EventSystem.current != null ? EventSystem.current.currentInputModule : null;
            if (_menuInput != null)
            {
                _menuInput.enabled = false;
            }

            _loadingScreen.Enable(null);
            var shownAt = Time.realtimeSinceStartup;
            yield return null;
            yield return null;

            if (!Guard(StartEngine))
            {
                yield break;
            }
            Debug.Log($"[Boom] Engine ready in {Time.realtimeSinceStartup - shownAt:0.00}s");

            yield return new WaitForSecondsRealtime(MinimumLoadingSeconds - (Time.realtimeSinceStartup - shownAt));
            if (Guard(CreateScreen))
            {
                _loadingScreen.Disable();
                _elapsed = TicSeconds;
                _ready = true;
            }
        }

        private bool _ready;

        private void StartEngine()
        {
            ConfigUtilities.DataDirectory = Path.Combine(UserDataFolder.Folder, "Boom");
            Directory.CreateDirectory(ConfigUtilities.DataDirectory);

            var args = new CommandLineArgs(new[]
            {
                "-iwad", Path.Combine(ModStarter.ModPath, "Wad", "freedoom1.wad"),
                "-warp", "1", "1",
                "-skill", "3"
            });
            _config = new Config(ConfigUtilities.GetConfigPath());
            if (!_config.IsRestoredFromFile)
            {
                _config.mouse_disableyaxis = true;
            }
            _config.video_fullscreen = false;
            // Set on every start, so that a config file saved earlier gets it too.
            _config.key_use = new KeyBinding(
                new[] { DoomKey.Space, DoomKey.E },
                new[] { DoomMouseButton.Mouse2 });

            _content = new GameContent(args);
            _video = new UnityVideo(_config, _content);
            _sound = new UnitySound(_config, _content, gameObject);
            _input = new UnityUserInput(_config);
            _doom = new ManagedDoom.Doom(args, _config, _content, _video, _sound, null, _input);
        }

        private void CreateScreen()
        {
            // Same panel as the loading screen, i.e. above every other UI of the game.
            var loadingRoot = (VisualElement)AccessTools.Field(typeof(LoadingScreen), "_root").GetValue(_loadingScreen);
            UIDocument loadingDocument = null;
            foreach (var candidate in Resources.FindObjectsOfTypeAll<UIDocument>())
            {
                if (candidate.rootVisualElement == loadingRoot)
                {
                    loadingDocument = candidate;
                }
            }
            if (loadingDocument == null)
            {
                throw new InvalidOperationException("Loading screen document not found");
            }

            var document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = loadingDocument.panelSettings;
            document.sortingOrder = loadingDocument.sortingOrder + 1;

            var root = document.rootVisualElement;
            root.style.position = Position.Absolute;
            root.style.left = root.style.top = root.style.right = root.style.bottom = 0;
            root.style.backgroundColor = Color.black;
            root.style.alignItems = Align.Center;
            root.style.justifyContent = Justify.Center;

            var screen = new Image { image = _video.Texture, scaleMode = ScaleMode.StretchToFill };
            root.Add(screen);
            root.RegisterCallback<GeometryChangedEvent>(e =>
            {
                // 320x200 was meant for 4:3 monitors: pixels are taller than wide.
                var height = Mathf.Min(e.newRect.height, e.newRect.width * 3f / 4f);
                screen.style.height = height;
                screen.style.width = height * 4f / 3f;
            });
        }

        private void Update()
        {
            if (_ready)
            {
                Guard(Tick);
            }
        }

        private void Tick()
        {
            _input.Poll(_doom);

            // After a hitch, slow down rather than fast-forward the game.
            _elapsed = Mathf.Min(_elapsed + Time.unscaledDeltaTime, 4 * TicSeconds);
            while (_elapsed >= TicSeconds)
            {
                _elapsed -= TicSeconds;
                if (_doom.Update() == UpdateResult.Completed)
                {
                    Close();
                    return;
                }
            }

            _video.Render(_doom, Fixed.FromFloat(Mathf.Clamp(_elapsed / TicSeconds, 0.01f, 1f)));
            if (_frames++ == 0)
            {
                Debug.Log("[Boom] First frame rendered");
            }
        }

        private bool Guard(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("[Boom] Stopped after an error: " + e);
                Close();
                return false;
            }
        }

        private void Close()
        {
            if (!IsRunning)
            {
                return;
            }
            _ready = false;
            _config?.Save(ConfigUtilities.GetConfigPath());
            _sound?.Dispose();
            _video?.Dispose();
            _content?.Dispose();

            _loadingScreen.Disable();
            Time.timeScale = _previousTimeScale;
            AudioListener.pause = _previousAudioPause;
            UnityEngine.Cursor.lockState = _previousLockMode;
            UnityEngine.Cursor.visible = true;
            if (_menuInput != null)
            {
                _menuInput.enabled = true;
            }
            IsRunning = false;
            Debug.Log("[Boom] Closed");
            Destroy(gameObject);
        }
    }
}
