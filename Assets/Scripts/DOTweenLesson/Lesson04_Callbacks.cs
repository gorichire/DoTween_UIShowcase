using UnityEngine;
using DG.Tweening;

/// <summary>
/// [LESSON 04] Callbacks & 제어
/// - OnComplete, OnStart, OnUpdate, OnKill
/// - Play / Pause / Kill / Restart
/// </summary>
public class Lesson04_Callbacks : MonoBehaviour
{
    private Tween _currentTween;

    void Start()
    {
        _currentTween = transform
            .DOMove(Vector3.right * 4f, 2f)
            .SetEase(Ease.InOutSine)

            // ── 콜백들 ──────────────────────────────
            .OnStart(() =>
            {
                Debug.Log("[OnStart] 트윈 시작!");
            })
            .OnUpdate(() =>
            {
                // 매 프레임 호출됨 (성능 주의)
                float progress = _currentTween.ElapsedPercentage();
                Debug.Log($"[OnUpdate] 진행률: {progress * 100:F0}%");
            })
            .OnComplete(() =>
            {
                Debug.Log("[OnComplete] 트윈 완료!");
                // 완료 후 역방향으로 되돌리기 예시:
                // transform.DOMove(Vector3.zero, 2f);
            })
            .OnKill(() =>
            {
                Debug.Log("[OnKill] 트윈이 Kill됨 (완료 or 강제종료)");
            });
    }

    // ──────────────────────────────────────────────
    // 키보드로 트윈 제어 (런타임 테스트용)
    // ──────────────────────────────────────────────
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 재생 중이면 일시정지, 아니면 재생
            if (_currentTween.IsPlaying())
                _currentTween.Pause();
            else
                _currentTween.Play();

            Debug.Log($"Space 눌림 → IsPlaying: {_currentTween.IsPlaying()}");
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            _currentTween.Restart(); // 처음부터 다시 재생
            Debug.Log("R 눌림 → Restart");
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            _currentTween.Kill(); // 강제 종료 (OnKill 호출됨)
            Debug.Log("K 눌림 → Kill");
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            _currentTween.Complete(); // 즉시 완료 상태로 점프
            Debug.Log("C 눌림 → Complete");
        }
    }

    // ──────────────────────────────────────────────
    // 오브젝트 파괴 시 트윈 정리
    // ──────────────────────────────────────────────
    void OnDestroy()
    {
        // 중요! 오브젝트가 사라질 때 트윈도 Kill해야 메모리 누수 방지
        _currentTween?.Kill();

        // 또는 이 방법도 사용 가능:
        // DOTween.Kill(transform);  // 이 transform에 걸린 모든 트윈 Kill
        // DOTween.KillAll();        // 씬의 모든 트윈 Kill (씬 전환 시 유용)
    }
}
