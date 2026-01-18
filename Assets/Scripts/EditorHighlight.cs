using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EditorHighlight : MonoBehaviour
{
    [SerializeField]
    private Image _backImage, _frontImage;

    [SerializeField]
    private TMP_Text _labelText;

    public void SetColor(Color color, float? frontAlpha = null, float? backAlpha = null)
    {
        _backImage.color = new Color(color.r, color.g, color.b, backAlpha ?? color.a);
        _frontImage.color = new Color(color.r, color.g, color.b, frontAlpha ?? color.a);
    }

    public void SetLabel(string label)
    {
        _labelText.text = label;
    }
}