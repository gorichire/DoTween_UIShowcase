using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// DOTween 기초 쇼케이스
/// TestObject에 이 스크립트를 붙이면 자동으로 데모 큐브 + 버튼 UI가 생성됩니다.
/// </summary>
public class DOTweenBasicShowcase : MonoBehaviour
{
    // ── 데모 오브젝트 ──────────────────────────────
    private Transform   _demo;
    private Renderer    _demoRenderer;
    private Vector3     _originPos;
    private Vector3     _originScale;
    private Quaternion  _originRot;

    // ── 현재 실행 중인 트윈 ───────────────────────
    private Tween _active;

    // ── 버튼 색 ───────────────────────────────────
    private static readonly Color BtnNormal      = new Color(0.15f, 0.15f, 0.20f);
    private static readonly Color BtnHighlight   = new Color(0.25f, 0.45f, 0.85f);
    private static readonly Color BtnPressed     = new Color(0.10f, 0.28f, 0.65f);
    private static readonly Color BtnActive      = new Color(0.15f, 0.65f, 0.40f);

    // ── 버튼 레퍼런스 (활성 표시용) ──────────────
    private Button _lastActiveBtn;

    // =============================================================
    void Awake()
    {
        DOTween.Init();
        CreateDemoObject();
        CreateUI();
    }

    // =============================================================
    // 1. 애니메이션 대상 큐브 생성
    // =============================================================
    void CreateDemoObject()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "DemoCube";
        go.transform.position = new Vector3(2f, 0f, 0f); // 화면 중앙 오른쪽

        _demoRenderer = go.GetComponent<Renderer>();

        // URP 대응 Material
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        _demoRenderer.material = new Material(shader);
        _demoRenderer.material.color = new Color(0.25f, 0.60f, 1.00f);

        _demo        = go.transform;
        _originPos   = _demo.position;
        _originScale = _demo.localScale;
        _originRot   = _demo.rotation;
    }

    // =============================================================
    // 2. Canvas + 버튼 UI 생성
    // =============================================================
    void CreateUI()
    {
        // ── Canvas ──
        GameObject canvasGO = new GameObject("ShowcaseCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight  = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        // ── EventSystem ──
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGO.AddComponent<StandaloneInputModule>();
#endif
        }

        // ── 타이틀 ──
        CreateLabel(canvasGO.transform, "DOTween Basic Showcase",
            new Vector2(200, -40), new Vector2(380, 50), 22, Color.white);

        // ── 버튼 목록 ──
        var btns = new (string label, System.Action action)[]
        {
            ("Move",         PlayMove),
            ("Scale",        PlayScale),
            ("Rotate",       PlayRotate),
            ("Bounce",       PlayBounce),
            ("Punch Scale",  PlayPunch),
            ("Shake",        PlayShake),
            ("Sequence",     PlaySequence),
            ("Color Flash",  PlayColorFlash),
            ("↺  Reset",     PlayReset),
        };

        float btnW   = 200f;
        float btnH   = 60f;
        float gap    = 12f;
        float startY = -100f;
        float startX = 110f;

        for (int i = 0; i < btns.Length; i++)
        {
            float y = startY - i * (btnH + gap);
            CreateButton(canvasGO.transform, btns[i].label, btns[i].action,
                new Vector2(startX, y), new Vector2(btnW, btnH));
        }
    }

    // =============================================================
    // 버튼 생성 헬퍼
    // =============================================================
    void CreateButton(Transform parent, string label, System.Action onClick,
                      Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject("Btn_" + label);
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin      = new Vector2(0f, 1f);
        rect.anchorMax      = new Vector2(0f, 1f);
        rect.pivot          = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta      = size;

        Image img = go.AddComponent<Image>();
        img.color = BtnNormal;

        Button btn = go.AddComponent<Button>();
        ColorBlock cb  = btn.colors;
        cb.normalColor      = BtnNormal;
        cb.highlightedColor = BtnHighlight;
        cb.pressedColor     = BtnPressed;
        cb.selectedColor    = BtnNormal;
        cb.fadeDuration     = 0.08f;
        btn.colors = cb;

        // 클릭 이벤트
        btn.onClick.AddListener(() =>
        {
            // 이전 활성 버튼 색 원래대로
            if (_lastActiveBtn != null)
            {
                ColorBlock old = _lastActiveBtn.colors;
                old.normalColor = BtnNormal;
                _lastActiveBtn.colors = old;
            }
            // 현재 버튼 활성 표시
            ColorBlock nc = btn.colors;
            nc.normalColor = BtnActive;
            btn.colors = nc;
            _lastActiveBtn = btn;

            // 버튼 자체에 작은 punch 효과
            btn.transform.DOPunchScale(Vector3.one * 0.08f, 0.25f, 5, 0.5f);

            onClick.Invoke();
        });

        // 텍스트
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(go.transform, false);

        RectTransform tr = textGO.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = tr.offsetMax = Vector2.zero;

        Text txt = textGO.AddComponent<Text>();
        txt.text      = label;
        txt.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize  = 20;
        txt.color     = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontStyle = FontStyle.Bold;
    }

    // =============================================================
    // 타이틀 라벨 헬퍼
    // =============================================================
    void CreateLabel(Transform parent, string text, Vector2 pos, Vector2 size,
                     int fontSize, Color color)
    {
        GameObject go = new GameObject("Label");
        go.transform.SetParent(parent, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin        = new Vector2(0f, 1f);
        rect.anchorMax        = new Vector2(0f, 1f);
        rect.pivot            = new Vector2(0f, 1f);
        rect.anchoredPosition = pos;
        rect.sizeDelta        = size;

        Text txt = go.AddComponent<Text>();
        txt.text      = text;
        txt.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize  = fontSize;
        txt.color     = color;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.fontStyle = FontStyle.Bold;
    }

    // =============================================================
    // 3. 애니메이션 함수들
    // =============================================================
    void KillActive()
    {
        _active?.Kill();
        // 큐브 색 원래대로
        _demoRenderer.material.color = new Color(0.25f, 0.60f, 1.00f);
    }

    // ── 이동 ──────────────────────────────────────
    void PlayMove()
    {
        KillActive();
        _demo.position = _originPos;

        _active = _demo
            .DOMove(_originPos + Vector3.right * 3f, 0.8f)
            .SetEase(Ease.OutCubic)
            .SetLoops(2, LoopType.Yoyo);
    }

    // ── 크기 ──────────────────────────────────────
    void PlayScale()
    {
        KillActive();
        _demo.position   = _originPos;
        _demo.localScale = _originScale;

        _active = _demo
            .DOScale(2.2f, 0.5f)
            .SetEase(Ease.OutBack)
            .SetLoops(2, LoopType.Yoyo);
    }

    // ── 회전 ──────────────────────────────────────
    void PlayRotate()
    {
        KillActive();
        _demo.position = _originPos;
        _demo.rotation = _originRot;

        _active = _demo
            .DORotate(new Vector3(0f, 360f, 0f), 1f, RotateMode.FastBeyond360)
            .SetEase(Ease.InOutSine)
            .SetLoops(2, LoopType.Restart);
    }

    // ── 바운스 ────────────────────────────────────
    void PlayBounce()
    {
        KillActive();
        _demo.position = _originPos;

        _active = _demo
            .DOMove(_originPos + Vector3.up * 3f, 1.2f)
            .SetEase(Ease.OutBounce)
            .SetLoops(2, LoopType.Yoyo);
    }

    // ── 펀치 스케일 (버튼 클릭 느낌) ─────────────
    void PlayPunch()
    {
        KillActive();
        _demo.localScale = _originScale;

        // DOPunchScale(강도, 시간, 진동수, 탄성)
        _active = _demo.DOPunchScale(Vector3.one * 0.6f, 0.6f, 8, 0.5f);
    }

    // ── 쉐이크 (피격 느낌) ────────────────────────
    void PlayShake()
    {
        KillActive();
        _demo.position = _originPos;

        // DOShakePosition(시간, 강도, 진동수, 랜덤성)
        _active = _demo.DOShakePosition(0.8f, 0.6f, 15, 90f);
    }

    // ── 시퀀스 ────────────────────────────────────
    void PlaySequence()
    {
        KillActive();
        _demo.position   = _originPos;
        _demo.localScale = _originScale;
        _demo.rotation   = _originRot;

        Sequence seq = DOTween.Sequence();

        // 1) 오른쪽 이동 + 동시에 크기 업
        seq.Append(_demo.DOMove(_originPos + Vector3.right * 2.5f, 0.4f).SetEase(Ease.OutQuad));
        seq.Join(_demo.DOScale(1.8f, 0.4f).SetEase(Ease.OutBack));

        // 2) 위로 이동 + 회전
        seq.Append(_demo.DOMove(_originPos + new Vector3(2.5f, 2.5f, 0f), 0.35f));
        seq.Join(_demo.DORotate(new Vector3(0f, 180f, 0f), 0.35f));

        // 3) 다시 원점으로 (튀면서)
        seq.Append(_demo.DOMove(_originPos, 0.5f).SetEase(Ease.InBounce));
        seq.Join(_demo.DOScale(_originScale, 0.4f).SetEase(Ease.OutQuad));
        seq.Join(_demo.DORotateQuaternion(_originRot, 0.4f));

        seq.OnComplete(() => Debug.Log("Sequence 완료!"));
        _active = seq;
    }

    // ── 색상 플래시 ───────────────────────────────
    void PlayColorFlash()
    {
        KillActive();
        _demo.position   = _originPos;
        _demo.localScale = _originScale;

        Color origin = new Color(0.25f, 0.60f, 1.00f);
        Color flash  = Color.yellow;

        // DOColor: Renderer의 material 색상 트윈
        _active = _demoRenderer.material
            .DOColor(flash, 0.3f)
            .SetLoops(6, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .OnKill(() => _demoRenderer.material.color = origin);
    }

    // ── 리셋 ──────────────────────────────────────
    void PlayReset()
    {
        KillActive();

        Sequence seq = DOTween.Sequence();
        seq.Append(_demo.DOMove(_originPos, 0.4f).SetEase(Ease.OutQuad));
        seq.Join(_demo.DOScale(_originScale, 0.4f).SetEase(Ease.OutQuad));
        seq.Join(_demo.DORotateQuaternion(_originRot, 0.4f).SetEase(Ease.OutQuad));
        _active = seq;
    }

    // =============================================================
    void OnDestroy()
    {
        _active?.Kill();
        DOTween.Kill(_demo);
    }
}
