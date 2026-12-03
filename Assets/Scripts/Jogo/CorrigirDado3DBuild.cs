using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-10000)]
public class CorrigirDado3DBuild : MonoBehaviour
{
    [Header("Referencia opcional")]
    public DadoController controlador;

    [Header("Recuperacao automatica")]
    public bool criarVisualSeFaltar = true;
    public bool ocultarSpriteAntigoSe3DPronto = true;

    [Header("Diagnostico (desative apos resolver)")]
    public bool mostrarErroNaTela = true;

    private string erroCapturado;
    private string mensagemTela;

    private void Awake()
    {
        Application.logMessageReceived += CapturarLog;
    }

    private void CapturarLog(string mensagem, string stackTrace, LogType tipo)
    {
        if (tipo != LogType.Error && tipo != LogType.Exception && tipo != LogType.Assert)
            return;

        if (mensagem.Contains("Dado3DVisual") || mensagem.Contains("RenderTexture"))
            erroCapturado = mensagem;
    }

    private IEnumerator Start()
    {
        if (controlador == null)
            controlador = GetComponent<DadoController>();

        if (controlador == null)
            controlador = FindObjectOfType<DadoController>();

        if (controlador == null)
        {
            Falha("Nao encontrei DadoController na cena.");
            yield break;
        }

        Image imagem = controlador.imagemDado;
        if (imagem == null)
        {
            Falha("DadoController.imagemDado esta vazio no Inspector.");
            yield break;
        }

        Dado3DVisual visual = imagem.GetComponent<Dado3DVisual>();

        if (visual == null && criarVisualSeFaltar)
        {
            Debug.Log("[DADO3D BUILD] Componente ausente na imagem. " +
                      "Criando Dado3DVisual automaticamente em: " + imagem.name);
            visual = imagem.gameObject.AddComponent<Dado3DVisual>();
        }

        if (visual == null)
        {
            Falha("Dado3DVisual nao existe no objeto da imagem do dado.");
            yield break;
        }

        if (visual.imagem2D == null)
            visual.imagem2D = imagem;

        if (!visual.enabled)
        {
            Debug.LogWarning("[DADO3D BUILD] Dado3DVisual estava desativado. " +
                             "Confira as mensagens anteriores no Player.log.");
        }

        controlador.dado3DVisual = visual;

        yield return null;

        if (!visual.EstaPronto())
        {
            string causa = string.IsNullOrEmpty(erroCapturado)
                ? "O Dado3DVisual nao ficou pronto. Veja erros no Player.log."
                : erroCapturado;

            Falha(causa);
            yield break;
        }

        if (ocultarSpriteAntigoSe3DPronto)
        {
            Color cor = imagem.color;
            cor.a = 0f;
            imagem.color = cor;
        }

        Debug.Log("[DADO3D BUILD] OK: dado 3D pronto e conectado. " +
                  "Cena=" + gameObject.scene.name +
                  "; dispositivo=" + SystemInfo.graphicsDeviceName +
                  "; renderTexture=" + SystemInfo.supportsRenderTextures +
                  "; ARGB32=" + SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32));
    }

    private void Falha(string motivo)
    {
        mensagemTela = "DADO 3D NAO INICIALIZOU\n" + motivo;
        Debug.LogError("[DADO3D BUILD] " + motivo +
                       " | Cena=" + gameObject.scene.name +
                       " | VersaoUnity=" + Application.unityVersion +
                       " | GPU=" + SystemInfo.graphicsDeviceName +
                       " | RenderTexture=" + SystemInfo.supportsRenderTextures +
                       " | ARGB32=" + SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32) +
                       " | Dados em=" + Application.persistentDataPath);
    }

    private void OnGUI()
    {
        if (!mostrarErroNaTela || string.IsNullOrEmpty(mensagemTela))
            return;

        GUI.Box(new Rect(10f, 10f, Mathf.Min(650f, Screen.width - 20f), 98f),
                mensagemTela);
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= CapturarLog;
    }
}