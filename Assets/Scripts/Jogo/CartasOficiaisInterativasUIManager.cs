using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CartasOficiaisInterativasUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;

    [Header("Painel")]
    public GameObject painelInteracao;
    public Text textoTitulo;
    public Text textoInstrucao;
    public Text textoErro;
    public Button botaoConfirmar;

    [Header("Roleta Holandesa")]
    public Dropdown dropdownAlvo;
    public Dropdown dropdownCartaOculta;

    [Header("Barganha Forçada (6 Toggles em ordem 1-6)")]
    public Toggle[] togglesNumeros = new Toggle[6];

    private enum EtapaUI { Nenhuma, Barganha, RoletaAlvo, RoletaCarta, LeilaoObrigatorio }
    private EtapaUI etapa = EtapaUI.Nenhuma;
    private List<int> indicesAlvos = new List<int>();
    private int quantidadeNumeros = 0;

    void Start()
    {
        if (painelInteracao != null) painelInteracao.SetActive(false);
    }

    void MostrarPainel()
    {
        if (painelInteracao == null) return;
        painelInteracao.SetActive(true);
        painelInteracao.transform.SetAsLastSibling();
        if (textoErro != null) textoErro.text = "";
    }

    void MostrarSomente(bool alvos, bool cartas, bool numeros)
    {
        if (dropdownAlvo != null) dropdownAlvo.gameObject.SetActive(alvos);
        if (dropdownCartaOculta != null) dropdownCartaOculta.gameObject.SetActive(cartas);
        if (togglesNumeros != null)
            foreach (Toggle t in togglesNumeros)
                if (t != null) t.gameObject.SetActive(numeros);
    }

    public void MostrarBarganha(string nomeJogador, int quantidade,
        bool[] indisponiveis)
    {
        etapa = EtapaUI.Barganha;
        quantidadeNumeros = quantidade;
        MostrarPainel();
        MostrarSomente(false, false, true);
        if (textoTitulo != null) textoTitulo.text = "BARGANHA FORÇADA";
        if (textoInstrucao != null)
            textoInstrucao.text = nomeJogador + ", selecione exatamente " +
                quantidade + " números DIFERENTES de 1 a 6. Os números " +
                "já selecionados pelos demais não podem ser reutilizados.";

        for (int i = 0; i < 6; i++)
        {
            Toggle t = togglesNumeros != null && i < togglesNumeros.Length
                ? togglesNumeros[i] : null;
            if (t == null) continue;
            t.isOn = false;
            t.interactable = indisponiveis == null ||
                i >= indisponiveis.Length || !indisponiveis[i];
        }
    }

    public void MostrarAlvosRoleta(string nomeJogador,
        List<int> indices, List<string> nomes)
    {
        etapa = EtapaUI.RoletaAlvo;
        MostrarPainel();
        MostrarSomente(true, false, false);
        if (textoTitulo != null) textoTitulo.text = "ROLETA HOLANDESA";
        if (textoInstrucao != null)
            textoInstrucao.text = nomeJogador +
                ", escolha o adversário para trocar UMA carta de animal " +
                "às cegas (cada jogador escolherá uma carta do outro).";

        indicesAlvos.Clear();
        if (indices != null) indicesAlvos.AddRange(indices);
        if (dropdownAlvo != null)
        {
            dropdownAlvo.ClearOptions();
            if (nomes != null) dropdownAlvo.AddOptions(nomes);
            dropdownAlvo.value = 0;
            dropdownAlvo.RefreshShownValue();
        }
    }

    public void MostrarCartaViradaRoleta(string nomeSeletor,
        string nomeDono, int quantidadeCartas)
    {
        etapa = EtapaUI.RoletaCarta;
        MostrarPainel();
        MostrarSomente(false, true, false);
        if (textoTitulo != null) textoTitulo.text = "ROLETA HOLANDESA";
        if (textoInstrucao != null)
            textoInstrucao.text = nomeSeletor + ", escolha UMA carta virada " +
                "para baixo do rebanho de " + nomeDono + ". " +
                "Os nomes dos animais não são revelados até a troca.";

        if (dropdownCartaOculta != null)
        {
            dropdownCartaOculta.ClearOptions();
            List<string> opcoes = new List<string>();
            for (int i = 1; i <= quantidadeCartas; i++)
                opcoes.Add("Carta virada " + i);
            dropdownCartaOculta.AddOptions(opcoes);
            dropdownCartaOculta.value = 0;
            dropdownCartaOculta.RefreshShownValue();
        }
    }

    public void MostrarAnimaisLeilao17_5(string nomeAlvo, List<string> animais)
    {
        etapa = EtapaUI.LeilaoObrigatorio;
        MostrarPainel();
        MostrarSomente(false, true, false);
        if (textoTitulo != null) textoTitulo.text = "LEILÃO OBRIGATÓRIO";
        if (textoInstrucao != null)
            textoInstrucao.text = nomeAlvo +
                ", escolha UM animal de seu rebanho para anunciar " +
                "no Mercado Central por $150 (obrigatório).";
        if (dropdownCartaOculta != null)
        {
            dropdownCartaOculta.ClearOptions();
            if (animais != null) dropdownCartaOculta.AddOptions(animais);
            dropdownCartaOculta.value = 0;
            dropdownCartaOculta.RefreshShownValue();
        }
    }
    public void Confirmar()
    {
        if (gameManager == null) { MostrarErro("GameManager não conectado."); return; }

        if (etapa == EtapaUI.LeilaoObrigatorio)
        {
            if (dropdownCartaOculta == null ||
                dropdownCartaOculta.options.Count == 0)
            {
                MostrarErro("Não há animais disponíveis.");
                return;
            }
            gameManager.ConfirmarAnimalLeilaoObrigatorio17_5(
                dropdownCartaOculta.value);
            return;
        }

        if (etapa == EtapaUI.Barganha)
        {
            List<int> numeros = new List<int>();
            for (int i = 0; i < 6; i++)
            {
                Toggle t = togglesNumeros != null && i < togglesNumeros.Length
                    ? togglesNumeros[i] : null;
                if (t != null && t.isOn && t.interactable)
                    numeros.Add(i + 1);
            }
            if (numeros.Count != quantidadeNumeros)
            {
                MostrarErro("É obrigatório selecionar " + quantidadeNumeros + " números.");
                return;
            }
            gameManager.ConfirmarNumerosBarganha17_4(numeros);
            return;
        }

        if (etapa == EtapaUI.RoletaAlvo)
        {
            int valor = dropdownAlvo != null ? dropdownAlvo.value : -1;
            if (valor < 0 || valor >= indicesAlvos.Count)
            {
                MostrarErro("Escolha um adversário válido.");
                return;
            }
            gameManager.ConfirmarAlvoRoleta17_4(indicesAlvos[valor]);
            return;
        }

        if (etapa == EtapaUI.RoletaCarta)
        {
            if (dropdownCartaOculta == null ||
                dropdownCartaOculta.options.Count == 0)
            {
                MostrarErro("Não há cartas disponíveis para escolher.");
                return;
            }
            gameManager.ConfirmarCartaViradaRoleta17_4(dropdownCartaOculta.value);
        }
    }

    public void MostrarErro(string mensagem)
    {
        if (textoErro != null) textoErro.text = mensagem;
        else Debug.LogWarning("Interações cartas oficiais: " + mensagem);
    }

    public void FecharPainel()
    {
        etapa = EtapaUI.Nenhuma;
        indicesAlvos.Clear();
        if (painelInteracao != null) painelInteracao.SetActive(false);
    }
}