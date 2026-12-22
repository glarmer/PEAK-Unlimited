using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PEAKUnlimited.Configuration;

public class ModConfigurationUI : MenuWindow
{
    private List<Option> _options;
    public bool _visible;
    private int _selectedIndex;

    private bool _waitingForBinding = false;
    private Option _bindingTarget;

    private Texture2D _whiteTex;
    private GUIStyle _titleStyle;
    private GUIStyle _rowStyle;
    private GUIStyle _hintStyle;
    private GUIStyle _buttonStyle;

    private string titleText;
    private string hintText;

    private int RowHeight = 32;
    private int PanelWidth = 460;
    private int Pad = 12;

    private int TitleFontSize = 22;
    private int OptionFontSize = 16;
    private int HintFontSize = 14;

    private const int ButtonWidth = 30;
    private const int ButtonHeight = 30;
    private const int ButtonHintSpacing = 4;

    public static ModConfigurationUI Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        StartClosed();
    }

    public void ToggleMenu()
    {
        _visible = !_visible;

        if (_visible)
        {
            Open();

            if (_options != null && _options.Count > 0 && _options[_selectedIndex].IsDisabled())
                CycleSelection(1);
        }
        else
        {
            Close();
        }
    }

    private void CalculatePanelWidth()
    {
        float maxWidth = _titleStyle.CalcSize(new GUIContent(titleText)).x;

        foreach (var option in _options)
        {
            float w = _rowStyle.CalcSize(new GUIContent($"{option.Label}: {option.DisplayValue()}")).x;
            if (w > maxWidth) maxWidth = w;
        }

        // The hint has two explicit lines. Measure both in logical pixels before scaling.
        float hintWidth = _hintStyle.CalcSize(new GUIContent(hintText)).x;
        PanelWidth = Mathf.Max(460, Mathf.CeilToInt(Mathf.Max(maxWidth, hintWidth)) + Pad * 2);
    }

    private void Scale(int direction)
    {
        var zoom = Plugin.ConfigurationHandler.MenuZoom;
        zoom.Value = Mathf.Clamp(Mathf.Round(zoom.Value * 10f + direction) / 10f, 0.7f, 1.6f);
    }

    public void Init(List<Option> options)
    {
        _options = options ?? new List<Option>();
        _selectedIndex = 0;

        titleText = MenuText.Pick("PEAK Unlimited Settings", "多人房间设置") + " | v" + Plugin.Version;
        hintText = MenuText.Hint(MenuText.KeyName(Plugin.ConfigurationHandler.ConfigMenuKey.Value));
    }

    private void EnsureStyles()
    {
        if (_whiteTex == null)
        {
            _whiteTex = new Texture2D(1, 1);
            _whiteTex.SetPixel(0, 0, Color.white);
            _whiteTex.Apply();
        }

        _titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = TitleFontSize,
            alignment = TextAnchor.MiddleLeft,
            fontStyle = FontStyle.Bold
        };

        _rowStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = OptionFontSize,
            padding = new RectOffset(10, 10, 4, 4)
        };

        _hintStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = HintFontSize,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true
        };

        _buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = OptionFontSize,
            alignment = TextAnchor.MiddleCenter
        };
    }

    private void Update()
    {
        if (_waitingForBinding && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            foreach (var key in Keyboard.current.allKeys)
            {
                if (key.wasPressedThisFrame)
                {
                    string controlPath = key.path;
                    _bindingTarget.StringEntry.Value = controlPath;

                    Plugin.Logger.LogInfo($"Rebound {_bindingTarget.Label} to {controlPath}");

                    _waitingForBinding = false;
                    hintText = MenuText.Hint(_bindingTarget.DisplayValue());
                    _bindingTarget = null;

                    break;
                }
            }

            return;
        }

        if (!_visible || _options == null || _options.Count == 0) return;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            bool reverse = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            CycleSelection(reverse ? -1 : 1);
        }

        if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.Plus))
        {
            Scale(1);
        }

        if (Input.GetKeyDown(KeyCode.Minus))
        {
            Scale(-1);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
            CycleSelection(-1);

        if (Input.GetKeyDown(KeyCode.DownArrow))
            CycleSelection(1);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            ToggleSelected();

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            AdjustNumerical(-1);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            AdjustNumerical(1);

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll > 0f)
            AdjustNumerical(1);
        else if (scroll < 0f)
            AdjustNumerical(-1);
    }

    private void ToggleSelected()
    {
        var option = _options[_selectedIndex];
        if (option.IsDisabled()) return;

        switch (option.Type)
        {
            case Option.OptionType.Bool:
                option.BoolEntry.Value = !option.BoolEntry.Value;
                break;

            case Option.OptionType.Int:
                int next = option.IntEntry.Value + option.Step;
                if (next > option.MaxInt) next = option.MinInt;
                option.IntEntry.Value = next;
                break;

            case Option.OptionType.Float:
                float nextFloat = option.FloatEntry.Value + option.FloatStep;
                if (nextFloat > option.MaxFloat) nextFloat = option.MinFloat;
                option.FloatEntry.Value = nextFloat;
                break;

            case Option.OptionType.InputAction:
                _waitingForBinding = true;
                _bindingTarget = option;
                break;
        }
    }

    private void AdjustNumerical(int delta)
    {
        var option = _options[_selectedIndex];
        if (option.IsDisabled()) return;

        if (option.Type == Option.OptionType.Int)
        {
            int newValue = Mathf.Clamp(option.IntEntry.Value + delta * option.Step, option.MinInt, option.MaxInt);
            option.IntEntry.Value = newValue;
        }
        else if (option.Type == Option.OptionType.Float)
        {
            float newValue = Mathf.Clamp(option.FloatEntry.Value + delta * option.FloatStep, option.MinFloat, option.MaxFloat);
            option.FloatEntry.Value = newValue;
        }
    }

    private void CycleSelection(int delta)
    {
        if (_options == null || _options.Count == 0)
            return;

        int startIndex = _selectedIndex;

        do
        {
            _selectedIndex = (_selectedIndex + delta) % _options.Count;

            if (_selectedIndex < 0)
                _selectedIndex += _options.Count;

            if (!_options[_selectedIndex].IsDisabled())
                break;

        } while (_selectedIndex != startIndex);
    }

    private void OnGUI()
    {
        if (!_visible) return;

        EnsureStyles();

        if (_options == null)
            _options = new List<Option>();

        CalculatePanelWidth();

        float titleHeight = _titleStyle.CalcHeight(new GUIContent(titleText), PanelWidth - Pad * 2);
        float rowsHeight = _options.Count * (RowHeight + 4);
        float hintHeight = _hintStyle.CalcHeight(new GUIContent(hintText), PanelWidth - Pad * 2);

        int panelHeight = Pad
                          + Mathf.CeilToInt(titleHeight)
                          + 8
                          + (int)rowsHeight
                          + Pad
                          + Mathf.CeilToInt(hintHeight)
                          + ButtonHeight
                          + ButtonHintSpacing
                          + Pad;

        // Scale one logical coordinate space for drawing and IMGUI pointer hit testing.
        const float margin = 20f;
        float scale = CalculateScale(Screen.width, Screen.height, PanelWidth + 2 * margin,
            panelHeight + 2 * margin, Plugin.ConfigurationHandler.MenuZoom.Value);
        if (scale <= 0f) return;

        var matrix = GUI.matrix;
        var color = GUI.color;
        var enabled = GUI.enabled;
        try
        {
            GUI.matrix = matrix * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            DrawPanel(new Rect(margin, margin, PanelWidth, panelHeight), titleHeight, hintHeight);
        }
        finally
        {
            GUI.matrix = matrix;
            GUI.color = color;
            GUI.enabled = enabled;
        }
    }

    internal static float CalculateScale(int width, int height, float panelWidth, float panelHeight, float zoom)
    {
        float autoScale = Mathf.Max(1f, Mathf.Min(width / 1920f, height / 1080f));
        float fit = Mathf.Min(width / panelWidth, height / panelHeight);
        return Mathf.Min(autoScale * zoom, fit);
    }

    private void DrawPanel(Rect panelRect, float titleHeight, float hintHeight)
    {

        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(panelRect, _whiteTex);
        GUI.color = Color.white;

        var titleRect = new Rect(
            panelRect.x + Pad,
            panelRect.y + Pad,
            panelRect.width - Pad * 2,
            titleHeight
        );

        GUI.Label(titleRect, titleText, _titleStyle);

        float y = titleRect.yMax + 8;

        for (int i = 0; i < _options.Count; i++)
        {
            var rowRect = new Rect(
                panelRect.x + Pad,
                y,
                panelRect.width - Pad * 2,
                RowHeight
            );

            var option = _options[i];

            bool hover = rowRect.Contains(Event.current.mousePosition);
            if (hover && !option.IsDisabled())
                _selectedIndex = i;

            DrawOptionBackground(rowRect);

            if (i == _selectedIndex && !option.IsDisabled())
                DrawSelectedOverlay(rowRect);

            GUI.enabled = !option.IsDisabled();

            if (_waitingForBinding && option == _bindingTarget)
            {
                DrawWaitingOverlay(rowRect);
                GUI.Button(rowRect, MenuText.Pick("Press any key...", "请按任意键…"), _rowStyle);
            }
            else if (GUI.Button(rowRect, $"{option.Label}: {option.DisplayValue()}", _rowStyle))
            {
                if (!option.IsDisabled())
                    ToggleSelected();
            }

            GUI.enabled = true;

            y += RowHeight + 4;
        }

        var hintRect = new Rect(
            panelRect.x + Pad,
            y + Pad,
            panelRect.width - Pad * 2,
            hintHeight
        );

        GUI.Label(hintRect, hintText, _hintStyle);

        float buttonY = hintRect.yMax + ButtonHintSpacing;

        if (GUI.Button(
                new Rect(panelRect.xMax - ButtonWidth * 2 - Pad, buttonY, ButtonWidth, ButtonHeight),
                "+",
                _buttonStyle
            ))
        {
            Scale(1);
        }

        if (GUI.Button(
                new Rect(panelRect.xMax - ButtonWidth - Pad, buttonY, ButtonWidth, ButtonHeight),
                "-",
                _buttonStyle
            ))
        {
            Scale(-1);
        }
    }

    private void DrawOptionBackground(Rect rect)
    {
        GUI.color = new Color(0.3f, 0.3f, 0.3f, 0.8f);
        GUI.DrawTexture(rect, _whiteTex);
        GUI.color = Color.white;
    }

    private void DrawSelectedOverlay(Rect rect)
    {
        GUI.color = new Color(1f, 1f, 1f, 0.24f);
        GUI.DrawTexture(rect, _whiteTex);
        GUI.color = Color.white;
    }

    private void DrawWaitingOverlay(Rect rect)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(rect, _whiteTex);
        GUI.color = Color.white;
    }

    private void OnDestroy()
    {
        if (_whiteTex != null)
        {
            Destroy(_whiteTex);
            _whiteTex = null;
        }

        if (Instance == this)
            Instance = null;
    }
}