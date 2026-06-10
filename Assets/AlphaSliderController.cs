using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Drives the alpha (transparency) of materials in real time from a UI Slider.
public class AlphaSliderController : MonoBehaviour
{
    public Material[] targetMaterials;
    public Slider slider;
    public TMP_Text valueLabel;

    void Start()
    {
        if (targetMaterials == null || targetMaterials.Length == 0 || slider == null)
            return;

        slider.minValue = 0f;
        slider.maxValue = 1f;

        float a = 1f;
        foreach (var mat in targetMaterials) {
            if (mat != null && mat.HasProperty("_Color")) {
                a = mat.color.a;
                break;
            }
        }
        slider.SetValueWithoutNotify(a);
        UpdateLabel(a);

        slider.onValueChanged.AddListener(OnAlphaChanged);
    }

    void OnAlphaChanged(float value)
    {
        foreach (Material mat in targetMaterials)
        {
            if (mat != null && mat.HasProperty("_Color"))
            {
                Color c = mat.color;
                c.a = value;
                mat.color = c;
            }
        }
        UpdateLabel(value);
    }

    void UpdateLabel(float value)
    {
        if (valueLabel != null)
            valueLabel.text = "Opacity: " + Mathf.RoundToInt(value * 100f) + "%";
    }
}
