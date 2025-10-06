using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ファジーグローシェーダーのインスペクター調整用スクリプト
/// </summary>
[RequireComponent(typeof(Image))]
[ExecuteAlways]
public class FuzzyGlowController : MonoBehaviour
{
    [Header("Basic Settings")]
    [SerializeField] private Texture2D mainTexture;
    [SerializeField] private Color tintColor = Color.white;

    [Header("Glow Settings")]
    [SerializeField] private Color glowColor = Color.white;
    [SerializeField, Range(0f, 50f)] private float glowDistanceX = 10f;
    [SerializeField, Range(0f, 50f)] private float glowDistanceY = 10f;
    [SerializeField, Range(0f, 5f)] private float glowPower = 2f;

    [Header("Mask Settings")]
    [SerializeField] private Texture2D maskTexture;
    [SerializeField, Range(0f, 1f)] private float maskIntensity = 1f;

    private Image image;
    private Material material;

    private void OnValidate()
    {
        UpdateMaterial();
    }

    private void Start()
    {
        UpdateMaterial();
    }

    private void UpdateMaterial()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (image == null || image.material == null)
            return;

        material = image.material;

        if (mainTexture != null)
            material.SetTexture("_MainTex", mainTexture);

        material.SetColor("_Color", tintColor);
        material.SetColor("_GlowColor", glowColor);
        material.SetFloat("_GlowDistanceX", glowDistanceX);
        material.SetFloat("_GlowDistanceY", glowDistanceY);
        material.SetFloat("_GlowPower", glowPower);

        if (maskTexture != null)
            material.SetTexture("_MaskTex", maskTexture);

        material.SetFloat("_MaskIntensity", maskIntensity);
    }
}