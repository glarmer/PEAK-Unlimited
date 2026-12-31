using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using PEAKUnlimited.Localisation;
using PEAKUnlimited.Util.Debugging;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PEAKUnlimited.Configuration;

public class ModConfigurationUI : MenuWindow
{
    private List<Option> _options; 
    public bool visible;
    private int _selectedIndex;

    private bool _waitingForBinding = false;
    private Option _bindingTarget;

    private Texture2D _whiteTex;
    private GUIStyle _titleStyle;
    private GUIStyle _rowStyle;
    private GUIStyle _hintStyle;
    private GUIStyle _buttonStyle;

    private string TitleText => $"{LocalisationLoader.GetText(LocalisationKeys.ConfigMenu.Title)} | v" + Plugin.Version;
    private string _hintTextPrefix = "";

    private int _rowHeight = 32;
    private int _panelWidth = 460;
    private int _pad = 12;

    private int _titleFontSize = 22;
    private int _optionFontSize = 16;
    private int _hintFontSize = 14;

    private const int ButtonWidth = 30;
    private const int ButtonHeight = 30;
    private const int ButtonHintSpacing = 4;

    public static ModConfigurationUI Instance;

    private string GetAndSetHintText(string prefix = "")
    {
        if (prefix != "")
        {
            _hintTextPrefix = prefix;
        }
        return $"{_hintTextPrefix} {LocalisationLoader.GetText(LocalisationKeys.ConfigMenu.Hint)}";
    }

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
        visible = !visible;

        if (visible)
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
        float maxWidth = _titleStyle.CalcSize(new GUIContent(TitleText)).x;

        foreach (Option option in _options)
        {
            float w = _rowStyle.CalcSize(new GUIContent($"{option.Label}: {option.DisplayValue()}")).x;
            if (w > maxWidth) maxWidth = w;
        }

        int hintWidth = CalculateHintWidth();
        maxWidth = Mathf.Max(maxWidth, hintWidth);

        _panelWidth = Mathf.Clamp((int)maxWidth + _pad * 2, 460, Screen.width - _pad * 2);
    }

    private int CalculateHintWidth()
    {
        float lineHeight = _hintStyle.CalcHeight(new GUIContent("Test"), 9999);
        float maxAllowedHeight = lineHeight * 2;

        int testWidth = 200;
        while (testWidth < Screen.width - _pad * 2)
        {
            float h = _hintStyle.CalcHeight(new GUIContent(GetAndSetHintText()), testWidth);
            if (h <= maxAllowedHeight)
                return testWidth;

            testWidth += 20;
        }

        return Screen.width - _pad * 2;
    }

    private void Scale(int scale)
    {
        if (scale < 0 && _hintFontSize < 2)
        {
            return;
        }

        _titleFontSize += scale * 2;
        _optionFontSize += scale * 2;
        _hintFontSize += scale * 2;

        _rowHeight = _optionFontSize + 16;

        CalculatePanelWidth();
    }

    public void Init(List<Option> options)
    {
        _options = options ?? new List<Option>();
        _selectedIndex = 0;

        GetAndSetHintText(Plugin.ConfigurationHandler.ConfigMenuKey.Value.Split("/")[^1].ToUpperInvariant() + ":");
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
            fontSize = _titleFontSize,
            alignment = TextAnchor.MiddleLeft,
            fontStyle = FontStyle.Bold
        };

        _rowStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = _optionFontSize,
            padding = new RectOffset(10, 10, 4, 4)
        };

        _hintStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = _hintFontSize,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true
        };

        _buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = _optionFontSize,
            alignment = TextAnchor.MiddleCenter
        };
    }

    public override void Update()
    {
        if (_waitingForBinding && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            foreach (KeyControl key in Keyboard.current.allKeys)
            {
                if (key.wasPressedThisFrame)
                {
                    string controlPath = key.path;
                    _bindingTarget.StringEntry.Value = controlPath;

                    UnlimitedLogger.GetInstance().DebugMessage(LogLevel.Info, DebugLogType.ConfigurationLogic, $"Rebound {_bindingTarget.Label} to {controlPath}");

                    _waitingForBinding = false;
                    GetAndSetHintText(_bindingTarget.DisplayValue() + ":");
                    _bindingTarget = null;

                    break;
                }
            }

            return;
        }

        if (!visible || _options == null || _options.Count == 0) return;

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
        Option option = _options[_selectedIndex];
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
        Option option = _options[_selectedIndex];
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
        if (!visible) return;

        EnsureStyles();

        if (_options == null)
            _options = new List<Option>();

        CalculatePanelWidth();

        float titleHeight = _titleStyle.CalcHeight(new GUIContent(TitleText), _panelWidth - _pad * 2);
        float rowsHeight = _options.Count * (_rowHeight + 4);
        float hintHeight = _hintStyle.CalcHeight(new GUIContent(GetAndSetHintText()), _panelWidth - _pad * 2);

        int panelHeight = _pad
                          + (int)titleHeight
                          + 8
                          + (int)rowsHeight
                          + _pad
                          + (int)hintHeight
                          + ButtonHeight
                          + ButtonHintSpacing
                          + _pad;

        Rect panelRect = new Rect(20, 20, _panelWidth, panelHeight);

        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(panelRect, _whiteTex);
        GUI.color = Color.white;

        Rect titleRect = new Rect(
            panelRect.x + _pad,
            panelRect.y + _pad,
            panelRect.width - _pad * 2,
            titleHeight
        );

        GUI.Label(titleRect, TitleText, _titleStyle);

        float y = titleRect.yMax + 8;

        for (int i = 0; i < _options.Count; i++)
        {
            Rect rowRect = new Rect(
                panelRect.x + _pad,
                y,
                panelRect.width - _pad * 2,
                _rowHeight
            );

            Option option = _options[i];

            bool hover = rowRect.Contains(Event.current.mousePosition);
            if (hover && !option.IsDisabled())
                _selectedIndex = i;

            DrawOptionBackground(rowRect);

            if (i == _selectedIndex && !option.IsDisabled())
                DrawSelectedOverlay(rowRect);

            GUI.enabled = !option.IsDisabled();

            if (option.Label == LocalisationLoader.GetText(LocalisationKeys.Options.MenuKey) && _waitingForBinding)
            {
                DrawWaitingOverlay(rowRect);
                GUI.Button(rowRect, LocalisationLoader.GetText(LocalisationKeys.ConfigMenu.AnyKey), _rowStyle);
            }
            else if (GUI.Button(rowRect, $"{option.Label}: {option.DisplayValue()}", _rowStyle))
            {
                if (!option.IsDisabled())
                    ToggleSelected();
            }

            GUI.enabled = true;

            y += _rowHeight + 4;
        }

        Rect hintRect = new Rect(
            panelRect.x + _pad,
            y + _pad,
            panelRect.width - _pad * 2,
            hintHeight
        );

        GUI.Label(hintRect, GetAndSetHintText(), _hintStyle);

        float buttonY = hintRect.yMax + ButtonHintSpacing;

        if (GUI.Button(
                new Rect(panelRect.xMax - ButtonWidth * 2 - _pad, buttonY, ButtonWidth, ButtonHeight),
                "+",
                _buttonStyle
            ))
        {
            Scale(1);
        }

        if (GUI.Button(
                new Rect(panelRect.xMax - ButtonWidth - _pad, buttonY, ButtonWidth, ButtonHeight),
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

    private new void OnDestroy()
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