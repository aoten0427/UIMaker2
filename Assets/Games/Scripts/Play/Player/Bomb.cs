using UnityEngine;
using DG.Tweening;

public class Bomb : MonoBehaviour
{
    [SerializeField] float m_ignitionTime = 3f;

    [Header("点滅設定")]
    [SerializeField] float m_initialBlinkInterval = 0.5f;
    [SerializeField] float m_finalBlinkInterval = 0.05f;

    Tween m_ignitionTween;
    Tween m_blinkTween;
    bool m_isBlink;
    [SerializeField] SpriteRenderer m_blinkImage;

    float m_currentBlinkInterval = -1f;

    private void Start()
    {
        if (m_blinkImage == null)
        {
            Debug.LogError("m_blinkImageが設定されていません！");
            return;
        }

        IgnitionStart();
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.B))
        {
            IgnitionStart();
        }
    }

    public void IgnitionStart()
    {
        if (m_ignitionTween != null && m_ignitionTween.IsActive())
        {
            Debug.Log("既に点火中です");
            return;
        }

        Debug.Log("点火開始！");
        m_isBlink = false;
        m_currentBlinkInterval = -1f;
        float progress = 0f;

        m_ignitionTween = DOTween.To(() => progress, x => progress = x, 1f, m_ignitionTime)
            .OnUpdate(() =>
            {
                float interval = Mathf.Lerp(m_initialBlinkInterval, m_finalBlinkInterval, progress);

                // 間隔が一定以上変化した時だけ更新
                if (Mathf.Abs(interval - m_currentBlinkInterval) > 0.01f)
                {
                    UpdateBlinkSpeed(interval);
                    m_currentBlinkInterval = interval;
                }
            })
            .OnStart(() =>
            {
                StartBlink(m_initialBlinkInterval);
                m_currentBlinkInterval = m_initialBlinkInterval;
            })
            .OnComplete(() =>
            {
                StopBlink();
                Explosion();
            });
    }

    void StartBlink(float interval)
    {
        StopBlink();

        // 即座に最初の点滅を実行
        BlinkChange();


        // 指定間隔で繰り返し点滅
        m_blinkTween = DOVirtual.DelayedCall(interval, () =>
        {
            BlinkChange();
        })
        .SetLoops(-1, LoopType.Restart)
        .SetEase(Ease.Linear);
    }

    void UpdateBlinkSpeed(float interval)
    {
        m_blinkTween?.Kill();
        StartBlink(interval);
    }

    void BlinkChange()
    {
        m_isBlink = !m_isBlink;
        m_blinkImage.color = m_isBlink ? Color.red : Color.white;
    }

    void StopBlink()
    {
        m_blinkTween?.Kill();
        m_isBlink = false;
        m_blinkImage.color = Color.white;
    }

    void Explosion()
    {
        Debug.Log("💥 爆発！");
        Destroy(gameObject);
    }
}