using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class BackGroundMover : MonoBehaviour
{
    private const float k_maxLength = 1f;
    private const string k_propName = "_MainTex";

    [SerializeField] private Transform m_cameraTransform;//カメラトランフォーム
    [SerializeField] private float m_scrollSpeed = 0.01f; // スクロール倍率（感度）

    private Material m_copiedMaterial;
    private Vector2 m_currentOffset;
    private Vector2 m_initialPosition;

    private void Start()
    {
        var image = GetComponent<Image>();

        // マテリアルをコピー（共有マテリアルを直接いじるとエラーが出るため）
        m_copiedMaterial = new Material(image.material);
        image.material = m_copiedMaterial;
        m_initialPosition = m_cameraTransform.position;
    }

    private void Update()
    {




        // 速度に応じてオフセットを加算
        Vector2 moving = m_cameraTransform.transform.position;
        moving -= m_initialPosition;
        m_currentOffset = moving * m_scrollSpeed;

        // テクスチャ座標を0〜1にループ
        m_currentOffset.x = Mathf.Repeat(m_currentOffset.x, k_maxLength);
        m_currentOffset.y = Mathf.Repeat(m_currentOffset.y, k_maxLength);

        // マテリアルに反映
        m_copiedMaterial.SetTextureOffset(k_propName, m_currentOffset);
    }

    private void OnDestroy()
    {
        // コピーしたマテリアルだけを破棄（安全）
        if (m_copiedMaterial != null)
        {
            Destroy(m_copiedMaterial);
        }
    }
}
