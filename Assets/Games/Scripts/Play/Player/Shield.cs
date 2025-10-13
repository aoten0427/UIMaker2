using DG.Tweening;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public class Shield : MonoBehaviour
{
    [SerializeField] float m_openTime = 0.3f;
    [SerializeField] float m_closeTime = 0.2f;
    bool m_isDeployment =false;
    [SerializeField]float m_rotateSpeed = 100.0f;

    public event Action<DamageBox> OnHitDamageBox;

    private void Update()
    {
        if(m_isDeployment)
        {
            transform.Rotate(0, 0, m_rotateSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Damage"))
        {
            DamageBox damageBox = collision.GetComponent<DamageBox>();
            if (damageBox == null) return;

            OnHitDamageBox?.Invoke(damageBox);
        }
    }

    public void Deployment(float deploymentTime = 1.0f)
    {
        m_isDeployment = true;
        transform.localScale = Vector3.zero;
        transform.DOScale(Vector3.one,m_openTime).SetEase(Ease.OutExpo);
        StartCoroutine(Close(deploymentTime));
    }

    IEnumerator Close(float deploymentTime)
    {
        yield return new WaitForSeconds(deploymentTime);

        m_isDeployment = false;
        transform.DOScale(Vector3.zero, m_closeTime).SetEase(Ease.InExpo);
    }
}
