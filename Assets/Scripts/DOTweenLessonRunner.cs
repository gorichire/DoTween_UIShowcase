using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// DOTween 레슨 통합 UI 러너
/// 빈 GameObject에 붙이면 자동으로 왼쪽 패널 + 데모 큐브가 생성됩니다.
/// </summary>
public class DOTweenLessonRunner : MonoBehaviour
{
    // ── 데모 큐브 ─────────────────────────────────────────────
    private Transform  _cube;
    private Material   _cubeMat;
    private bool       _isURP;

    private readonly Vector3    _originPos   = new Vector3(3.5f, 0f, 0f);
    private readonly Vector3    _originScale = Vector3.one;
    private readonly Quaternion _originRot   = Quaternion.identity;

    // ── UI 레퍼런스 ───────────────────────────────────────────
    private Transform  _btnContainer;
    private Button[]   _tabs       = new Button[5];
    private Image[]    _tabImgs    = new Image[5];
    private Text       _statusText;

    // Lesson05 용 UI 데모 패널
    private RectTransform _uiDemoRect;
    private Image         _uiDemoImage;
    private Text          _uiDemoText;

    // ── 상태 ─────────────────────────────────────────────────
    private int   _currentLesson = -1;
    private Tween _active;
    private float _btnY;                 // 버튼 세로 누적 위치
    private Font  _font;

    // ── 컬러 팔레트 ───────────────────────────────────────────
    static readonly Color C_PANEL     = new Color(0.09f, 0.09f, 0.13f);
    static readonly Color C_TAB_OFF   = new Color(0.14f, 0.14f, 0.20f);
    static readonly Color C_TAB_ON    = new Color(0.18f, 0.42f, 0.88f);
    static readonly Color C_BTN       = new Color(0.17f, 0.17f, 0.25f);
    static readonly Color C_BTN_RED   = new Color(0.55f, 0.18f, 0.18f);
    static readonly Color C_DIVIDER   = new Color(0.28f, 0.28f, 0.45f);
    static readonly Color C_LABEL     = new Color(0.70f, 0.83f, 1.00f);
    static readonly Color C_STATUS_BG = new Color(0.06f, 0.06f, 0.09f);
    static readonly Color C_CUBE      = new Color(0.25f, 0.60f, 1.00f);

    // =====================================================================
    void Awake()
    {
        _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        DOTween.Init();
        CreateDemoCube();
        CreateUI();
        SelectLesson(0);
    }

    // =====================================================================
    // 1. 데모 큐브 생성
    // =====================================================================
    void CreateDemoCube()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "DemoCube";
        go.transform.position = _originPos;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        _isURP = sh != null;
        if (sh == null) sh = Shader.Find("Standard");

        _cubeMat = new Material(sh);
        SetMaterialTransparent(_cubeMat);
        _cubeMat.color = C_CUBE;
        go.GetComponent<Renderer>().material = _cubeMat;
        _cube = go.transform;
    }

    void SetMaterialTransparent(Material mat)
    {
        if (_isURP)
        {
            mat.SetFloat("_Surface", 1);          // Transparent
            mat.SetFloat("_Blend", 0);             // Alpha
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
        }
        else
        {
            mat.SetFloat("_Mode", 3);              // Transparent
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }

    // =====================================================================
    // 2. UI 전체 구조 생성
    // =====================================================================
    void CreateUI()
    {
        // ── EventSystem ─────────────────────────────────────────
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        // ── Canvas ──────────────────────────────────────────────
        var canvasGO = new GameObject("LessonCanvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight  = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // ── 왼쪽 패널 (폭 260px) ────────────────────────────────
        var panelRect = CreateRect("LeftPanel", canvasGO.transform);
        SetStretchAnchors(panelRect, new Vector2(0, 0), new Vector2(0, 1));
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = new Vector2(260, 0);
        panelRect.gameObject.AddComponent<Image>().color = C_PANEL;

        // ── 타이틀 ─────────────────────────────────────────────
        var titleRect = CreateRect("Title", panelRect);
        SetStretchAnchors(titleRect, new Vector2(0, 1), new Vector2(1, 1));
        titleRect.anchoredPosition = new Vector2(0, 0);
        titleRect.sizeDelta        = new Vector2(0, 56);
        titleRect.pivot            = new Vector2(0.5f, 1f);
        var titleTxt = titleRect.gameObject.AddComponent<Text>();
        titleTxt.text      = "  DOTween Lessons";
        titleTxt.font      = _font;
        titleTxt.fontSize  = 19;
        titleTxt.color     = Color.white;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleLeft;

        // ── 탭 행 (5개) ─────────────────────────────────────────
        var tabRow = CreateRect("TabRow", panelRect);
        SetStretchAnchors(tabRow, new Vector2(0, 1), new Vector2(1, 1));
        tabRow.anchoredPosition = new Vector2(0, -56);
        tabRow.sizeDelta        = new Vector2(0, 50);
        tabRow.pivot            = new Vector2(0.5f, 1f);

        string[] tabLabels = { "01\nBasics", "02\nEase", "03\nSeq", "04\nCB", "05\nUI" };
        float tabW = 260f / 5f;

        for (int i = 0; i < 5; i++)
        {
            int idx = i;
            var tabRect = CreateRect("Tab" + i, tabRow);
            SetStretchAnchors(tabRect, new Vector2(0, 0), new Vector2(0, 1));
            tabRect.anchoredPosition = new Vector2(tabW * i, 0);
            tabRect.sizeDelta        = new Vector2(tabW, 0);
            tabRect.pivot            = new Vector2(0, 0.5f);

            _tabImgs[i] = tabRect.gameObject.AddComponent<Image>();
            _tabImgs[i].color = C_TAB_OFF;

            _tabs[i] = tabRect.gameObject.AddComponent<Button>();
            _tabs[i].targetGraphic = _tabImgs[i];
            _tabs[i].onClick.AddListener(() => SelectLesson(idx));

            var lbl = CreateRect("Lbl", tabRect);
            lbl.anchorMin = Vector2.zero;
            lbl.anchorMax = Vector2.one;
            lbl.offsetMin = lbl.offsetMax = Vector2.zero;
            var t = lbl.gameObject.AddComponent<Text>();
            t.text      = tabLabels[i];
            t.font      = _font;
            t.fontSize  = 12;
            t.color     = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
            t.fontStyle = FontStyle.Bold;
        }

        // ── 구분선 ─────────────────────────────────────────────
        var div = CreateRect("Divider", panelRect);
        SetStretchAnchors(div, new Vector2(0, 1), new Vector2(1, 1));
        div.anchoredPosition = new Vector2(0, -107);
        div.sizeDelta        = new Vector2(0, 2);
        div.pivot            = new Vector2(0.5f, 1f);
        div.gameObject.AddComponent<Image>().color = C_DIVIDER;

        // ── 버튼 컨테이너 ────────────────────────────────────────
        var bcRect = CreateRect("BtnContainer", panelRect);
        SetStretchAnchors(bcRect, new Vector2(0, 0), new Vector2(1, 1));
        bcRect.offsetMin = new Vector2(0, 50);   // 아래 status bar 공간
        bcRect.offsetMax = new Vector2(0, -110); // 위 탭/타이틀 공간
        _btnContainer = bcRect;

        // ── 상태 바 (하단) ───────────────────────────────────────
        var statusRect = CreateRect("StatusBar", panelRect);
        SetStretchAnchors(statusRect, new Vector2(0, 0), new Vector2(1, 0));
        statusRect.anchoredPosition = Vector2.zero;
        statusRect.sizeDelta        = new Vector2(0, 50);
        statusRect.pivot            = new Vector2(0.5f, 0f);
        statusRect.gameObject.AddComponent<Image>().color = C_STATUS_BG;

        var statusT = CreateRect("StatusText", statusRect);
        statusT.anchorMin = Vector2.zero;
        statusT.anchorMax = Vector2.one;
        statusT.offsetMin = new Vector2(10, 0);
        statusT.offsetMax = new Vector2(-10, 0);
        _statusText = statusT.gameObject.AddComponent<Text>();
        _statusText.text      = "버튼을 눌러 애니메이션을 실행하세요.";
        _statusText.font      = _font;
        _statusText.fontSize  = 12;
        _statusText.color     = new Color(0.7f, 0.7f, 0.7f);
        _statusText.alignment = TextAnchor.MiddleLeft;

        // ── Lesson05 UI 데모 패널 ─────────────────────────────────
        CreateUIDemoPanel(canvasGO.transform);
    }

    void CreateUIDemoPanel(Transform canvasParent)
    {
        var go = new GameObject("UIDemoPanel");
        go.transform.SetParent(canvasParent, false);
        go.SetActive(false);

        _uiDemoRect = go.AddComponent<RectTransform>();
        _uiDemoRect.anchorMin        = new Vector2(0.5f, 0.5f);
        _uiDemoRect.anchorMax        = new Vector2(0.5f, 0.5f);
        _uiDemoRect.pivot            = new Vector2(0.5f, 0.5f);
        _uiDemoRect.anchoredPosition = new Vector2(200f, 0f);
        _uiDemoRect.sizeDelta        = new Vector2(320f, 180f);

        _uiDemoImage = go.AddComponent<Image>();
        _uiDemoImage.color = C_CUBE;

        var textGO = new GameObject("DemoText");
        textGO.transform.SetParent(go.transform, false);
        var tr = textGO.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = tr.offsetMax = Vector2.zero;

        _uiDemoText = textGO.AddComponent<Text>();
        _uiDemoText.text      = "UI Demo";
        _uiDemoText.font      = _font;
        _uiDemoText.fontSize  = 36;
        _uiDemoText.color     = Color.white;
        _uiDemoText.alignment = TextAnchor.MiddleCenter;
        _uiDemoText.fontStyle = FontStyle.Bold;
    }

    // =====================================================================
    // 3. 탭 선택
    // =====================================================================
    void SelectLesson(int lesson)
    {
        _currentLesson = lesson;
        KillActive();

        // 탭 색 업데이트
        for (int i = 0; i < _tabs.Length; i++)
            _tabImgs[i].color = (i == lesson) ? C_TAB_ON : C_TAB_OFF;

        // 기존 버튼 제거
        foreach (Transform child in _btnContainer)
            Destroy(child.gameObject);

        // Lesson 05 : UI 데모 / 나머지 : 큐브
        bool isL05 = lesson == 4;
        _uiDemoRect.gameObject.SetActive(isL05);
        _cube.gameObject.SetActive(!isL05);

        if (!isL05) ResetCube();
        else        ResetUIPanel();

        // 레슨별 버튼 생성
        switch (lesson)
        {
            case 0: BuildLesson01(); break;
            case 1: BuildLesson02(); break;
            case 2: BuildLesson03(); break;
            case 3: BuildLesson04(); break;
            case 4: BuildLesson05(); break;
        }
    }

    // =====================================================================
    // 4. 레슨별 버튼 정의
    // =====================================================================
    void BuildLesson01()
    {
        _btnY = -14f;
        SectionLabel("Lesson 01 · Basics");
        DemoBtn("DOMove",   L01_Move);
        DemoBtn("DOScale",  L01_Scale);
        DemoBtn("DORotate", L01_Rotate);
        DemoBtn("DOFade",   L01_Fade);
        DemoBtn("↺  Reset", ResetCube, C_BTN_RED);
    }

    void BuildLesson02()
    {
        _btnY = -14f;
        SectionLabel("Lesson 02 · Ease");
        DemoBtn("Linear",           () => L02_Ease(Ease.Linear));
        DemoBtn("OutQuad",          () => L02_Ease(Ease.OutQuad));
        DemoBtn("OutBounce",        () => L02_Ease(Ease.OutBounce));
        DemoBtn("OutElastic",       () => L02_Ease(Ease.OutElastic));
        DemoBtn("InOutBack",        () => L02_Ease(Ease.InOutBack));
        DemoBtn("InExpo",           () => L02_Ease(Ease.InExpo));
        DemoBtn("↺  Reset",         ResetCube, C_BTN_RED);
    }

    void BuildLesson03()
    {
        _btnY = -14f;
        SectionLabel("Lesson 03 · Sequence");
        DemoBtn("Append  (순서)",   L03_Append);
        DemoBtn("Join  (동시)",     L03_Join);
        DemoBtn("Insert  (삽입)",   L03_Insert);
        DemoBtn("Combined  (실전)", L03_Combined);
        DemoBtn("↺  Reset",        ResetCube, C_BTN_RED);
    }

    void BuildLesson04()
    {
        _btnY = -14f;
        SectionLabel("Lesson 04 · Callbacks & Control");
        DemoBtn("▶  트윈 시작",     L04_StartTween);
        DemoBtn("⏸  Play / Pause", L04_TogglePause);
        DemoBtn("↩  Restart",      L04_Restart);
        DemoBtn("⏭  Complete (즉시)", L04_Complete);
        DemoBtn("✕  Kill",         L04_Kill);
        DemoBtn("↺  Reset",        ResetCube, C_BTN_RED);
    }

    void BuildLesson05()
    {
        _btnY = -14f;
        SectionLabel("Lesson 05 · UI Tween");
        DemoBtn("SlideIn",      L05_SlideIn);
        DemoBtn("Popup",        L05_Popup);
        DemoBtn("Color Change", L05_ColorChange);
        DemoBtn("Text Count",   L05_TextCount);
        DemoBtn("↺  Reset",    () => { KillActive(); ResetUIPanel(); }, C_BTN_RED);
    }

    // =====================================================================
    // 5. 애니메이션 구현
    // =====================================================================

    // ── Lesson 01 ─────────────────────────────────────────────
    void L01_Move()
    {
        ResetAndKill();
        SetStatus("DOMove  →  목표 위치까지 이동 (OutCubic, Yoyo)");
        _active = _cube.DOMove(_originPos + Vector3.right * 3f, 0.9f)
            .SetEase(Ease.OutCubic)
            .SetLoops(2, LoopType.Yoyo);
    }

    void L01_Scale()
    {
        ResetAndKill();
        SetStatus("DOScale  →  크기 2배로 확대 (OutBack, Yoyo)");
        _active = _cube.DOScale(2f, 0.55f)
            .SetEase(Ease.OutBack)
            .SetLoops(2, LoopType.Yoyo);
    }

    void L01_Rotate()
    {
        ResetAndKill();
        SetStatus("DORotate  →  Y축 360° 회전 × 2회");
        _active = _cube.DORotate(new Vector3(0f, 360f, 0f), 1f, RotateMode.FastBeyond360)
            .SetEase(Ease.InOutSine)
            .SetLoops(2, LoopType.Restart);
    }

    void L01_Fade()
    {
        ResetAndKill();
        SetStatus("DOFade  →  투명도 0 → 1 (투명 Material 필요)");
        _cubeMat.color = C_CUBE;
        _active = _cubeMat.DOFade(0f, 1f)
            .SetLoops(2, LoopType.Yoyo)
            .OnKill(() => { var c = C_CUBE; _cubeMat.color = c; });
    }

    // ── Lesson 02 ─────────────────────────────────────────────
    void L02_Ease(Ease ease)
    {
        ResetAndKill();
        SetStatus($"SetEase( {ease} )  →  이징 차이를 비교해보세요");
        _active = _cube.DOMove(_originPos + Vector3.right * 3.5f, 1.3f)
            .SetEase(ease)
            .SetLoops(2, LoopType.Yoyo);
    }

    // ── Lesson 03 ─────────────────────────────────────────────
    void L03_Append()
    {
        ResetAndKill();
        SetStatus("Sequence.Append  →  트윈을 순서대로 연결");
        var s = DOTween.Sequence();
        s.Append(_cube.DOMove(_originPos + Vector3.right * 3f, 0.5f).SetEase(Ease.OutQuad));
        s.Append(_cube.DOScale(2f, 0.4f).SetEase(Ease.OutBack));
        s.Append(_cube.DORotate(new Vector3(0, 180f, 0), 0.5f));
        s.Append(_cube.DOMove(_originPos, 0.5f).SetEase(Ease.OutQuad));
        s.Append(_cube.DOScale(1f, 0.3f));
        s.Append(_cube.DORotateQuaternion(_originRot, 0.3f));
        _active = s;
    }

    void L03_Join()
    {
        ResetAndKill();
        SetStatus("Sequence.Join  →  이전 Append와 동시에 실행");
        var s = DOTween.Sequence();
        s.Append(_cube.DOMove(_originPos + Vector3.right * 3f, 1f));
        s.Join(_cube.DOScale(2f, 1f).SetEase(Ease.OutBack));
        s.Join(_cube.DORotate(new Vector3(0, 360f, 0), 1f, RotateMode.FastBeyond360));
        s.Append(_cube.DOMove(_originPos, 0.6f));
        s.Join(_cube.DOScale(1f, 0.6f));
        _active = s;
    }

    void L03_Insert()
    {
        ResetAndKill();
        SetStatus("Sequence.Insert  →  특정 시각(초)에 트윈 삽입");
        var s = DOTween.Sequence();
        s.Append(_cube.DOMove(_originPos + Vector3.right * 3.5f, 2.5f)); // 0~2.5초
        s.Insert(0.8f, _cube.DOScale(2f, 0.5f).SetEase(Ease.OutBack));   // 0.8초에 Scale
        s.Insert(1.5f, _cubeMat.DOColor(Color.yellow, 0.4f));             // 1.5초에 Color
        _active = s;
    }

    void L03_Combined()
    {
        ResetAndKill();
        SetStatus("Combined  →  버튼 클릭 + 점프 + 착지 연출");
        var s = DOTween.Sequence();
        // 눌리는 느낌
        s.Append(_cube.DOScale(0.75f, 0.10f).SetEase(Ease.OutQuad));
        s.Append(_cube.DOScale(1.35f, 0.15f).SetEase(Ease.OutBack));
        s.Append(_cube.DOScale(1f,    0.10f).SetEase(Ease.OutQuad));
        // 점프
        s.Append(_cube.DOMove(_originPos + new Vector3(2f, 2.5f, 0f), 0.45f).SetEase(Ease.OutQuad));
        s.Join(_cubeMat.DOColor(Color.cyan, 0.45f));
        // 착지
        s.Append(_cube.DOMove(_originPos + Vector3.right * 2f, 0.35f).SetEase(Ease.InBack));
        s.Join(_cubeMat.DOColor(C_CUBE, 0.25f));
        s.Append(_cube.DOPunchScale(Vector3.one * 0.3f, 0.35f, 6, 0.5f));
        s.OnComplete(() => SetStatus("Combined 완료!"));
        _active = s;
    }

    // ── Lesson 04 ─────────────────────────────────────────────
    void L04_StartTween()
    {
        ResetAndKill();
        SetStatus("[OnStart] 트윈 시작 → Console 로그 확인");
        _active = _cube
            .DOMove(_originPos + Vector3.right * 3.5f, 4f)
            .SetEase(Ease.InOutSine)
            .OnStart(()    => Debug.Log("[OnStart] 트윈 시작!"))
            .OnUpdate(()   => Debug.Log($"[OnUpdate] {_active?.ElapsedPercentage()*100:F0}%"))
            .OnComplete(() =>
            {
                Debug.Log("[OnComplete] 완료!");
                SetStatus("[OnComplete] 트윈 완료!");
            })
            .OnKill(()     => Debug.Log("[OnKill] Kill 됨"));
    }

    void L04_TogglePause()
    {
        if (_active == null || !_active.IsActive())
        {
            L04_StartTween();
            return;
        }
        if (_active.IsPlaying())
        {
            _active.Pause();
            SetStatus("⏸  Pause  (재개하려면 다시 클릭)");
            Debug.Log("[Pause]");
        }
        else
        {
            _active.Play();
            SetStatus("▶  Play 재개");
            Debug.Log("[Play]");
        }
    }

    void L04_Restart()
    {
        if (_active == null || !_active.IsActive())
        {
            L04_StartTween();
            return;
        }
        _active.Restart();
        SetStatus("↩  Restart  →  처음부터 다시 재생");
        Debug.Log("[Restart]");
    }

    void L04_Complete()
    {
        if (_active == null || !_active.IsActive())
        {
            Debug.Log("실행 중인 트윈 없음. 먼저 '트윈 시작'을 누르세요.");
            SetStatus("먼저 '▶ 트윈 시작'을 눌러주세요");
            return;
        }
        _active.Complete();
        SetStatus("⏭  Complete  →  즉시 완료 상태로 점프");
        Debug.Log("[Complete]");
    }

    void L04_Kill()
    {
        if (_active == null || !_active.IsActive())
        {
            Debug.Log("실행 중인 트윈 없음.");
            SetStatus("먼저 '▶ 트윈 시작'을 눌러주세요");
            return;
        }
        _active.Kill();
        SetStatus("✕  Kill  →  트윈 강제 종료 (OnKill 호출됨)");
        Debug.Log("[Kill]");
    }

    // ── Lesson 05 ─────────────────────────────────────────────
    void L05_SlideIn()
    {
        KillActive();
        ResetUIPanel();
        _uiDemoText.text = "SlideIn";
        _uiDemoRect.anchoredPosition = new Vector2(-1000f, 0f);
        SetStatus("DOAnchorPos  →  화면 밖에서 슬라이드 인 (OutBack)");
        _active = _uiDemoRect
            .DOAnchorPos(new Vector2(200f, 0f), 0.65f)
            .SetEase(Ease.OutBack);
    }

    void L05_Popup()
    {
        KillActive();
        ResetUIPanel();
        _uiDemoText.text   = "Popup!";
        _uiDemoRect.localScale = Vector3.zero;
        _uiDemoImage.color = new Color(C_CUBE.r, C_CUBE.g, C_CUBE.b, 0f);
        SetStatus("DOScale + DOFade  →  팝업 등장 연출");
        var s = DOTween.Sequence();
        s.Append(_uiDemoRect.DOScale(1f, 0.42f).SetEase(Ease.OutBack));
        s.Join(_uiDemoImage.DOFade(1f, 0.30f));
        _active = s;
    }

    void L05_ColorChange()
    {
        KillActive();
        ResetUIPanel();
        _uiDemoText.text   = "Color";
        _uiDemoImage.color = C_CUBE;
        SetStatus("DOColor  →  색상 루프 (InOutSine, Yoyo, 무한)");
        _active = _uiDemoImage
            .DOColor(new Color(1f, 0.3f, 0.3f), 0.5f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    void L05_TextCount()
    {
        KillActive();
        ResetUIPanel();
        _uiDemoImage.color = new Color(0.10f, 0.10f, 0.16f);
        _uiDemoText.text   = "0";
        SetStatus("DOTween.To  →  숫자 카운팅 (OutExpo)");
        float val = 0f;
        _active = DOTween.To(
            () => val,
            v  => { val = v; _uiDemoText.text = Mathf.RoundToInt(v).ToString("N0"); },
            9999f, 2.5f
        ).SetEase(Ease.OutExpo);
    }

    // =====================================================================
    // 6. 헬퍼
    // =====================================================================
    void KillActive()
    {
        _active?.Kill();
        _active = null;
    }

    void ResetAndKill()
    {
        KillActive();
        ResetCube();
    }

    void ResetCube()
    {
        DOTween.Kill(_cube);
        _cube.position   = _originPos;
        _cube.localScale = _originScale;
        _cube.rotation   = _originRot;
        _cubeMat.color   = C_CUBE;
        _active = null;
    }

    void ResetUIPanel()
    {
        DOTween.Kill(_uiDemoRect);
        _uiDemoRect.localScale        = Vector3.one;
        _uiDemoRect.anchoredPosition  = new Vector2(200f, 0f);
        _uiDemoImage.color            = C_CUBE;
        _uiDemoText.text              = "UI Demo";
    }

    void SetStatus(string msg)
    {
        if (_statusText != null)
            _statusText.text = msg;
    }

    // ── 버튼 생성 유틸 ────────────────────────────────────────
    void SectionLabel(string text)
    {
        const float H = 34f;
        var rect = CreateRect("Label", _btnContainer as RectTransform);
        SetTopAnchor(rect);
        rect.anchoredPosition = new Vector2(0f, _btnY);
        rect.sizeDelta        = new Vector2(-16f, H);

        var txt = rect.gameObject.AddComponent<Text>();
        txt.text      = text;
        txt.font      = _font;
        txt.fontSize  = 13;
        txt.color     = C_LABEL;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.fontStyle = FontStyle.Bold;

        _btnY -= (H + 4f);
    }

    void DemoBtn(string label, System.Action onClick, Color? color = null)
    {
        const float BTN_H = 50f;
        const float GAP   = 8f;

        Color baseCol = color ?? C_BTN;

        var go = new GameObject("Btn_" + label);
        go.transform.SetParent(_btnContainer, false);

        var rect = go.AddComponent<RectTransform>();
        SetTopAnchor(rect);
        rect.anchoredPosition = new Vector2(0f, _btnY);
        rect.sizeDelta        = new Vector2(-16f, BTN_H);

        var img = go.AddComponent<Image>();
        img.color = baseCol;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var cb = btn.colors;
        cb.normalColor      = baseCol;
        cb.highlightedColor = baseCol * 1.25f;
        cb.pressedColor     = baseCol * 0.70f;
        cb.fadeDuration     = 0.06f;
        btn.colors = cb;

        btn.onClick.AddListener(() =>
        {
            rect.DOKill();
            rect.DOPunchScale(Vector3.one * 0.07f, 0.22f, 6, 0.5f);
            onClick.Invoke();
        });

        var textGO = new GameObject("Lbl");
        textGO.transform.SetParent(go.transform, false);
        var tr = textGO.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = tr.offsetMax = Vector2.zero;

        var txt = textGO.AddComponent<Text>();
        txt.text      = label;
        txt.font      = _font;
        txt.fontSize  = 16;
        txt.color     = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontStyle = FontStyle.Bold;

        _btnY -= (BTN_H + GAP);
    }

    // ── RectTransform 헬퍼 ───────────────────────────────────
    RectTransform CreateRect(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.AddComponent<RectTransform>();
    }

    // 상단 기준, 좌우 stretch
    void SetTopAnchor(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot     = new Vector2(0.5f, 1f);
    }

    // 좌우상하 stretch
    void SetStretchAnchors(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        rect.anchorMin        = anchorMin;
        rect.anchorMax        = anchorMax;
        rect.pivot            = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta        = Vector2.zero;
    }

    // =====================================================================
    void OnDestroy()
    {
        KillActive();
        if (_cube != null) DOTween.Kill(_cube);
    }
}
