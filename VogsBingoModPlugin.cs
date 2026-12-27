/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls
using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using VogsBingoMod.Automarking;
using VogsBingoMod.UI;
using UnityEngine;
using VogsBingoMod.Threading;

namespace VogsBingoMod;

[BepInAutoPlugin(id: "io.github.atlasofsouls.VogsBingoMod")]
/// I apologize in advance if you are here to read through my code.
public partial class VogsBingoModPlugin : BaseUnityPlugin
{
    internal const string PersistentName = "VogsBingoMod";
    internal static VogsBingoModPlugin instance;
    ManualLogSource logger;
    ConfigEntry<KeyCode> toggleUIVisibility;
    ConfigEntry<KeyCode> toggleUIOpacity;
    ConfigEntry<KeyCode> revealBoardKeybind;
    ConfigEntry<KeyCode> startStopTimerKeybind;
    ConfigEntry<KeyCode> resetTimer;
    internal ConfigEntry<bool> startTimerOnReveal;
    internal ConfigEntry<bool> startTimerOnAutomarkWithHidden;
    internal ConfigEntry<bool> showTimer;
    internal ConfigEntry<string> nameAutofill;
    internal ConfigEntry<string> passwordAutofill;
    internal ConfigEntry<UIScaleOptions> uiScaleConfig;
    internal ConfigEntry<AudioVolume> teamMarkSoundsVolume;
    internal ConfigEntry<AudioVolume> opponentMarkSoundsVolume;
    internal ConfigEntry<OpacityOptions> opacitySetting;
    internal ConfigEntry<BingosyncDefaultColorOptions> defaultBingosyncColor;
    internal ConfigEntry<CaravanDefaultColorOptions> defaultCaravanColor;
    internal ConfigEntry<bool> resetTimerOnRoomExit;

    internal enum UIScaleOptions
    {
        Default,
        Small,
        Tiny
    }

    internal static void LogInfo(string str)
    {
        try{
        instance.logger.LogInfo(str);
        } catch (Exception){}
    }

    internal static void LogError(string str)
    {
        instance.logger.LogError(str);
    }

    internal static void LogError(Exception e)
    {
        instance.logger.LogError($"{e.Message}, {e.StackTrace}");
    }

    void Update()
    {
        Automarker.RunFrameChecks();
        if (!UIHelper.IsTyping())
        {
            if (Input.GetKeyDown(toggleUIVisibility.Value))
            {
                UIHelper.CycleVisibility();
            }
            if (Input.GetKeyDown(toggleUIOpacity.Value))
            {
                UIHelper.CycleOpacity();
            }
            if (Input.GetKeyDown(revealBoardKeybind.Value))
            {
                UIHelper.RevealCardPressed();
            }
            if (Input.GetKeyDown(startStopTimerKeybind.Value))
            {
                UICanvas.GetInstance().StartStopTimer();
            }
            if (Input.GetKeyDown(resetTimer.Value))
            {
                UICanvas.GetInstance().ResetTimer();
            }
        }
        NetworkHandler.Update();
        MainThreadEventHandler.Update();
    }

    void Awake()
    {
        instance = this;
        this.logger = Logger;

        this.toggleUIVisibility = Config.Bind<KeyCode>("Keybinds","3.1: Toggle UI", KeyCode.B,"Cycles the currently active UI elements, allowing the user to show or hide the board as necessary.");
        this.toggleUIOpacity = Config.Bind<KeyCode>("Keybinds","3.2: Toggle Opacity", KeyCode.O,"Changes how transparent the UI is over the game.");
        this.revealBoardKeybind = Config.Bind<KeyCode>("Keybinds","3.3: Reveal Card", KeyCode.None,"Reveals the current bingo card.");
        this.uiScaleConfig = Config.Bind<UIScaleOptions>("UI Settings","4.3: UI Scale",UIScaleOptions.Default,"Change the size of the UI, such as the Bingo board.");
        this.nameAutofill = Config.Bind<string>("Autofill Options", "1.1: Default Name", "", "The nickname field for entering rooms will default to this value, helpful for reusing names.");
        this.passwordAutofill = Config.Bind<string>("Autofill Options", "1.2: Default Password", "fast", "The password field for entering rooms will default to this value. The default is \"fast\".");
        this.teamMarkSoundsVolume = Config.Bind<AudioVolume>("Audio Options", "2.1: Team Mark Sound Volume", AudioVolume.Medium, "Plays a sound when your color marks a goal.");
        this.opponentMarkSoundsVolume = Config.Bind<AudioVolume>("Audio Options", "2.2: Opponent Mark Sound Volume", AudioVolume.Medium, "Plays a sound when any color other than yours marks a goal.");
        this.opacitySetting = Config.Bind<OpacityOptions>("UI Settings", "4.1: Opacity Level", OpacityOptions.Opaque, "The current opacity level of the UI.");
        this.showTimer = Config.Bind<bool>("UI Settings", "4.2: Show Timer", true, "Whether or not to display the timer. The timer can still run even while not visible.");
        this.startStopTimerKeybind = Config.Bind<KeyCode>("Keybinds", "3.4: Start/Stop Timer", KeyCode.None, "Starts or stops the timer. Will work even if the timer is not visible.");
        this.resetTimer = Config.Bind<KeyCode>("Keybinds", "3.5: Reset Timer", KeyCode.None, "Resets the timer.");
        this.startTimerOnReveal = Config.Bind<bool>("Other", "5.1: Start Timer on Card Reveal", true, "Whether or not the timer automatically starts upon revealing the card. If the timer is already going, it continues.");
        this.startTimerOnAutomarkWithHidden = Config.Bind<bool>("Other", "5.2: Start Timer on Automark With Card Hidden", false, "Starts the timer when clicking automark with card hidden.");
        this.defaultBingosyncColor = Config.Bind<BingosyncDefaultColorOptions>("Other", "5.3: Default Bingosync Color", BingosyncDefaultColorOptions.red, "The color that you will default to when joining a bingosync room.");
        this.defaultCaravanColor = Config.Bind<CaravanDefaultColorOptions>("Other", "5.4: Default Caravan Color", CaravanDefaultColorOptions.hornet, "The color that you will default to when joining a caravan room.");
        this.resetTimerOnRoomExit = Config.Bind<bool>("Other", "5.5: Reset Timer on Room Exit", false, "Resets the timer whenever you leave a bingo room.");
        uiScaleConfig.SettingChanged += UIScaleChanged;
        nameAutofill.SettingChanged += NameAutofillChanged;
        passwordAutofill.SettingChanged += PasswordAutofillChanged;
        teamMarkSoundsVolume.SettingChanged += TeamMarkVolumeChanged;
        opponentMarkSoundsVolume.SettingChanged += OpponentMarkVolumeChanged;
        opacitySetting.SettingChanged += UpdateOpacity;
        showTimer.SettingChanged += UpdateTimerVisibility;
        Harmony harmony = new Harmony(Id);
        harmony.PatchAll();

        UIHelper.uiCanvas.FirstAwake();
        Coroutiner.Initialize();
        UICanvas.GetInstance().UpdateOpacity();
    }

    void OnDisable()
    {
        NetworkHandler.Dispose();
    }

    void UIScaleChanged(object sender, EventArgs args)
    {
        UIHelper.UpdateUIScale();
    }

    void NameAutofillChanged(object sender, EventArgs args)
    {
        UICanvas instance = UICanvas.GetInstance();
        if (instance.nicknameInputField != null)
        {
            instance.nicknameInputField.InputComponent.text = nameAutofill.Value;
        }
    }

    void PasswordAutofillChanged(object sender, EventArgs args)
    {
        UICanvas instance = UICanvas.GetInstance();
        if (instance.passwordInputField != null)
        {
            instance.passwordInputField.InputComponent.text = passwordAutofill.Value;
        }
    }

    void TeamMarkVolumeChanged(object sender, EventArgs args)
    {
        AudioHelper.Instance.PlayTeamMarkSound(true);
    }

    void OpponentMarkVolumeChanged(object sender, EventArgs args)
    {
        AudioHelper.Instance.PlayOpponentMarkSound(true);
    }

    void UpdateOpacity(object sender, EventArgs args)
    {
        UICanvas.GetInstance().UpdateOpacity();
    }

    void UpdateTimerVisibility(object sender, EventArgs args)
    {
        UICanvas.GetInstance().UpdateTimerVisibility();
    }
}
