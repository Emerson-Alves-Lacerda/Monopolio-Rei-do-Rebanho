using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FimDeJogoUIManager : MonoBehaviour
{
    [Header("Painel")]
    public GameObject painelFimDeJogo;

    [Header("Textos existentes - mantenha as referencias")]
    public Text textoTitulo;
    public Text textoVencedor;
    public Text textoTipoVitoria;
    public Text textoResumo;

    [Header("Textos adicionais (opcionais)")]
    [Tooltip("Exibe separadamente apenas as metas selecionadas, com o progresso do vencedor.")]
    public Text textoObjetivos;

    [Tooltip("Exibe separadamente a classificacao da Corrida contra o Tempo.")]
    public Text textoClassificacao;

    [Header("Referencias")]
    [Tooltip("Opcional: localiza automaticamente um GameManagerJogo ativo na cena.")]
    public GameManagerJogo gameManager;

    [Header("Controles")]
    public Button botaoDado;

    [Header("Cenas")]
    public string nomeCenaMenu = "MenuPrincipal";
    public string nomeCenaConfiguracao = "ConfiguracaoPartida";

    private void Awake()
    {
        LocalizarGameManager();
    }

    private void Start()
    {
        if (painelFimDeJogo != null)
            painelFimDeJogo.SetActive(false);
    }

    private void LocalizarGameManager()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManagerJogo>();
    }

    public void MostrarVencedor(
        string nomeJogador,
        string tipoVitoria,
        int patrimonio,
        int linhagensPurasDiferentes,
        int patrimonioNecessario,
        int linhagensNecessarias)
    {
        string resumo = ObterProgressoDoVencedor(nomeJogador);

        if (string.IsNullOrEmpty(resumo))
        {
            List<string> linhas = new List<string>();
            if (ConfiguracaoPartidaGlobal.vitoriaEconomicaAtiva)
                linhas.Add("Valor economico (metodo antigo): $" + patrimonio +
                           " / $" + patrimonioNecessario);

            if (ConfiguracaoPartidaGlobal.vitoriaGeneticaAtiva)
                linhas.Add("Genetica (metodo antigo): " + linhagensPurasDiferentes +
                           " / " + linhagensNecessarias);

            linhas.Add("Para mostrar as sete metas, utilize MostrarResultadoPartida.");
            resumo = string.Join("\n", linhas.ToArray());
        }

        MostrarResultadoPartida(nomeJogador, tipoVitoria, resumo);
    }

    public void MostrarResultadoPartida(
        string nomeVencedor,
        string motivo,
        string resumoOuClassificacao)
    {
        if (painelFimDeJogo == null)
        {
            Debug.LogWarning(
                "PainelFimDeJogo nao conectado ao FimDeJogoUIManager.");
            return;
        }

        LocalizarGameManager();
        painelFimDeJogo.SetActive(true);

        if (textoTitulo != null)
            textoTitulo.text = "FIM DA PARTIDA";

        if (textoVencedor != null)
            textoVencedor.text = string.IsNullOrEmpty(nomeVencedor)
                ? "Partida encerrada"
                : nomeVencedor + " venceu!";

        if (textoTipoVitoria != null)
            textoTipoVitoria.text = motivo ?? "";

        bool corridaPorTempo =
            !string.IsNullOrEmpty(motivo) &&
            motivo.IndexOf("Corrida contra o Tempo",
                StringComparison.OrdinalIgnoreCase) >= 0;

        bool objetivosSeparados = textoObjetivos != null &&
            textoObjetivos != textoResumo &&
            textoObjetivos != textoClassificacao;

        bool classificacaoSeparada = textoClassificacao != null &&
            textoClassificacao != textoResumo &&
            textoClassificacao != textoObjetivos;

        if (objetivosSeparados)
            textoObjetivos.text = "";
        if (classificacaoSeparada)
            textoClassificacao.text = "";
        if (textoResumo != null)
            textoResumo.text = "";

        string resumo = resumoOuClassificacao ?? "";
        string metasVencedor = ObterProgressoDoVencedor(nomeVencedor);

        if (corridaPorTempo)
        {
            if (classificacaoSeparada)
                textoClassificacao.text = resumo;
            else if (textoResumo != null)
                textoResumo.text = resumo;

            if (objetivosSeparados && !string.IsNullOrEmpty(metasVencedor))
                textoObjetivos.text = "METAS DO VENCEDOR\n" + metasVencedor;
        }
        else
        {
            if (objetivosSeparados && !string.IsNullOrEmpty(metasVencedor))
            {
                textoObjetivos.text = "OBJETIVOS SELECIONADOS\n" + metasVencedor;

                if (textoResumo != null)
                    textoResumo.text = ExtrairAvisoVitoriaAntecipada(resumo);
            }
            else if (textoResumo != null)
            {
                textoResumo.text = resumo;
            }
        }

        if (botaoDado != null)
            botaoDado.interactable = false;
    }

    private string ObterProgressoDoVencedor(string nomeVencedor)
    {
        LocalizarGameManager();

        if (gameManager == null || string.IsNullOrEmpty(nomeVencedor))
            return "";

        int quantidade = gameManager.GetQuantidadeJogadores();
        for (int i = 0; i < quantidade; i++)
        {
            if (string.Equals(gameManager.GetNomeJogador(i), nomeVencedor,
                StringComparison.OrdinalIgnoreCase))
            {
                return gameManager.GetProgressoCondicoesJogador(i);
            }
        }

        return "";
    }

    private string ExtrairAvisoVitoriaAntecipada(string resumo)
    {
        if (string.IsNullOrEmpty(resumo))
            return "";

        string[] linhas = resumo.Split('\n');
        foreach (string linha in linhas)
        {
            if (linha.TrimStart().StartsWith("Vitoria antecipada",
                    StringComparison.OrdinalIgnoreCase) ||
                linha.TrimStart().StartsWith("Vitória antecipada",
                    StringComparison.OrdinalIgnoreCase))
            {
                return linha.Trim();
            }
        }
        return "";
    }

    public void ReiniciarPartida()
    {
        TransicaoCenas.RecarregarCenaAtual();
    }

    public void NovaConfiguracao()
    {
        TransicaoCenas.CarregarCena(nomeCenaConfiguracao);
    }

    public void VoltarAoMenu()
    {
        TransicaoCenas.CarregarCena(nomeCenaMenu);
    }
}