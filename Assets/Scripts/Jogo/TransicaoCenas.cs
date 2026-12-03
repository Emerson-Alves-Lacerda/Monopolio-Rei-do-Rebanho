using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(GraphicRaycaster))]
public class TransicaoCenas : MonoBehaviour
{
    private static TransicaoCenas instancia;

    [Header("Duracao em segundos")]
    [Range(0.05f, 2f)] public float tempoEscurecer = 0.25f;
    [Range(0.05f, 2f)] public float tempoAparecer = 0.30f;

    private CanvasGroup telaPreta;
    private bool transicaoEmAndamento;

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        telaPreta = GetComponent<CanvasGroup>();
        telaPreta.alpha = 0f;
        telaPreta.interactable = false;
        telaPreta.blocksRaycasts = false;

        GameObject fundo = new GameObject(
            "FundoPreto", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(transform, false);

        RectTransform rect = fundo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image imagem = fundo.GetComponent<Image>();
        imagem.color = Color.black;
        imagem.raycastTarget = true;
    }

    private static TransicaoCenas ObterOuCriar()
    {
        if (instancia != null)
            return instancia;

        GameObject objeto = new GameObject(
            "TransicaoCenas (Persistente)",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasGroup),
            typeof(GraphicRaycaster));

        return objeto.AddComponent<TransicaoCenas>();
    }

    public static void CarregarCena(string nomeCena)
    {
        if (string.IsNullOrEmpty(nomeCena) ||
            !Application.CanStreamedLevelBeLoaded(nomeCena))
        {
            Debug.LogError("TransicaoCenas: a cena '" + nomeCena +
                "' nao esta no Build Settings (ou tem nome incorreto).");
            return;
        }

        ObterOuCriar().IniciarTransicao(nomeCena, -1);
    }

    public static void CarregarCena(int indiceCena)
    {
        if (!Application.CanStreamedLevelBeLoaded(indiceCena))
        {
            Debug.LogError("TransicaoCenas: indice de cena invalido: " +
                indiceCena + ". Confira File > Build Settings.");
            return;
        }

        ObterOuCriar().IniciarTransicao(null, indiceCena);
    }

    public static void RecarregarCenaAtual()
    {
        CarregarCena(SceneManager.GetActiveScene().buildIndex);
    }

    private void IniciarTransicao(string nomeCena, int indiceCena)
    {
        if (transicaoEmAndamento)
            return;

        StartCoroutine(ExecutarTransicao(nomeCena, indiceCena));
    }

    private IEnumerator ExecutarTransicao(string nomeCena, int indiceCena)
    {
        transicaoEmAndamento = true;
        telaPreta.blocksRaycasts = true;

        yield return AnimarAlpha(telaPreta.alpha, 1f, tempoEscurecer);

        AsyncOperation carregamento = indiceCena >= 0
            ? SceneManager.LoadSceneAsync(indiceCena)
            : SceneManager.LoadSceneAsync(nomeCena);

        if (carregamento == null)
        {
            Debug.LogError("TransicaoCenas: falha ao iniciar carregamento.");
            yield return AnimarAlpha(1f, 0f, tempoAparecer);
            telaPreta.blocksRaycasts = false;
            transicaoEmAndamento = false;
            yield break;
        }

        while (!carregamento.isDone)
            yield return null;

        yield return null;

        yield return AnimarAlpha(1f, 0f, tempoAparecer);

        telaPreta.blocksRaycasts = false;
        transicaoEmAndamento = false;
    }

    private IEnumerator AnimarAlpha(float inicio, float fim, float duracao)
    {
        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            telaPreta.alpha = Mathf.Lerp(
                inicio, fim, Mathf.Clamp01(tempo / duracao));
            yield return null;
        }
        telaPreta.alpha = fim;
    }
}
