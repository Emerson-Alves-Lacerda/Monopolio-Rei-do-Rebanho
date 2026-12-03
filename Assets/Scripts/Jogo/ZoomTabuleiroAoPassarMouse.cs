using UnityEngine;

public class ZoomTabuleiroAoPassarMouse : MonoBehaviour
{
    [Header("Tabuleiro da interface (UI)")]
    [Tooltip("RectTransform do grupo visual do tabuleiro. Se vazio, tenta usar este objeto.")]
    public RectTransform tabuleiroVisual;

    [Tooltip("Opcional: RectTransform FIXO que delimita a regiao do tabuleiro. " +
             "Se vazio, usa a area ORIGINAL do tabuleiro, antes do zoom.")]
    public RectTransform areaFixaDoMouse;

    [Header("Zoom automatico ao passar o mouse")]
    [Range(1.05f, 2.0f)]
    public float escalaZoom = 1.40f;

    [Range(1f, 25f)]
    public float velocidade = 12f;

    [Tooltip("Mantem a parte apontada pelo mouse em destaque durante o zoom.")]
    public bool acompanharMouse = true;

    [Header("Opcional: nao ampliar quando estes paineis estiverem abertos")]
    public GameObject[] paineisQueBloqueiamZoom;

    private RectTransform pai;
    private Canvas canvas;
    private Camera cameraUI;
    private Vector3 escalaOriginal;
    private Vector3 posicaoOriginal;
    private Rect areaMouseEmTela;
    private bool configurado;
    private int larguraTelaAnterior;
    private int alturaTelaAnterior;

    private void Start()
    {
        Configurar();
    }

    private void Configurar()
    {
        if (tabuleiroVisual == null)
            tabuleiroVisual = GetComponent<RectTransform>();

        if (tabuleiroVisual == null)
        {
            Debug.LogWarning("ZoomTabuleiroAoPassarMouse: arraste o RectTransform " +
                             "do tabuleiro para 'Tabuleiro Visual'.", this);
            enabled = false;
            return;
        }

        pai = tabuleiroVisual.parent as RectTransform;
        canvas = tabuleiroVisual.GetComponentInParent<Canvas>();

        if (canvas != null && canvas.rootCanvas != null)
            canvas = canvas.rootCanvas;

        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cameraUI = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
        else
            cameraUI = null;

        escalaOriginal = tabuleiroVisual.localScale;
        posicaoOriginal = tabuleiroVisual.localPosition;
        configurado = true;

        RecalcularAreaDoMouse();
    }

    public void RecalcularAreaDoMouse()
    {
        if (!configurado)
            return;

        RectTransform referencia = areaFixaDoMouse != null
            ? areaFixaDoMouse : tabuleiroVisual;

        if (referencia == tabuleiroVisual)
        {
            tabuleiroVisual.localScale = escalaOriginal;
            tabuleiroVisual.localPosition = posicaoOriginal;
        }

        Vector3[] cantos = new Vector3[4];
        referencia.GetWorldCorners(cantos);

        Vector2 primeiro = RectTransformUtility.WorldToScreenPoint(cameraUI, cantos[0]);
        float xMin = primeiro.x;
        float yMin = primeiro.y;
        float xMax = primeiro.x;
        float yMax = primeiro.y;

        for (int i = 1; i < 4; i++)
        {
            Vector2 ponto = RectTransformUtility.WorldToScreenPoint(cameraUI, cantos[i]);
            xMin = Mathf.Min(xMin, ponto.x);
            yMin = Mathf.Min(yMin, ponto.y);
            xMax = Mathf.Max(xMax, ponto.x);
            yMax = Mathf.Max(yMax, ponto.y);
        }

        areaMouseEmTela = Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        larguraTelaAnterior = Screen.width;
        alturaTelaAnterior = Screen.height;
    }

    private bool PainelBloqueando()
    {
        if (paineisQueBloqueiamZoom == null)
            return false;

        for (int i = 0; i < paineisQueBloqueiamZoom.Length; i++)
        {
            GameObject painel = paineisQueBloqueiamZoom[i];
            if (painel != null && painel.activeInHierarchy)
                return true;
        }
        return false;
    }

    private void Update()
    {
        if (!configurado || tabuleiroVisual == null)
            return;

        if (Screen.width != larguraTelaAnterior || Screen.height != alturaTelaAnterior)
        {
            RecalcularAreaDoMouse();
        }

        if (areaFixaDoMouse != null)
        {
            Vector3[] cantos = new Vector3[4];
            areaFixaDoMouse.GetWorldCorners(cantos);
            Vector2 a = RectTransformUtility.WorldToScreenPoint(cameraUI, cantos[0]);
            Vector2 b = RectTransformUtility.WorldToScreenPoint(cameraUI, cantos[2]);
            areaMouseEmTela = Rect.MinMaxRect(
                Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y),
                Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        Vector3 posicaoMouse = Input.mousePosition;
        bool ampliando = areaMouseEmTela.Contains(new Vector2(posicaoMouse.x, posicaoMouse.y))
                         && !PainelBloqueando();

        float multiplicador = ampliando ? escalaZoom : 1f;
        Vector3 escalaDesejada = escalaOriginal * multiplicador;
        Vector3 posicaoDesejada = posicaoOriginal;

        if (ampliando && acompanharMouse && pai != null)
        {
            Vector2 pontoNoPai;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    pai, posicaoMouse, cameraUI, out pontoNoPai))
            {
                posicaoDesejada.x += (1f - multiplicador) *
                                     (pontoNoPai.x - posicaoOriginal.x);
                posicaoDesejada.y += (1f - multiplicador) *
                                     (pontoNoPai.y - posicaoOriginal.y);
            }
        }

        float passo = 1f - Mathf.Exp(-velocidade * Time.unscaledDeltaTime);
        tabuleiroVisual.localScale = Vector3.Lerp(
            tabuleiroVisual.localScale, escalaDesejada, passo);
        tabuleiroVisual.localPosition = Vector3.Lerp(
            tabuleiroVisual.localPosition, posicaoDesejada, passo);

        if (!ampliando)
        {
            if ((tabuleiroVisual.localScale - escalaOriginal).sqrMagnitude < 0.000001f)
                tabuleiroVisual.localScale = escalaOriginal;
            if ((tabuleiroVisual.localPosition - posicaoOriginal).sqrMagnitude < 0.000001f)
                tabuleiroVisual.localPosition = posicaoOriginal;
        }
    }

    private void OnDisable()
    {
        if (configurado && tabuleiroVisual != null)
        {
            tabuleiroVisual.localScale = escalaOriginal;
            tabuleiroVisual.localPosition = posicaoOriginal;
        }
    }
}
