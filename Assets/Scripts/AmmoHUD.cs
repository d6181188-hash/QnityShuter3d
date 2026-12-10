using UnityEngine;
using UnityEngine.UI;

public class AmmoHUD : MonoBehaviour
{
    Text ammoText;
    Text hintText;
    Image crosshair;

    void Start()
    {
        BuildUi();

        var combat = FindFirstObjectByType<PlayerCombat>();
        if (combat != null)
        {
            combat.AmmoChanged += OnAmmoChanged;
            OnAmmoChanged(combat.CurrentAmmo, combat.magazineSize, combat.IsReloading);
        }
    }

    void BuildUi()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        var canvasGo = new GameObject("HUDCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        ammoText = CreateText(canvasGo.transform, "AmmoText", font, 42, TextAnchor.LowerRight);
        var ammoRt = ammoText.rectTransform;
        ammoRt.anchorMin = new Vector2(1f, 0f);
        ammoRt.anchorMax = new Vector2(1f, 0f);
        ammoRt.pivot = new Vector2(1f, 0f);
        ammoRt.anchoredPosition = new Vector2(-48f, 42f);
        ammoRt.sizeDelta = new Vector2(420f, 80f);

        hintText = CreateText(canvasGo.transform, "HintText", font, 22, TextAnchor.LowerRight);
        hintText.color = new Color(1f, 1f, 1f, 0.7f);
        var hintRt = hintText.rectTransform;
        hintRt.anchorMin = new Vector2(1f, 0f);
        hintRt.anchorMax = new Vector2(1f, 0f);
        hintRt.pivot = new Vector2(1f, 0f);
        hintRt.anchoredPosition = new Vector2(-48f, 18f);
        hintRt.sizeDelta = new Vector2(520f, 36f);
        hintText.text = "ЛКМ стріляти  •  R перезарядка  •  Shift біг  •  Пробіл стрибок у бігу";

        var crossGo = new GameObject("Crosshair", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        crossGo.transform.SetParent(canvasGo.transform, false);
        crosshair = crossGo.GetComponent<Image>();
        crosshair.color = Color.white;
        var crt = crosshair.rectTransform;
        crt.anchorMin = crt.anchorMax = crt.pivot = new Vector2(0.5f, 0.5f);
        crt.sizeDelta = new Vector2(6f, 6f);
    }

    static Text CreateText(Transform parent, string name, Font font, int size, TextAnchor align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = align;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    void OnAmmoChanged(int current, int max, bool reloading)
    {
        if (ammoText == null)
            return;

        ammoText.text = reloading ? "Перезарядка..." : current + " / " + max;
        ammoText.color = current == 0 || reloading ? new Color(1f, 0.75f, 0.2f) : Color.white;
    }
}
