using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EditableText : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GameObject _hoverHighlight;

    [SerializeField] private TMP_Text _textComponent;
    [SerializeField] private TMP_InputField _inputField;

    [SerializeField] private string _defaultText = "Unspecified";

    private bool _isEditing = false;
    private bool _isHovering = false;

    public string Text {
        get => _textComponent.text;
        set
        {
            _textComponent.text = value;
            _inputField.text = value;
        }
    }

    private void Awake()
    {
        _inputField.gameObject.SetActive(false);
        if (_hoverHighlight != null)
        {
            _hoverHighlight.SetActive(false);
        }

        Text = _defaultText;
        ReapplySize();
    }

    /// <inheritdoc />
    public void OnPointerClick(PointerEventData eventData)
    {
        if (_hoverHighlight != null)
        {
            _hoverHighlight.SetActive(false);
        }

        _inputField.gameObject.SetActive(true);

        _inputField.text = _textComponent.text;

        _textComponent.enabled = false;

        _inputField.onEndEdit.RemoveAllListeners();

        _inputField.onEndEdit.AddListener(OnInputFieldEndEdit);

        _inputField.onValueChanged.RemoveAllListeners();

        _inputField.onValueChanged.AddListener(OnInputFieldValueChanged);

        _inputField.interactable = true;
        _inputField.ActivateInputField();
        _inputField.Select();

        _isEditing = true;
    }

    private void OnInputFieldValueChanged(string text)
    {
        _rect ??= GetComponent<RectTransform>();

        var textSize = _textComponent.GetPreferredValues(text);

        if (textSize.x > _rect.rect.width)
        {
            _rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textSize.x);
        }
    }

    private void OnInputFieldEndEdit(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            text = _defaultText;
        }

        _isEditing = false;

        if (_hoverHighlight != null && _isHovering)
        {
            _hoverHighlight.SetActive(true);
        }

        _inputField.gameObject.SetActive(false);

        Text = text;
        _textComponent.enabled = true;

        ReapplySize();
    }

    /// <inheritdoc />
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_hoverHighlight != null && !_isEditing)
        {
            _hoverHighlight.SetActive(true);
        }

        _isHovering = true;
    }

    /// <inheritdoc />
    public void OnPointerExit(PointerEventData eventData)
    {
        if (_hoverHighlight != null)
        {
            _hoverHighlight.SetActive(false);
        }

        _isHovering = false;
    }

    private RectTransform _rect;

    private void ReapplySize(string text = null)
    {
        _rect ??= GetComponent<RectTransform>();

        var textSize = _textComponent.GetPreferredValues(text ?? _textComponent.text);
        _rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textSize.x);
        _rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, textSize.y);
    }
}
