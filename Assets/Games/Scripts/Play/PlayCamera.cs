using UnityEngine;
using R3;
using System;

/// <summary>
/// 2Dスクロールゲーム用のプレイヤー追従カメラコントローラー
/// </summary>
public class PlayCamera : MonoBehaviour
{
    [Header("追従設定")]
    [SerializeField] private Transform m_target; // 追従対象（プレイヤー）
    [SerializeField] private bool m_followTarget = true; // 追従の有効/無効

    [Header("オフセット設定")]
    [SerializeField] private Vector3 m_offset = new Vector3(0, 2, -10); // カメラのオフセット位置

    [Header("スムーズ移動設定")]
    [SerializeField] private float m_smoothSpeed = 2.0f; // スムーズ移動の速度
    [SerializeField] private AnimationCurve m_smoothCurve = AnimationCurve.Linear(0, 0, 1, 1); // スムーズ移動のカーブ

    [Header("移動制限設定")]
    [SerializeField] private bool m_useBounds = false; // 移動範囲制限の有効/無効
    [SerializeField] private Bounds m_cameraBounds = new Bounds(Vector3.zero, Vector3.one * 20); // カメラの移動可能範囲

    // 内部変数
    private Camera cam;
    private Vector3 velocity = Vector3.zero;

    
    public Transform Target{get => m_target;set => m_target = value;}

    public bool FollowTarget { get => m_followTarget; set => m_followTarget = value; }
    public Vector3 Offset { get => m_offset; set => m_offset = value; }
    public float SmoothSpeed { get => m_smoothSpeed; set => m_smoothSpeed = Mathf.Max(0.1f, value); }

    void Start()
    {
        // カメラコンポーネントを取得
        cam = GetComponent<Camera>();

        // 初期位置設定
        if (m_target != null)
        {
            Vector3 initialPosition = CalculateTargetPosition();
            transform.position = initialPosition;
        }
    }

    void Update()
    {
        if (!m_followTarget || m_target == null || cam == null) return;

        UpdateCameraPosition();
    }

    /// <summary>
    /// カメラ位置の更新
    /// </summary>
    private void UpdateCameraPosition()
    {
        Vector3 targetPosition = CalculateTargetPosition();

       
        // スムーズ移動
        float smoothTime = 1.0f / m_smoothSpeed;
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

        // カーブを適用
        float t = Vector3.Distance(transform.position, targetPosition) / 10.0f; // 正規化
        t = Mathf.Clamp01(t);
        float curveValue = m_smoothCurve.Evaluate(t);
        smoothedPosition = Vector3.Lerp(transform.position, targetPosition, curveValue * Time.deltaTime * m_smoothSpeed);

        transform.position = smoothedPosition;
        
    }

    /// <summary>
    /// 目標位置の計算
    /// </summary>
    private Vector3 CalculateTargetPosition()
    {
        Vector3 targetPos = m_target.position;

        // オフセットを適用
        Vector3 finalPosition = targetPos + m_offset;

        // 移動範囲制限（カメラの描画範囲を考慮）
        if (m_useBounds && cam != null)
        {
            // カメラの描画範囲を計算
            float cameraHeight = cam.orthographicSize;
            float cameraWidth = cameraHeight * cam.aspect;

            // カメラの描画範囲が境界内に収まるように制限
            float minX = m_cameraBounds.min.x + cameraWidth;
            float maxX = m_cameraBounds.max.x - cameraWidth;
            float minY = m_cameraBounds.min.y + cameraHeight;
            float maxY = m_cameraBounds.max.y - cameraHeight;

            // 境界が小さすぎる場合は中央に固定
            if (minX >= maxX)
            {
                finalPosition.x = m_cameraBounds.center.x;
            }
            else
            {
                finalPosition.x = Mathf.Clamp(finalPosition.x, minX, maxX);
            }

            if (minY >= maxY)
            {
                finalPosition.y = m_cameraBounds.center.y;
            }
            else
            {
                finalPosition.y = Mathf.Clamp(finalPosition.y, minY, maxY);
            }
        }

        // Z座標は固定
        finalPosition.z = m_offset.z;

        return finalPosition;
    }

    /// <summary>
    /// カメラを指定位置に即座に移動
    /// </summary>
    public void SetPosition(Vector3 position)
    {
        transform.position = new Vector3(position.x, position.y, m_offset.z);
    }

    /// <summary>
    /// カメラを指定位置にスムーズ移動
    /// </summary>
    public void MoveToPosition(Vector3 position, float duration = 1.0f)
    {
        StartCoroutine(MoveToPositionCoroutine(position, duration));
    }

    private System.Collections.IEnumerator MoveToPositionCoroutine(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position;
        targetPosition.z = m_offset.z;

        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            t = m_smoothCurve.Evaluate(t);

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        transform.position = targetPosition;
    }

    /// <summary>
    /// カメラの境界を設定
    /// </summary>
    public void SetBounds(Bounds bounds)
    {
        m_cameraBounds = bounds;
        m_useBounds = true;
    }

    /// <summary>
    /// 境界の有効/無効を切り替え
    /// </summary>
    public void SetBoundsEnabled(bool enabled)
    {
        m_useBounds = enabled;
    }

    // デバッグ用のGizmo描画
    void OnDrawGizmosSelected()
    {
        // 移動範囲の描画
        if (m_useBounds)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(m_cameraBounds.center, m_cameraBounds.size);
        }
    }
}