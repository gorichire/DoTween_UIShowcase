using UnityEngine;
using DG.Tweening; // DOTween 네임스페이스

/// <summary>
/// [LESSON 01] DOTween 기초
/// - DOMove / DOScale / DORotate / DOFade
/// - TestObject에 이 스크립트를 붙이고 Play해보세요!
/// </summary>
public class Lesson01_Basics : MonoBehaviour
{
    [Header("어떤 트윈을 실행할지 선택")]
    public TweenType tweenType = TweenType.Move;

    [Header("공통 설정")]
    public float duration = 1f;  // 트윈 재생 시간(초)

    public enum TweenType { Move, Scale, Rotate, Fade }

    void Start()
    {
        // DOTween.Init()은 보통 자동으로 호출되지만,
        // 명시적으로 초기화하면 설정 커스터마이징 가능
        DOTween.Init();

        switch (tweenType)
        {
            case TweenType.Move:   PlayMove();   break;
            case TweenType.Scale:  PlayScale();  break;
            case TweenType.Rotate: PlayRotate(); break;
            case TweenType.Fade:   PlayFade();   break;
        }
    }

    // ──────────────────────────────────────────────
    // 1. DOMove : 목표 위치까지 이동
    // ──────────────────────────────────────────────
    void PlayMove()
    {
        // transform.DOMove(목표위치, 걸리는시간)
        transform.DOMove(new Vector3(3f, 2f, 0f), duration);

        // 💡 현재 위치에서 상대적으로 이동하고 싶다면?
        // transform.DOLocalMove(new Vector3(3f, 0f, 0f), duration);  // 로컬 좌표
        // transform.DOMoveX(5f, duration);                            // X축만
    }

    // ──────────────────────────────────────────────
    // 2. DOScale : 크기 변화
    // ──────────────────────────────────────────────
    void PlayScale()
    {
        // transform.DOScale(목표크기, 걸리는시간)
        transform.DOScale(new Vector3(2f, 2f, 2f), duration);

        // 💡 균일하게 변경하고 싶다면?
        // transform.DOScale(3f, duration);  // float 하나로 XYZ 동시 적용
    }

    // ──────────────────────────────────────────────
    // 3. DORotate : 회전
    // ──────────────────────────────────────────────
    void PlayRotate()
    {
        // transform.DORotate(목표각도(오일러), 걸리는시간)
        transform.DORotate(new Vector3(0f, 180f, 0f), duration);

        // 💡 360도 이상 계속 회전하려면 RotateMode.FastBeyond360 사용
        // transform.DORotate(new Vector3(0f, 720f, 0f), duration, RotateMode.FastBeyond360);
    }

    // ──────────────────────────────────────────────
    // 4. DOFade : 투명도 변화 (SpriteRenderer 기준)
    // ──────────────────────────────────────────────
    void PlayFade()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Debug.LogWarning("SpriteRenderer가 없습니다! TestObject에 SpriteRenderer를 추가하세요.");
            return;
        }

        // spriteRenderer.DOFade(목표알파, 걸리는시간)
        sr.DOFade(0f, duration); // 완전히 투명하게

        // 💡 UI Image라면?
        // GetComponent<Image>().DOFade(0f, duration);
    }
}
