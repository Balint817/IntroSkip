using Il2Cpp;
using Il2CppAssets.Scripts.UI.Panels;
using Il2CppAssets.Scripts.UI.PnlAccount;
using Il2CppAssets.Scripts.UI.Tips;
using MelonLoader;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IntroSkip
{
    public class ModMain : MelonMod
    {
        static float ScaleCoefficient;
        static bool SkipIntro;
        static bool AdaptiveScaling;

        static readonly float _scaleCoefficientDefault = 10f;
        static readonly bool _skipIntroDefault = true;
        static readonly bool _adaptiveScalingDefault = true;

        internal static WelcomeSelect? welcomeSelect;
        public override void OnInitializeMelon()
        {
            try
            {
                SetPreferences();
            }
            catch (Exception ex)
            {
                MelonLogger.Error(ex.ToString());
                SetDefaults();
            }
            ValidatePreferences();

            MelonEvents.OnUpdate.Subscribe(OnUpdatePrivate_SpeedUp);
            MelonEvents.OnSceneWasLoaded.Subscribe(OnSceneWasLoadedPrivate);
        }
        private static void SetDefaults()
        {
            ScaleCoefficient = _scaleCoefficientDefault;
            SkipIntro = _skipIntroDefault;
            AdaptiveScaling = _adaptiveScalingDefault;
        }

        private static void ValidatePreferences()
        {
            if (ScaleCoefficient < 1)
            {
                ScaleCoefficient = 1;
            }
            if (!AdaptiveScaling)
            {
                Time.timeScale = ScaleCoefficient;
            }
        }

        private static void SetPreferences()
        {
            var category = MelonPreferences.CreateCategory("IntroSkip2");
            category.SetFilePath("UserData/IntroSkip.cfg");
            SkipIntro = category.CreateEntry<bool>("SkipIntro", _skipIntroDefault, description: "\nWhether to skip the opening animation").Value;
            ScaleCoefficient = (float)category.CreateEntry<double>("ScaleCoefficient", _scaleCoefficientDefault, description: "\nCoefficient to use with delta time to speed up the game, at least 1.\nE.g.: higher value, higher speed.\nSet it as high as your machine can handle, too high a value will result in the opposite effect.").Value;
            AdaptiveScaling = category.CreateEntry<bool>("AdaptiveScaling", _adaptiveScalingDefault, description: "\nWhether time-scaling adapts to current framerate\n(e.g. goes slower if your PC can't handle it)").Value;
        }

        private void OnSceneWasLoadedPrivate(int buildIndex, string sceneName)
        {
            if (sceneName != "Loading")
                return;
            MelonEvents.OnSceneWasLoaded.Unsubscribe(OnSceneWasLoadedPrivate);
            MelonEvents.OnUpdate.Unsubscribe(OnUpdatePrivate_SpeedUp);
            MelonEvents.OnFixedUpdate.Unsubscribe(OnUpdatePrivate_Spam);
            if (keyboard is not null)
            {
                InputSystem.RemoveDevice(keyboard);
                keyboard = null;
            }
            Time.timeScale = 1f;
            this.Unregister(null, true);
        }
        static Keyboard? keyboard;

        static float trackTime = 0f;
        const float timeMax = 0.1f;

        private void SetTimeScale()
        {
            if (!AdaptiveScaling)
                return;
            if (welcomeSelect is not null && welcomeSelect.isActiveAndEnabled)
                return;
            trackTime += Time.unscaledDeltaTime;
            if (trackTime > timeMax)
            {
                Time.timeScale = Math.Min(Math.Max(1 / (Time.unscaledDeltaTime * ScaleCoefficient), 1), 200);
                trackTime = 0f;
            }
        }
        private void OnUpdatePrivate_SpeedUp()
        {
            SetTimeScale();

            if (welcomeSelect is null || !welcomeSelect.isActiveAndEnabled)
                return;

            MelonEvents.OnUpdate.Unsubscribe(OnUpdatePrivate_SpeedUp);
            Time.timeScale = 1f;
            if (!SkipIntro)
                return;

            keyboard = InputSystem.AddDevice<Keyboard>("PressSimulatorKeyboard");

            keyboard.FinishSetup();

            MelonEvents.OnUpdate.Subscribe(OnUpdatePrivate_Spam);

            _enumerator = KeypressSimulator.SimulateShortPressInput(keyboard);

        }

        static IEnumerator? _enumerator;
        internal static void OnUpdatePrivate_Spam()
        {
            if (_enumerator!.MoveNext())
                return;

            _enumerator = KeypressSimulator.SimulateShortPressInput(keyboard!);
        }
    }
}