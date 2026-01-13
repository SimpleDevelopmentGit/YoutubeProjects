using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[ExecuteAlways]
public class RadialMenuItem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Image backgroundImage; // Button background
    [SerializeField] Image iconImage;       // Icon child

    [SerializeField] Sprite iconSprite;
    public Sprite IconSprite => iconSprite;
    public UnityEvent onClick;

    public RectTransform IconRect => iconImage ? iconImage.rectTransform : null;
    public Image BackgroundImage => backgroundImage;

    void OnEnable()
    {
        EnsureReferences();
        ApplyIcon();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        EnsureReferences();
        ApplyIcon();
    }
#endif

    public void EnsureReferences()
    {
        if (!backgroundImage)
            backgroundImage = GetComponent<Image>();
        if (!iconImage)
            iconImage = transform.Find("Icon")?.GetComponent<Image>();
    }

    void ApplyIcon()
    {
        if (iconImage)
            iconImage.sprite = iconSprite;
    }

    public void Invoke()
    {
        onClick?.Invoke();
    }
}
