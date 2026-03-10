using UnityEngine;
using DG.Tweening;

/// <summary>
/// [LESSON 02] Ease (이징) - 트윈의 속도 곡선
/// Ease는 애니메이션의 "느낌"을 결정합니다.
/// Inspector에서 easeType을 바꿔가며 차이를 느껴보세요!
/// </summary>
public class Lesson02_Ease : MonoBehaviour
{
    [Header("이징 종류 선택")]
    public Ease easeType = Ease.Linear;

    [Header("설정")]
    public float moveDistance = 4f;
    public float duration = 1.5f;
    public bool loop = true; // 반복 여부

    private Vector3 _startPos;

    void Start()
    {
        _startPos = transform.position;

        Tween t = transform
            .DOMove(_startPos + Vector3.right * moveDistance, duration)
            .SetEase(easeType); // ← 이게 핵심!

        if (loop)
        {
            // LoopType.Yoyo = 왔다갔다 반복
            // LoopType.Restart = 처음부터 다시
            t.SetLoops(-1, LoopType.Yoyo); // -1 = 무한 반복
        }
    }

    // ──────────────────────────────────────────────
    // 주요 Ease 종류 치트시트
    // ──────────────────────────────────────────────
    // [균일]
    //   Linear        : 일정한 속도 (로봇 같음)
    //
    // [In = 느리게 시작 → 빠르게 끝]
    //   EaseInQuad    : 약하게
    //   EaseInCubic   : 중간
    //   EaseInExpo    : 강하게 (확 튀어나감)
    //
    // [Out = 빠르게 시작 → 느리게 끝]
    //   EaseOutQuad   : 부드럽게 멈춤 (UI에 자주 사용)
    //   EaseOutBounce : 통통 튀는 느낌 (귀여움)
    //   EaseOutElastic: 탄성 있게 늘어났다가 제자리
    //
    // [InOut = 느리게 시작 → 빠르게 → 느리게 끝]
    //   EaseInOutSine : 자연스럽고 부드러움
    //   EaseInOutBack : 살짝 뒤로 갔다가 목표로 이동
}
