using UnityEngine;
using DG.Tweening;

/// <summary>
/// [LESSON 03] Sequence - 여러 트윈을 순서대로/동시에 실행
/// Sequence는 애니메이션을 "연출"할 때 핵심입니다.
/// </summary>
public class Lesson03_Sequence : MonoBehaviour
{
    [Header("예제 선택")]
    public SequenceExample example = SequenceExample.AppendChain;

    public enum SequenceExample
    {
        AppendChain,   // 순서대로 실행
        JoinParallel,  // 동시에 실행
        InsertAt,      // 특정 시간에 삽입
        Combined       // 실전 조합 예제
    }

    void Start()
    {
        switch (example)
        {
            case SequenceExample.AppendChain:  PlayAppend();   break;
            case SequenceExample.JoinParallel: PlayJoin();     break;
            case SequenceExample.InsertAt:     PlayInsert();   break;
            case SequenceExample.Combined:     PlayCombined(); break;
        }
    }

    // ──────────────────────────────────────────────
    // 1. Append : 순서대로 (이전 트윈 끝나고 다음 시작)
    // ──────────────────────────────────────────────
    void PlayAppend()
    {
        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOMove(Vector3.right * 3f, 0.8f));   // 1st: 오른쪽 이동
        seq.Append(transform.DOScale(2f, 0.5f));                   // 2nd: 크기 2배
        seq.Append(transform.DORotate(new Vector3(0, 180f, 0), 0.6f)); // 3rd: Y축 회전
        seq.Append(transform.DOMove(Vector3.zero, 0.8f));          // 4th: 원점으로

        // AppendInterval: 딜레이 추가
        // seq.AppendInterval(0.3f);
    }

    // ──────────────────────────────────────────────
    // 2. Join : 이전 Append와 동시에 실행
    // ──────────────────────────────────────────────
    void PlayJoin()
    {
        Sequence seq = DOTween.Sequence();

        // 이동하면서 동시에 크기도 변함
        seq.Append(transform.DOMove(Vector3.right * 3f, 1f));
        seq.Join(transform.DOScale(2f, 1f));    // ← 이동과 동시에 실행됨
        seq.Join(transform.DORotate(new Vector3(0, 360f, 0), 1f, RotateMode.FastBeyond360));
    }

    // ──────────────────────────────────────────────
    // 3. Insert : 특정 시각(초)에 트윈 삽입
    // ──────────────────────────────────────────────
    void PlayInsert()
    {
        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOMove(Vector3.right * 3f, 2f)); // 0초~2초: 이동
        seq.Insert(1f, transform.DOScale(2f, 0.5f));          // 1초에 크기 변화 시작
        // → 이동 도중 1초 시점에 크기 변화가 끼어듦
    }

    // ──────────────────────────────────────────────
    // 4. 실전 조합: 버튼 클릭 효과처럼
    // ──────────────────────────────────────────────
    void PlayCombined()
    {
        Sequence seq = DOTween.Sequence();

        // 눌리는 느낌 (작아졌다가 커짐)
        seq.Append(transform.DOScale(0.8f, 0.1f).SetEase(Ease.OutQuad));
        seq.Append(transform.DOScale(1.2f, 0.15f).SetEase(Ease.OutBack));
        seq.Append(transform.DOScale(1f, 0.1f).SetEase(Ease.OutQuad));

        // 콜백: 시퀀스 완료 후 호출
        seq.OnComplete(() => Debug.Log("Sequence 완료!"));
    }
}
