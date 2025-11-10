using UnityEngine;
using DG.Tweening;
using static UnityEngine.Rendering.DebugUI;

public class FuzzyGlowController : MonoBehaviour
{
    [SerializeField] private Material targetMaterial;  // 対象のマテリアル
    [SerializeField] private float minGlow = 0.5f;     // 最小GlowPower
    [SerializeField] private float maxGlow = 3.0f;     // 最大GlowPower
    [SerializeField] private float duration = 1.5f;    // 変化にかける時間（片道）
    [SerializeField] private bool playOnStart = true;  // 自動で開始するか

    private Tween glowTween;

    private void Start()
    {
        if (playOnStart && targetMaterial != null)
        {
            targetMaterial.SetFloat("_GlowPower", minGlow);
            StartGlowLoop();
        }
    }

    public void StartGlowLoop()
    {
        // DOTweenでGlowPowerを繰り返しアニメーション
        glowTween = DOTween.To(
            () => targetMaterial.GetFloat("_GlowPower"),
            value => targetMaterial.SetFloat("_GlowPower", value),
            maxGlow,
            duration
        )
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo); // 無限に往復
    }

    public void StopGlow()
    {
        if (glowTween != null && glowTween.IsActive())
        {
            glowTween.Kill();
        }
    }

    private void OnDestroy()
    {
        StopGlow();
    }
}
