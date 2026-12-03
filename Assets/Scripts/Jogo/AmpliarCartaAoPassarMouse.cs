using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AmpliarCartaAoPassarMouse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Opcional: deixe vazio para encontrar automaticamente")]
    [SerializeField] private Canvas canvasPrincipal;

    [Header("Tamanho da carta ampliada")]
    [Range(0.50f, 0.97f)]
    [SerializeField] private float porcentagemAlturaTela = 0.90f;

    [Range(0.50f, 1f)]
    [SerializeField] private float porcentagemLarguraTela = 0.90f;

    [Header("Posicao na tela (0, 0 = centro)")]
    [SerializeField] private Vector2 deslocamento = Vector2.zero;

    private GameObject copiaAmpliada;
    private Image imagemAmpliada;
    private RawImage texturaAmpliada;
    private Image imagemOriginal;
    private RawImage texturaOriginal;

    private void Awake()
    {
        imagemOriginal = GetComponent<Image>();
        texturaOriginal = GetComponent<RawImage>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        MostrarAmpliacao();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        EsconderAmpliacao();
    }

    private void MostrarAmpliacao()
    {
        EsconderAmpliacao();

        Sprite sprite = null;
        Texture textura = null;
        float proporcao = 1f;

        if (imagemOriginal != null)
        {
            sprite = imagemOriginal.overrideSprite != null
                ? imagemOriginal.overrideSprite
                : imagemOriginal.sprite;

            if (sprite == null)
                return;

            proporcao = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        }
        else if (texturaOriginal != null)
        {
            textura = texturaOriginal.texture;
            if (textura == null)
                return;

            proporcao = (float)textura.width / Mathf.Max(1f, textura.height);
        }
        else
        {
            Debug.LogWarning("AmpliarCartaAoPassarMouse: adicione este script ao objeto que possui Image ou RawImage.", this);
            return;
        }

        Canvas canvasAlvo = canvasPrincipal;
        if (canvasAlvo == null)
            canvasAlvo = GetComponentInParent<Canvas>();
        if (canvasAlvo == null)
        {
            Debug.LogWarning("AmpliarCartaAoPassarMouse: nenhum Canvas encontrado.", this);
            return;
        }
        canvasAlvo = canvasAlvo.rootCanvas;

        RectTransform rectCanvas = canvasAlvo.GetComponent<RectTransform>();
        if (rectCanvas == null)
            return;

        float alturaMaxima = rectCanvas.rect.height * porcentagemAlturaTela;
        float larguraMaxima = rectCanvas.rect.width * porcentagemLarguraTela;
        float altura = Mathf.Min(alturaMaxima, larguraMaxima / Mathf.Max(0.001f, proporcao));
        float largura = altura * proporcao;

        copiaAmpliada = new GameObject("Carta ampliada (passar mouse)", typeof(RectTransform), typeof(CanvasRenderer));
        copiaAmpliada.transform.SetParent(canvasAlvo.transform, false);
        copiaAmpliada.transform.SetAsLastSibling();

        RectTransform rect = copiaAmpliada.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = deslocamento;
        rect.sizeDelta = new Vector2(largura, altura);
        rect.localScale = Vector3.one;

        if (sprite != null)
        {
            imagemAmpliada = copiaAmpliada.AddComponent<Image>();
            imagemAmpliada.sprite = sprite;
            imagemAmpliada.type = Image.Type.Simple;
            imagemAmpliada.preserveAspect = true;
            imagemAmpliada.color = imagemOriginal.color;
            imagemAmpliada.raycastTarget = false;
        }
        else
        {
            texturaAmpliada = copiaAmpliada.AddComponent<RawImage>();
            texturaAmpliada.texture = textura;
            texturaAmpliada.uvRect = texturaOriginal.uvRect;
            texturaAmpliada.color = texturaOriginal.color;
            texturaAmpliada.raycastTarget = false;
        }

        CanvasGroup grupo = copiaAmpliada.AddComponent<CanvasGroup>();
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
        grupo.ignoreParentGroups = true;
    }

    private void EsconderAmpliacao()
    {
        if (copiaAmpliada != null)
            Destroy(copiaAmpliada);

        copiaAmpliada = null;
        imagemAmpliada = null;
        texturaAmpliada = null;
    }

    private void OnDisable()
    {
        EsconderAmpliacao();
    }

    private void OnDestroy()
    {
        EsconderAmpliacao();
    }
}
