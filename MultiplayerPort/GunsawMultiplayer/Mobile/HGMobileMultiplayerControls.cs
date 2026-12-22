#if HG_MOBILE
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal sealed class HGMobileMultiplayerControls : MonoBehaviour
{
    private enum Kind { Chat, Players, Pulse, Hold }

    private sealed class Entry
    {
        public GameObject go;
        public Kind kind;
        public int control = -1;
        public KeyCode fixedKey = KeyCode.None;
        public bool gameplayOnly;
        public TextMeshProUGUI text;
        public Image image;
        public string en, ko;
        public KeyCode Key => control >= 0 ? Controls.keys[control] : fixedKey;
    }

    private static readonly Color Idle = new Color(0f, 0f, 0f, 0.5f);
    private static readonly Color Active = new Color(0.1f, 0.55f, 0.9f, 0.8f);

    private GameObject root;
    private RectTransform bar;
    private readonly List<Entry> entries = new List<Entry>();
    private CanvasGroup group;
    private static bool playersShown;
    private bool lastKorean;
    private Canvas canvas;
    private int sceneHandle = int.MinValue;
    private RectTransform avoidRect;
    private readonly Vector3[] corners = new Vector3[4];

    internal static void Install(GameObject host)
    {
        if (host.GetComponent<HGMobileMultiplayerControls>() == null)
            host.AddComponent<HGMobileMultiplayerControls>();
    }

    private void Start()
    {
        root = new GameObject("HG Mobile MP Controls", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        DontDestroyOnLoad(root);
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 520;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        group = root.GetComponent<CanvasGroup>();

        bar = new GameObject("Bar", typeof(RectTransform), typeof(HorizontalLayoutGroup)).GetComponent<RectTransform>();
        bar.SetParent(root.transform, false);
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1f);
        bar.pivot = new Vector2(0.5f, 1f);
        bar.anchoredPosition = new Vector2(0f, -14f);
        bar.sizeDelta = new Vector2(1130f, 62f);
        var layout = bar.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;

        Add("CHAT", "채팅", Kind.Chat, -1, KeyCode.None, false);
        Add("PLAYERS", "플레이어", Kind.Players, Controls.SEE_PLAYER, KeyCode.None, false);
        Add("MARK", "표시", Kind.Pulse, Controls.TOGGLE_PLAYER_MARKERS, KeyCode.None, true);
        Add("LAMP", "헤드램프", Kind.Pulse, Controls.TOGGLE_HEADLAMP, KeyCode.None, true);
        Add("SPRAY", "스프레이", Kind.Pulse, Controls.GRAFFITI, KeyCode.None, true);
        Add("CARRY", "업기", Kind.Pulse, -1, KeyCode.C, true);
        Add("WHINE", "신음", Kind.Pulse, Controls.PAIN_SOUND, KeyCode.None, true);
        Add("EMOTE", "감정표현", Kind.Hold, Controls.EMOTES, KeyCode.None, true);
        ApplyLanguage(true);
    }

    private void Add(string en, string ko, Kind kind, int control, KeyCode key, bool gameplayOnly)
    {
        var go = new GameObject(en, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(EventTrigger), typeof(LayoutElement));
        go.transform.SetParent(bar, false);
        go.GetComponent<LayoutElement>().preferredWidth = 128f;
        var img = go.GetComponent<Image>();
        img.color = Idle;

        var textGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        var rt = textGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var text = textGo.GetComponent<TextMeshProUGUI>();
        text.text = en;
        text.enableAutoSizing = true;
        text.fontSizeMin = 14f;
        text.fontSizeMax = 24f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 1f, 1f, 0.92f);
        text.raycastTarget = false;

        var entry = new Entry { go = go, kind = kind, control = control, fixedKey = key, gameplayOnly = gameplayOnly, text = text, image = img, en = en, ko = ko };
        var trigger = go.GetComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerDown, e => Press(entry, e, true));
        AddTrigger(trigger, EventTriggerType.PointerUp, e => Press(entry, e, false));
        entries.Add(entry);
    }

    private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> action)
    {
        var e = new EventTrigger.Entry { eventID = type };
        e.callback.AddListener(d => action(d));
        trigger.triggers.Add(e);
    }

    private void Press(Entry entry, BaseEventData data, bool down)
    {
        int pointer = (data as PointerEventData)?.pointerId ?? 0;
        if (entry.kind == Kind.Hold) HGInput.SetVirtualKey(entry.Key, down);
        if (!down) { HGInput.EndUiPointer(pointer); return; }
        HGInput.BeginUiPointer(pointer);

        switch (entry.kind)
        {
            case Kind.Chat:
                var hud = MultiplayerHud.Instance;
                if (hud == null) return;
                if (hud.ChatOpen) hud.CloseChat();
                else hud.OpenChatFromTouch();
                break;
            case Kind.Players:
                SetPlayersShown(!playersShown);
                break;
            case Kind.Hold:
                break;
            default:
                HGInput.PulseVirtualKey(entry.Key, 2);
                break;
        }
    }

    private static void SetPlayersShown(bool shown)
    {
        playersShown = shown;
        HGInput.SetVirtualKey(Controls.keys[Controls.SEE_PLAYER], shown);
    }

    private void Update()
    {
        if (root == null) return;
        bool plaza = MultiplayerHud.InPlazaChat;
        bool inLobby = MultiplayerSession.IsInLobby || plaza;
        if (root.activeSelf != inLobby)
        {
            root.SetActive(inLobby);
            if (!inLobby && playersShown) SetPlayersShown(false);
        }
        if (!inLobby) return;
        KeepClearOfSceneButtons();

        var hud = MultiplayerHud.Instance;
        bool chatOpen = hud != null && hud.ChatOpen;
        bool gameplay = !plaza && PlayerScript.player != null && !MultiplayerLobbyUi.IsOpenInGame &&
                        SceneManager.GetActiveScene().name != "LevelSelect";
        foreach (var e in entries)
        {
            bool show = e.kind == Kind.Chat || (!chatOpen && !MultiplayerLobbyUi.IsOpenInGame && (!e.gameplayOnly || gameplay));
            if (e.go.activeSelf != show) e.go.SetActive(show);
        }
        entries[0].image.color = chatOpen ? Active : Idle;
        entries[1].image.color = playersShown ? Active : Idle;
        if ((chatOpen || MultiplayerLobbyUi.IsOpenInGame) && playersShown) SetPlayersShown(false);
        if (playersShown && !HGInput.IsVirtualKeyHeld(Controls.keys[Controls.SEE_PLAYER])) SetPlayersShown(true);
        if (group != null) group.alpha = PlayerScript.player == null || PlayerScript.player.canvasVisible ? 1f : 0.35f;
        ApplyLanguage(false);
    }

    private void KeepClearOfSceneButtons()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.handle != sceneHandle)
        {
            sceneHandle = scene.handle;
            avoidRect = null;
            foreach (var button in FindObjectsOfType<Button>())
                if (button.name == "Playtest") { avoidRect = (RectTransform)button.transform; break; }
        }
        float top = 14f;
        if (avoidRect != null && avoidRect.gameObject.activeInHierarchy && canvas != null && canvas.scaleFactor > 0f)
        {
            avoidRect.GetWorldCorners(corners);
            float bottom = Mathf.Min(corners[0].y, corners[1].y);
            top = Mathf.Max(top, (Screen.height - bottom) / canvas.scaleFactor + 10f);
        }
        if (Mathf.Abs(bar.anchoredPosition.y + top) > 0.5f) bar.anchoredPosition = new Vector2(0f, -top);
    }

    private void ApplyLanguage(bool force)
    {
        bool korean = GunsawLocalizationRuntime.IsKorean;
        if (!force && korean == lastKorean) return;
        lastKorean = korean;
        foreach (var e in entries) e.text.text = korean ? e.ko : e.en;
    }

    private void OnDestroy()
    {
        if (root != null) Destroy(root);
    }

    internal static void WireSoftKeyboard(TMP_InputField field)
    {
        if (field == null) return;
        field.shouldHideMobileInput = false;
        field.lineType = TMP_InputField.LineType.MultiLineNewline;
        field.onValueChanged.AddListener(value =>
        {
            var hud = MultiplayerHud.Instance;
            if (hud == null || !hud.ChatOpen || string.IsNullOrEmpty(value)) return;
            int enter = value.IndexOfAny(new[] { '\n', '\r' });
            if (enter < 0) return;
            hud.ChatInput = value.Substring(0, enter).Replace("\r", "").Replace("\n", "");
            field.SetTextWithoutNotify(hud.ChatInput);
            hud.Submit();
        });
        field.onTouchScreenKeyboardStatusChanged.AddListener(status =>
        {
            var hud = MultiplayerHud.Instance;
            if (hud == null || !hud.ChatOpen) return;
            if (status == TouchScreenKeyboard.Status.Canceled) field.DeactivateInputField();
        });
    }
}
#endif
