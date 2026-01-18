using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

[Serializable]
public class SectionColor
{
    public string sectionName;
    public Color color;

    public SectionColor(string name, Color col)
    {
        sectionName = name;
        color = col;
    }

    public Color GetHexColor()
    {
        return color;
    }
}

public class EditorBulkEditInputField : MonoBehaviour
{
    private TMP_InputField _inputField;

    [Header("Section Colors")] [SerializeField]
    private SectionColor _intro = new("INTRO", new Color(1f, 0.84f, 0f, 0.3f));

    [SerializeField]
    private SectionColor _verse = new("VERSE", new Color(0.4f, 0.7f, 1f, 0.3f));

    [SerializeField]
    private SectionColor
        _preChorus = new("PRE-CHORUS", new Color(1f, 0.6f, 0.2f, 0.3f));

    [SerializeField]
    private SectionColor
        _chorus = new("CHORUS", new Color(1f, 0.2f, 0.4f, 0.3f));

    [SerializeField]
    private SectionColor _hook = new("HOOK", new Color(0.9f, 0f, 0.9f, 0.3f));

    [SerializeField]
    private SectionColor _bridge = new("BRIDGE", new Color(0.5f, 0.3f, 0.8f, 0.3f));

    [SerializeField]
    private SectionColor _outro = new("OUTRO", new Color(0.3f, 0.5f, 0.7f, 0.3f));

    [SerializeField]
    private SectionColor _defaultSection = new("DEFAULT", new Color(0.6f, 0.6f, 0.6f, 0.2f));

    private const string GroupRegex =
        @"(?:\[([^\]]+)\]|#(\S+))\s*\n((?:(?!\[)(?!#)[^\n]+(?:\n(?!\[)(?!#)(?!\s*\n\s*\n)[^\n]+)*)?(?:\n(?!\[)(?!#)(?=\s*\n\s*\n))?)";

    [SerializeField]
    private EditorHighlight _highlightPrefab;

    [SerializeField]
    private RectTransform _highlightContainer;

    [SerializeField]
    private Vector4 _highlightPadding = new(2f, 2f, 0f, 0f);

    [SerializeField]
    private float _pasteDelay = 0.1f;

    private void Awake()
    {
        _inputField = GetComponent<TMP_InputField>();
        _inputField.onValueChanged.AddListener(OnValueChanged);
    }

    private Coroutine _formattingCoroutine;

    private void OnValueChanged(string newValue)
    {
        if (_formattingCoroutine != null)
        {
            StopCoroutine(_formattingCoroutine);
        }

        _formattingCoroutine = StartCoroutine(FormatTextCoroutine(newValue));
    }

    private List<GameObject> _activeHighlights = new();

    private IEnumerator FormatTextCoroutine(string value)
    {
        // Necessary to wait a frame to ensure paste operation is complete; otherwise overhead
        yield return new WaitForSeconds(_pasteDelay);

        foreach (var highlight in _activeHighlights)
        {
            Destroy(highlight);
        }

        _activeHighlights.Clear();

        _inputField.textComponent.ForceMeshUpdate();

        var textInfo = _inputField.textComponent.textInfo;
        var matches = Regex.Matches(value, GroupRegex, RegexOptions.Multiline);
        foreach (Match match in matches)
        {
            var header = !string.IsNullOrEmpty(match.Groups[1].Value)
                ? match.Groups[1].Value
                : match.Groups[2].Value;

            var color = GetColorForSection(header);

            var startCharIndex = match.Index;
            var endCharIndex = match.Index + match.Length - 1;

            CreateHighlight(startCharIndex, endCharIndex, color, header, textInfo);
        }
    }

    private void CreateHighlight(int startChar, int endChar, Color color, string n, TMP_TextInfo textInfo)
    {
        if (startChar >= textInfo.characterCount || endChar >= textInfo.characterCount)
            return;

        // Find the actual visible character range
        int firstVisibleChar = -1;
        int lastVisibleChar = -1;

        for (int i = startChar; i <= endChar && i < textInfo.characterCount; i++)
        {
            if (textInfo.characterInfo[i].isVisible)
            {
                if (firstVisibleChar == -1)
                    firstVisibleChar = i;
                lastVisibleChar = i;
            }
        }

        if (firstVisibleChar == -1 || lastVisibleChar == -1)
            return;

        // Get bounds of the entire section
        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int i = firstVisibleChar; i <= lastVisibleChar; i++)
        {
            if (!textInfo.characterInfo[i].isVisible)
                continue;

            var charInfo = textInfo.characterInfo[i];

            minX = Mathf.Min(minX, charInfo.bottomLeft.x);
            maxX = Mathf.Max(maxX, charInfo.topRight.x);
            minY = Mathf.Min(minY, charInfo.bottomLeft.y);
            maxY = Mathf.Max(maxY, charInfo.topLeft.y);
        }

        var highlight = Instantiate(_highlightPrefab, _highlightContainer);
        var rectTransform = highlight.GetComponent<RectTransform>();
        highlight.SetColor(color, 0.1f, 0.05f);
        highlight.SetLabel(n);

        rectTransform.anchorMin = new Vector2(0f, 0f);
        rectTransform.anchorMax = new Vector2(0f, 0f);
        rectTransform.pivot = new Vector2(0f, 0f);

        rectTransform.anchoredPosition = new Vector2(minX, minY);
        rectTransform.sizeDelta = new Vector2(maxX - minX, maxY - minY);

        _activeHighlights.Add(highlight.gameObject);
    }

    private Color GetColorForSection(string header)
    {
        var normalizedHeader = header.ToUpper().Replace(" ", "").Replace("-", "");

        return normalizedHeader switch
        {
            "INTRO" => _intro.GetHexColor(),
            "VERSE" or "VERSE1" or "VERSE2" or "VERSE3" => _verse.GetHexColor(),
            "PRECHORUS" or "PRE" => _preChorus.GetHexColor(),
            "CHORUS" => _chorus.GetHexColor(),
            "HOOK" => _hook.GetHexColor(),
            "BRIDGE" => _bridge.GetHexColor(),
            "OUTRO" => _outro.GetHexColor(),
            _ => _defaultSection.GetHexColor()
        };
    }

    private void Update()
    {
    }

    private void OnDestroy()
    {
        _inputField.onValueChanged.RemoveListener(OnValueChanged);
    }
}