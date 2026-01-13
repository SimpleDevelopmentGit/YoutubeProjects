using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

[ExecuteAlways]
public class RadialMenu : MonoBehaviour
{
    [Header("Layout")]
    public float radius = 150f;
    public float startAngle = 90f;
    public GameObject RadialMenuObj;

    [Header("Button Background")]
    public Sprite buttonBackground;
    public Color defaultColor = Color.white;
    public Color hoverColor = Color.cyan;
    public float hoverScale = 1.15f;

    [Header("Icon Settings")]
    public Vector2 iconSize = new Vector2(32, 32);

    [Header("Open & Close")]
    public bool startOpen = true;
    public float openCloseDuration = 0.2f;
    public AnimationCurve openCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Tooltip("Scene objects")]
    public List<RadialMenuItem> items = new();

    [Header("Center Icon")]
    [SerializeField] Image centerIcon;
    [SerializeField] Vector2 centerIconSize = new Vector2(48, 48);

    CanvasGroup canvasGroup;
    Coroutine openCloseRoutine;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (!canvasGroup)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Toggle();
        }
    }

    void OnEnable()
    {
        UpdateLayout();
        ApplyDefaultsToAll();

        if (startOpen)
            Open(true);
        else
            Close(true);

        if (centerIcon)
        {
            centerIcon.rectTransform.sizeDelta = centerIconSize;
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!Application.isPlaying) return;

        UpdateLayout();
        ApplyDefaultsToAll();
    }
#endif

    public void Open(bool instant = false)
    {
        if (IsOpen) return;

        IsOpen = true;
        SetInteractable(true);

        StartOpenClose(instant, 0f, 1f);
    }

    public void Close(bool instant = false)
    {
        if (!IsOpen) return;

        IsOpen = false;
        SetInteractable(false);

        StartOpenClose(instant, 1f, 0f);
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    void StartOpenClose(bool instant, float from, float to)
    {
        if (openCloseRoutine != null)
            StopCoroutine(openCloseRoutine);

        if (instant)
        {
            SetVisualState(to);
            return;
        }

        openCloseRoutine = StartCoroutine(OpenCloseRoutine(from, to));
    }

    System.Collections.IEnumerator OpenCloseRoutine(float from, float to)
    {
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / openCloseDuration;
            float v = Mathf.Lerp(from, to, openCurve.Evaluate(t));
            SetVisualState(v);
            yield return null;
        }

        SetVisualState(to);
    }

    void SetVisualState(float v)
    {
        canvasGroup.alpha = v;
        if(RadialMenuObj != null)
        RadialMenuObj.transform.localScale = Vector3.one * v;
    }

    void SetInteractable(bool value)
    {
        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;
    }

    public void UpdateLayout()
    {
        int count = items.Count;
        if (count == 0) return;

        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            if (!items[i]) continue;

            RectTransform rect = items[i].GetComponent<RectTransform>();

            float angle = startAngle - step * i;
            float rad = angle * Mathf.Deg2Rad;

            rect.anchoredPosition = new Vector2(
                Mathf.Cos(rad) * radius,
                Mathf.Sin(rad) * radius
            );
        }
    }

    public void ApplyDefaultsToAll()
    {
        foreach (var item in items)
        {
            if (!item) continue;
            ApplyDefaultsToItem(item);
        }
    }

    public void ApplyDefaultsToItem(RadialMenuItem item)
    {
        if (!item) return;

        if (item.BackgroundImage)
        {
            item.BackgroundImage.sprite = buttonBackground;
            item.BackgroundImage.color = defaultColor;
        }

        if (item.IconRect)
        {
            item.IconRect.sizeDelta = iconSize;
        }
    }

    public void SetCenterIcon(Sprite sprite)
    {
        if (!centerIcon) return;

        centerIcon.sprite = sprite;
        centerIcon.enabled = sprite != null;
    }
}
