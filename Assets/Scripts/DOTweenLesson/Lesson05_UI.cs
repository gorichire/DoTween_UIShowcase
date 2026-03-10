using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// [LESSON 05] UI 전용 트윈 (RectTransform / Image / Text)
/// Canvas 하위의 UI 오브젝트에 이 스크립트를 붙이세요.
/// </summary>
public class Lesson05_UI : MonoBehaviour
{
    [Header("UI 컴포넌트 연결")]
    public RectTransform rectTransform; // 자신의 RectTransform
    public Image image;
    public Text text; // 또는 TMPro.TextMeshProUGUI

    [Header("예제 선택")]
    public UIExample example = UIExample.SlideIn;

    public enum UIExample
    {
        SlideIn,       // 화면 밖에서 슬라이드 인
        PopupAppear,   // 팝업 등장 (Scale + Fade)
        ColorChange,   // 색상 변화
        TextCount      // 숫자 카운팅
    }

    void Start()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();
        if (image == null)
            image = GetComponent<Image>();

        switch (example)
        {
            case UIExample.SlideIn:      PlaySlideIn();    break;
            case UIExample.PopupAppear:  PlayPopup();      break;
            case UIExample.ColorChange:  PlayColorChange();break;
            case UIExample.TextCount:    PlayTextCount();  break;
        }
    }

    // ──────────────────────────────────────────────
    // 1. 화면 밖에서 슬라이드 인
    // ──────────────────────────────────────────────
    void PlaySlideIn()
    {
        // anchoredPosition = UI의 RectTransform 위치 (px 단위)
        Vector2 startPos = new Vector2(-800f, 0f); // 왼쪽 화면 밖
        Vector2 endPos   = Vector2.zero;

        rectTransform.anchoredPosition = startPos;
        rectTransform
            .DOAnchorPos(endPos, 0.6f)
            .SetEase(Ease.OutBack); // 살짝 튀는 느낌
    }

    // ──────────────────────────────────────────────
    // 2. 팝업 등장 (크기 + 투명도 동시)
    // ──────────────────────────────────────────────
    void PlayPopup()
    {
        // 초기 상태
        transform.localScale = Vector3.zero;
        if (image != null) image.color = new Color(1, 1, 1, 0);

        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));  // 크기 등장
        seq.Join(image?.DOFade(1f, 0.3f));                               // 동시에 페이드 인
    }

    // ──────────────────────────────────────────────
    // 3. 색상 변화
    // ──────────────────────────────────────────────
    void PlayColorChange()
    {
        if (image == null) return;

        // DOColor: 현재 색에서 목표 색으로
        image.DOColor(Color.red, 0.5f)
             .SetLoops(-1, LoopType.Yoyo) // 빨강↔원래색 무한 반복
             .SetEase(Ease.InOutSine);
    }

    // ──────────────────────────────────────────────
    // 4. 숫자 카운팅 애니메이션 (점수판 등에 유용)
    // ──────────────────────────────────────────────
    void PlayTextCount()
    {
        if (text == null) return;

        float currentValue = 0f;
        float targetValue  = 9999f;

        // DOTween.To : 임의의 float 값을 트위닝
        DOTween.To(
            getter: () => currentValue,
            setter: v =>
            {
                currentValue = v;
                text.text = Mathf.RoundToInt(v).ToString("N0"); // "9,999" 형식
            },
            endValue: targetValue,
            duration: 2f
        ).SetEase(Ease.OutExpo);
    }

    // ──────────────────────────────────────────────
    // 추가로 알아두면 좋은 UI 전용 메서드
    // ──────────────────────────────────────────────
    // rectTransform.DOSizeDelta(new Vector2(300, 100), 0.5f); // 크기 변경
    // rectTransform.DOPunchAnchorPos(new Vector2(10,0), 0.3f, 10); // 진동 효과
    // rectTransform.DOShakeAnchorPos(0.5f, 20f); // 흔들기 효과
}
