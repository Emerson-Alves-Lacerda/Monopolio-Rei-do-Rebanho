using UnityEngine;
using UnityEngine.UI;

public class ControlePaineisLateraisUIManager : MonoBehaviour
{
    [Header("Dado / movimento")]
    [Tooltip("Usado para bloquear Cartas, Fazenda e Negociar enquanto o dado ou o peão estão em animação.")]
    public DadoController dadoController;

    [Header("Botões laterais")]
    public Button botaoCartas;
    public Button botaoFazenda;
    public Button botaoNegociar;

    [Header("Painéis laterais")]
    [Tooltip("Painel aberto pelo botão Cartas.")]
    public GameObject painelCartas;

    [Tooltip("Painel aberto pelo botão Fazenda.")]
    public GameObject painelFazenda;

    [Tooltip("Painel aberto pelo botão Negociar.")]
    public GameObject painelNegociacao;

    [Header("Painéis obrigatórios da jogada")]
    [Tooltip("Arraste aqui os painéis que aparecem após jogar o dado e precisam ser resolvidos antes de usar Cartas, Fazenda ou Negociar.")]
    public GameObject[] paineisObrigatorios;

    void Update()
    {
        AtualizarBotoes();
    }

    public void AtualizarBotoes()
    {
        bool dadoOuPeaoEmAnimacao =
            dadoController != null &&
            dadoController.EstaOcupado();

        bool existePainelObrigatorio =
            ExistePainelObrigatorioAberto();

        bool cartasAberto =
            EstaAberto(painelCartas);

        bool fazendaAberto =
            EstaAberto(painelFazenda);

        bool negociacaoAberta =
            EstaAberto(painelNegociacao);

        bool existePainelLateralAberto =
            cartasAberto ||
            fazendaAberto ||
            negociacaoAberta;

        if (dadoOuPeaoEmAnimacao)
        {
            BloquearTodos();
            return;
        }

        if (existePainelObrigatorio)
        {
            BloquearTodos();
            return;
        }

        if (existePainelLateralAberto)
        {
            BloquearTodos();
            return;
        }

        DefinirInteractavel(
            botaoCartas,
            true
        );

        DefinirInteractavel(
            botaoFazenda,
            true
        );

        DefinirInteractavel(
            botaoNegociar,
            true
        );
    }

    void BloquearTodos()
    {
        DefinirInteractavel(
            botaoCartas,
            false
        );

        DefinirInteractavel(
            botaoFazenda,
            false
        );

        DefinirInteractavel(
            botaoNegociar,
            false
        );
    }

    bool ExistePainelObrigatorioAberto()
    {
        if (paineisObrigatorios == null)
        {
            return false;
        }

        for (int i = 0;
             i < paineisObrigatorios.Length;
             i++)
        {
            GameObject painel =
                paineisObrigatorios[i];

            if (EstaAberto(painel))
            {
                return true;
            }
        }

        return false;
    }

    bool EstaAberto(
        GameObject painel)
    {
        return
            painel != null &&
            painel.activeInHierarchy;
    }

    void DefinirInteractavel(
        Button botao,
        bool valor)
    {
        if (botao != null)
        {
            botao.interactable =
                valor;
        }
    }
}
