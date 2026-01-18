using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EditorTypeSelector : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private Color _selectedIconColor, _unselectedIconColor, _selectedColor, _unselectedColor;

    [SerializeField]
    private TMP_FontAsset _selectedFont, _unselectedFont;

    [SerializeField]
    private Image _lineIcon, _wordIcon, _lineBackground, _wordBackground;

    [SerializeField]
    private TMP_Text _lineText, _wordText;

    private void Awake()
    {
        _editorType = EditorType.Line;
        SwitchTo(_editorType);
    }

    private void SwitchTo(EditorType type)
    {
        _editorType = type;
        switch (type)
        {
            case EditorType.Line:
                _lineIcon.color = _selectedIconColor;
                _wordIcon.color = _unselectedIconColor;
                _lineBackground.color = _selectedColor;
                _wordBackground.color = _unselectedColor;
                _lineText.font = _selectedFont;
                _wordText.font = _unselectedFont;
                break;
            case EditorType.Word:
                _lineIcon.color = _unselectedIconColor;
                _wordIcon.color = _selectedIconColor;
                _lineBackground.color = _unselectedColor;
                _wordBackground.color = _selectedColor;
                _lineText.font = _unselectedFont;
                _wordText.font = _selectedFont;
                break;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private EditorType _editorType;

    /// <inheritdoc />
    public void OnPointerClick(PointerEventData eventData)
    {
        if (_editorType == EditorType.Line)
        {
            SwitchTo(EditorType.Word);
        }
        else
        {
            SwitchTo(EditorType.Line);
        }
    }
}

public enum EditorType
{
    Line,
    Word
}
