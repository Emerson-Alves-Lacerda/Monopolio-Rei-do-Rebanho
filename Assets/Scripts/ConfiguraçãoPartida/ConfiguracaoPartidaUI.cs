using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfiguracaoPartidaUI : MonoBehaviour
{
    [Header("Quantidade de jogadores")]
    public Dropdown dropdownQuantidadeJogadores;

    [Header("Regras de vitória - marque uma ou mais")]
    public Toggle toggleVitoriaEconomica;
    public Toggle toggleVitoriaRebanho;
    public Toggle toggleVitoriaGenetica;
    public Toggle toggleVitoriaEstrutural;
    public Toggle toggleVitoriaVelocista;
    public Toggle toggleVitoriaColecionador;
    public Toggle toggleCorridaTempo;

    [Header("Textos")]
    public Text textoResumo;
    public Text textoAviso;

    [Header("Cenas")]
    public string nomeCenaJogo = "Jogo";
    public string nomeCenaMenu = "MenuPrincipal";

    private bool atualizandoToggles = false;

    void Start()
    {
        PrepararDropdown();
        Definir(toggleVitoriaEconomica, ConfiguracaoPartidaGlobal.vitoriaEconomicaAtiva);
        Definir(toggleVitoriaRebanho, ConfiguracaoPartidaGlobal.vitoriaRebanhoAtiva);
        Definir(toggleVitoriaGenetica, ConfiguracaoPartidaGlobal.vitoriaGeneticaAtiva);
        Definir(toggleVitoriaEstrutural, ConfiguracaoPartidaGlobal.vitoriaEstruturalAtiva);
        Definir(toggleVitoriaVelocista, ConfiguracaoPartidaGlobal.vitoriaVelocistaAtiva);
        Definir(toggleVitoriaColecionador, ConfiguracaoPartidaGlobal.vitoriaColecionadorAtiva);
        Definir(toggleCorridaTempo, ConfiguracaoPartidaGlobal.corridaTempoAtiva);

        AtualizarResumo();
    }

    void PrepararDropdown()
    {
        if (dropdownQuantidadeJogadores == null) return;
        dropdownQuantidadeJogadores.ClearOptions();
        dropdownQuantidadeJogadores.AddOptions(
            new List<string> { "2 jogadores", "3 jogadores", "4 jogadores" }
        );
        dropdownQuantidadeJogadores.value =
            Mathf.Clamp(ConfiguracaoPartidaGlobal.quantidadeJogadores - 2, 0, 2);
        dropdownQuantidadeJogadores.RefreshShownValue();
    }

    void Definir(Toggle toggle, bool valor)
    {
        if (toggle != null) toggle.isOn = valor;
    }

    bool Marcado(Toggle toggle)
    {
        return toggle != null && toggle.isOn;
    }

    public void AtualizarResumo()
    {
        if (atualizandoToggles) return;

        atualizandoToggles = true;
        if (Marcado(toggleCorridaTempo) && Marcado(toggleVitoriaVelocista))
        {
            toggleVitoriaVelocista.isOn = false;
        }
        atualizandoToggles = false;

        List<string> regras = ListarRegrasSelecionadas();
        if (textoAviso != null)
        {
            textoAviso.text = regras.Count == 0
                ? "Selecione pelo menos uma condição de vitória."
                : "";
        }

        if (textoResumo == null) return;
        string resumo = "Jogadores: " + GetQuantidadeSelecionada() + "\n\n";
        resumo += "Condições escolhidas:\n";
        if (regras.Count == 0)
        {
            resumo += "Nenhuma condição selecionada.";
        }
        else
        {
            foreach (string regra in regras) resumo += "• " + regra + "\n";
        }

        if (Marcado(toggleCorridaTempo))
        {
            resumo += "\nLimite: 15 ciclos completos.\n";
            resumo += "Se ninguém cumprir todas as outras metas antes, " +
                "vence quem cumprir mais metas; empate: maior pontuação econômica.";
        }
        else
        {
            resumo += "\nÉ necessário cumprir TODAS as metas selecionadas.";
        }
        textoResumo.text = resumo;
    }

    List<string> ListarRegrasSelecionadas()
    {
        List<string> regras = new List<string>();
        if (Marcado(toggleVitoriaEconomica)) regras.Add("Monopólio Financeiro: $5.000 em dinheiro.");
        if (Marcado(toggleVitoriaRebanho)) regras.Add("Rei do Rebanho: 10 animais ativos.");
        if (Marcado(toggleVitoriaGenetica)) regras.Add("Rei da Genética: 4 animais de linhagem pura.");
        if (Marcado(toggleVitoriaEstrutural)) regras.Add("Monopólio Estrutural: 7 propriedades.");
        if (Marcado(toggleVitoriaVelocista)) regras.Add("Velocista: 10 voltas no tabuleiro.");
        if (Marcado(toggleVitoriaColecionador)) regras.Add("Colecionador: 4 animais da mesma espécie.");
        if (Marcado(toggleCorridaTempo)) regras.Add("Corrida contra o Tempo: até 15 ciclos.");
        return regras;
    }

    public void ComecarPartida()
    {
        AtualizarResumo();
        if (ListarRegrasSelecionadas().Count == 0) return;

        ConfiguracaoPartidaGlobal.Configurar(
            GetQuantidadeSelecionada(),
            Marcado(toggleVitoriaEconomica),
            Marcado(toggleVitoriaRebanho),
            Marcado(toggleVitoriaGenetica),
            Marcado(toggleVitoriaEstrutural),
            Marcado(toggleVitoriaVelocista),
            Marcado(toggleVitoriaColecionador),
            Marcado(toggleCorridaTempo)
        );

        TransicaoCenas.CarregarCena(nomeCenaJogo);
    }

    public void Voltar()
    {
        TransicaoCenas.CarregarCena(nomeCenaMenu);
    }

    int GetQuantidadeSelecionada()
    {
        return dropdownQuantidadeJogadores != null
            ? dropdownQuantidadeJogadores.value + 2
            : 4;
    }
}