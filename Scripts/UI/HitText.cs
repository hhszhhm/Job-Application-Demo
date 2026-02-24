using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class HitText : MonoBehaviour
{
    [Header("Animation Settings")]
    public float scaleDuration = 0.3f;
    public float moveDuration = 1.5f;
    public Vector2 startScale = new Vector2(2f, 2f);
    public Vector2 endScale = new Vector2(0.8f, 0.8f);
    public float archHeight = 100f;
    public float randomOffset = 20f;

    TextMeshProUGUI textMesh;
    RectTransform rectTransform;
    Vector2 startPosition;
    Sequence animationSequence;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        textMesh=GetComponent<TextMeshProUGUI>();
    }
    public void Init(in Vector2 pos, List<float> damages,List<HitType> hitTypes)
    {
        startPosition = pos;
        textMesh.alpha = 1f;
        SetTextAndColor(damages, hitTypes);
        StartAnimation();
    }
    void SetTextAndColor(List<float> damages, List<HitType> hitTypes)
    {
        textMesh.text = "";
        for (int i = 0; i < damages.Count; i++)
        {
            switch (hitTypes[i])
            {
                case HitType.Normal:
                    textMesh.text += $"<sprite name=atk><color=white>{(int)damages[i]}</color>\n";
                    break;
                case HitType.Critical:
                    textMesh.text += $"<sprite name=critical><color=yellow>{(int)damages[i]}</color>\n";
                    break;
                case HitType.Burning:
                    textMesh.text += $"<sprite name=specialDamage><color=red>{(int)damages[i]}</color>\n";
                    break;
                case HitType.Pierce:
                    textMesh.text += $"<sprite name=pierceDamage><color=white>{(int)damages[i]}</color>\n";
                    break;
                case HitType.PierceCritical:
                    textMesh.text += $"<sprite name=pierceDamage><color=yellow>{(int)damages[i]}</color>\n";
                    break;
                case HitType.Ice:
                    textMesh.text += $"<sprite name=specialDamage><color=blue>{(int)damages[i]}</color>\n";
                    break;
                case HitType.Hp:
                    textMesh.text += $"<sprite name=hp><color=#FF00FF>{(int)damages[i]}</color>\n";
                    break;
                case HitType.MoveSpeed:
                    textMesh.text += $"<sprite name=moveSpeed><color=#00FFFF>{(int)damages[i]}</color>\n";
                    break;
                case HitType.Def:
                    textMesh.text += $"<sprite name=def><color=#00FFFF>{(int)damages[i]}</color>\n";
                    break;
            }
        }
    }
    void StartAnimation()
    {
        Vector2 randomOffsetVec = new Vector2(Random.Range(randomOffset, 2*randomOffset), 0);
        Vector2 endPosition = startPosition + new Vector2(0, archHeight) + randomOffsetVec;
        animationSequence = DOTween.Sequence();

        rectTransform.localScale=startScale;
        //放大
        animationSequence.Append(rectTransform.DOScale(Vector3.one, scaleDuration).SetEase(Ease.OutBack));
        //缩小
        animationSequence.Append(rectTransform.DOScale(endScale, scaleDuration*0.5f).SetEase(Ease.InQuad));
        //轨迹
        animationSequence.Join(rectTransform.DOAnchorPos(endPosition,moveDuration).SetEase(Ease.OutQuad));
        //淡出
        animationSequence.Join(textMesh.DOFade(0, moveDuration * 0.2f).SetDelay(moveDuration * 0.5f).SetEase(Ease.InQuad));

        animationSequence.OnComplete(() =>
        {
            PoolMgr.Instance.PushObj("UI/Panel/Text_Hit",gameObject);
        });

        animationSequence.SetUpdate(true);
    }
}
