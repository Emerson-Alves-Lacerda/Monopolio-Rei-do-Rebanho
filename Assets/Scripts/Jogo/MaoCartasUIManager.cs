using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaoCartasUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;
    public DadoController dadoController;

    [Tooltip("Opcional. Use como segurança caso DadoController não esteja ligado no Inspector.")]
    public Button botaoDado;

    [Header("Painel Cartas")]
    public GameObject painelMaoCartas;
    public Text textoTituloMao;
    public Text textoQuantidadeCartas;
    public Dropdown dropdownCartas;

    [Header("Detalhes da carta")]
    public Text textoNomeCarta;
    public Text textoTipoCarta;
    public Text textoDescricaoCarta;
    public Text textoStatusUso;

    [Header("Alvo")]
    public Text textoTituloAlvo;
    public Dropdown dropdownAlvo;

    [Header("Botões da mão")]
    public Button botaoUsarCarta;
    public Button botaoFecharMao;

    [Header("Painel Defesa")]
    public GameObject painelDefesa;
    public Text textoDefesa;
    public Button botaoUsarDefesa;
    public Button botaoNaoUsarDefesa;

    [Header("Painel Interceptação")]
    public GameObject painelInterceptacao;
    public Text textoInterceptacao;
    public Button botaoTrocarLeite;
    public Button botaoTrocarCarne;
    public Button botaoCancelarInterceptacao;

    private int jogadorAtualIndex =
        -1;

    private List<CartaEvento> cartasAtuais =
        new List<CartaEvento>();

    private List<int> indicesAlvos =
        new List<int>();

    void Start()
    {
        if (dadoController == null)
        {
            dadoController =
                FindObjectOfType<DadoController>();
        }

        if (
            botaoDado == null &&
            dadoController != null
        )
        {
            botaoDado =
                dadoController.botaoDado;
        }

        if (painelMaoCartas != null)
        {
            painelMaoCartas.SetActive(
                false
            );
        }

        if (painelDefesa != null)
        {
            painelDefesa.SetActive(
                false
            );
        }

        if (painelInterceptacao != null)
        {
            painelInterceptacao.SetActive(
                false
            );
        }
    }

    public void AbrirMao()
    {
        if (gameManager == null)
        {
            return;
        }

        jogadorAtualIndex =
            gameManager.GetJogadorAtualIndex();

        if (jogadorAtualIndex < 0)
        {
            return;
        }

        if (painelMaoCartas != null)
        {
            painelMaoCartas.SetActive(
                true
            );
        }

        AtualizarMao();
    }

    public void AtualizarMao()
    {
        if (
            gameManager == null ||
            jogadorAtualIndex < 0
        )
        {
            return;
        }

        List<CartaEvento> origem =
            gameManager.GetCartasAcaoJogador(
                jogadorAtualIndex
            );

        cartasAtuais =
            new List<CartaEvento>();

        if (origem != null)
        {
            for (int i = 0;
                 i < origem.Count;
                 i++)
            {
                if (origem[i] != null)
                {
                    cartasAtuais.Add(
                        origem[i]
                    );
                }
            }
        }

        if (textoTituloMao != null)
        {
            textoTituloMao.text =
                "CARTAS - " +
                gameManager.GetNomeJogador(
                    jogadorAtualIndex
                );
        }

        if (textoQuantidadeCartas != null)
        {
            textoQuantidadeCartas.text =
                "Cartas de Ação: " +
                cartasAtuais.Count;
        }

        PreencherDropdownCartas();

        if (cartasAtuais.Count == 0)
        {
            MostrarSemCartas();
            return;
        }

        AtualizarCartaSelecionada(
            dropdownCartas != null
            ? dropdownCartas.value
            : 0
        );
    }

    void PreencherDropdownCartas()
    {
        if (dropdownCartas == null)
        {
            return;
        }

        dropdownCartas.ClearOptions();

        List<string> opcoes =
            new List<string>();

        for (int i = 0;
             i < cartasAtuais.Count;
             i++)
        {
            CartaEvento carta =
                cartasAtuais[i];

            if (carta == null)
            {
                continue;
            }

            opcoes.Add(
                carta.titulo
            );
        }

        if (opcoes.Count == 0)
        {
            opcoes.Add(
                "Nenhuma carta disponível"
            );
        }

        dropdownCartas.AddOptions(
            opcoes
        );

        dropdownCartas.value =
            0;

        dropdownCartas.RefreshShownValue();
    }

    public void AtualizarCartaSelecionada(
        int indice)
    {
        if (
            indice < 0 ||
            indice >= cartasAtuais.Count
        )
        {
            MostrarSemCartas();
            return;
        }

        CartaEvento carta =
            cartasAtuais[indice];

        if (carta == null)
        {
            MostrarSemCartas();
            return;
        }

        if (textoNomeCarta != null)
        {
            textoNomeCarta.text =
                carta.titulo;
        }

        if (textoTipoCarta != null)
        {
            textoTipoCarta.text =
                "Tipo: " +
                GetNomeTipoCarta(
                    carta.tipo
                );
        }

        if (textoDescricaoCarta != null)
        {
            textoDescricaoCarta.text =
                carta.descricao;
        }

        bool cartaDefensiva =
            EhCartaDefensiva(
                carta
            );

        bool precisaAlvo =
            CartaPrecisaAlvo(
                carta
            );

        bool podeUsarTurno =
            gameManager.PodeUsarCartaAcaoNesteTurno(
                jogadorAtualIndex
            );

        if (cartaDefensiva)
        {
            if (textoStatusUso != null)
            {
                textoStatusUso.text =
                    "Carta defensiva: será usada quando uma situação compatível ocorrer.";
            }

            ConfigurarAlvos(
                false
            );

            DefinirBotaoUsar(
                false
            );

            return;
        }

        if (!podeUsarTurno)
        {
            if (textoStatusUso != null)
            {
                textoStatusUso.text =
                    "Você já usou uma Carta de Ação neste turno.";
            }

            ConfigurarAlvos(
                precisaAlvo
            );

            DefinirBotaoUsar(
                false
            );

            return;
        }

        if (textoStatusUso != null)
        {
            textoStatusUso.text =
                precisaAlvo
                ? "Escolha um jogador alvo e use a carta."
                : "Esta carta pode ser usada agora.";
        }

        ConfigurarAlvos(
            precisaAlvo
        );

        DefinirBotaoUsar(
            true
        );
    }

    void ConfigurarAlvos(
        bool mostrar)
    {
        if (textoTituloAlvo != null)
        {
            textoTituloAlvo.gameObject.SetActive(
                mostrar
            );
        }

        if (dropdownAlvo != null)
        {
            dropdownAlvo.gameObject.SetActive(
                mostrar
            );
        }

        indicesAlvos.Clear();

        if (
            !mostrar ||
            dropdownAlvo == null ||
            gameManager == null
        )
        {
            return;
        }

        dropdownAlvo.ClearOptions();

        List<string> nomes =
            new List<string>();

        int quantidadeJogadores =
            gameManager.GetQuantidadeJogadores();

        for (int i = 0;
             i < quantidadeJogadores;
             i++)
        {
            if (i == jogadorAtualIndex)
            {
                continue;
            }

            indicesAlvos.Add(
                i
            );

            nomes.Add(
                gameManager.GetNomeJogador(
                    i
                )
            );
        }

        dropdownAlvo.AddOptions(
            nomes
        );

        dropdownAlvo.value =
            0;

        dropdownAlvo.RefreshShownValue();
    }

    public void UsarCartaSelecionada()
    {
        if (
            gameManager == null ||
            dropdownCartas == null
        )
        {
            return;
        }

        int indiceVisual =
            dropdownCartas.value;

        if (
            indiceVisual < 0 ||
            indiceVisual >= cartasAtuais.Count
        )
        {
            return;
        }

        CartaEvento carta =
            cartasAtuais[
                indiceVisual
            ];

        if (
            carta == null ||
            EhCartaDefensiva(carta)
        )
        {
            return;
        }

        int alvoIndex =
            -1;

        if (CartaPrecisaAlvo(carta))
        {
            if (
                dropdownAlvo == null ||
                indicesAlvos.Count == 0 ||
                dropdownAlvo.value < 0 ||
                dropdownAlvo.value >= indicesAlvos.Count
            )
            {
                if (textoStatusUso != null)
                {
                    textoStatusUso.text =
                        "Selecione um alvo válido.";
                }

                return;
            }

            alvoIndex =
                indicesAlvos[
                    dropdownAlvo.value
                ];
        }

        List<CartaEvento> cartasReais =
            gameManager.GetCartasAcaoJogador(
                jogadorAtualIndex
            );

        int indiceReal =
            cartasReais.IndexOf(
                carta
            );

        if (indiceReal < 0)
        {
            return;
        }

        bool usou =
            gameManager.UsarCartaAcao(
                indiceReal,
                alvoIndex
            );

        if (!usou)
        {
            if (textoStatusUso != null)
            {
                textoStatusUso.text =
                    "Não foi possível usar esta carta agora.";
            }

            AtualizarMao();
            return;
        }

        if (painelMaoCartas != null)
        {
            painelMaoCartas.SetActive(
                false
            );
        }
        StartCoroutine(LiberarDadoAposFecharMao());
    }

    public void FecharMao()
    {
        if (painelMaoCartas != null)
        {
            painelMaoCartas.SetActive(
                false
            );
        }

        StartCoroutine(
            LiberarDadoAposFecharMao()
        );
    }

    System.Collections.IEnumerator
        LiberarDadoAposFecharMao()
    {
        yield return null;

        if (dadoController == null)
        {
            dadoController =
                FindObjectOfType<DadoController>();
        }

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
            yield break;
        }

        Debug.LogWarning("MaoCartasUIManager: DadoController não " +
            "encontrado. Conecte-o no Inspector para liberar o dado.");
        if (botaoDado != null)
            botaoDado.interactable = false;
    }

    void MostrarSemCartas()
    {
        if (textoNomeCarta != null)
        {
            textoNomeCarta.text =
                "Nenhuma carta";
        }

        if (textoTipoCarta != null)
        {
            textoTipoCarta.text =
                "";
        }

        if (textoDescricaoCarta != null)
        {
            textoDescricaoCarta.text =
                "Você ainda não possui Cartas de Ação.";
        }

        if (textoStatusUso != null)
        {
            textoStatusUso.text =
                "Caia em uma casa de Ação para conseguir cartas.";
        }

        ConfigurarAlvos(
            false
        );

        DefinirBotaoUsar(
            false
        );
    }

    void DefinirBotaoUsar(
        bool valor)
    {
        if (botaoUsarCarta != null)
        {
            botaoUsarCarta.interactable =
                valor;
        }
    }

    bool CartaPrecisaAlvo(
        CartaEvento carta)
    {
        if (carta == null)
        {
            return false;
        }

        IdCartaOficial id;
        if (gameManager != null &&
            gameManager.IdentificarCartaOficial17_5(carta, out id))
        {
            return id == IdCartaOficial.EmbargoComercial ||
                id == IdCartaOficial.RebanhoAssustado ||
                id == IdCartaOficial.LeilaoObrigatorio;
        }

        return
            carta.efeito ==
                EfeitoCartaEvento.BlefeDoVaqueiro ||
            carta.efeito ==
                EfeitoCartaEvento.InterceptacaoDeDados ||
            carta.efeito ==
                EfeitoCartaEvento.SabotagemQuimica;
    }

    bool EhCartaDefensiva(
        CartaEvento carta)
    {
        if (carta == null)
        {
            return false;
        }

        IdCartaOficial id;
        if (gameManager != null &&
            gameManager.IdentificarCartaOficial17_5(carta, out id))
        {
            return id == IdCartaOficial.HabeasCorpusRural ||
                id == IdCartaOficial.VigilanciaPecuaria;
        }

        return
            carta.efeito ==
                EfeitoCartaEvento.CercaEletricaReforcada ||
            carta.efeito ==
                EfeitoCartaEvento.CertificadoSanitario ||
            carta.efeito ==
                EfeitoCartaEvento.SeguroMaquinario;
    }

    string GetNomeTipoCarta(
        TipoCartaEvento tipo)
    {
        switch (tipo)
        {
            case TipoCartaEvento.Ofensiva:
                return "Ofensiva";

            case TipoCartaEvento.Defensiva:
                return "Defensiva";

            case TipoCartaEvento.Positiva:
                return "Positiva";

            case TipoCartaEvento.Negativa:
                return "Negativa";

            case TipoCartaEvento.Desafio:
                return "Desafio";

            case TipoCartaEvento.Neutra:
                return "Neutra";

            default:
                return tipo.ToString();
        }
    }

    public void MostrarDefesa(
        string mensagem)
    {
        if (painelMaoCartas != null)
        {
            painelMaoCartas.SetActive(
                false
            );
        }

        if (painelDefesa != null)
        {
            painelDefesa.SetActive(
                true
            );
        }

        if (textoDefesa != null)
        {
            textoDefesa.text =
                mensagem;
        }
    }

    public void UsarDefesa()
    {
        if (gameManager != null)
        {
            gameManager.ConfirmarUsoDefesa();
        }
    }

    public void NaoUsarDefesa()
    {
        if (gameManager != null)
        {
            gameManager.RecusarUsoDefesa();
        }
    }

    public void ConfirmarDefesa()
    {
        UsarDefesa();
    }

    public void RecusarDefesa()
    {
        NaoUsarDefesa();
    }

    public void FecharDefesa()
    {
        if (painelDefesa != null)
        {
            painelDefesa.SetActive(
                false
            );
        }

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
    }

    public void MostrarInterceptacao(
        string atacante,
        string alvo)
    {
        if (painelMaoCartas != null)
        {
            painelMaoCartas.SetActive(
                false
            );
        }

        if (painelInterceptacao != null)
        {
            painelInterceptacao.SetActive(
                true
            );
        }

        if (textoInterceptacao != null)
        {
            textoInterceptacao.text =
                atacante +
                " está interceptando " +
                alvo +
                ".\n\nEscolha qual estoque deseja trocar por completo:";
        }
    }

    public void TrocarLeite()
    {
        if (gameManager != null)
        {
            gameManager.ExecutarInterceptacaoLeite();
        }
    }

    public void TrocarCarne()
    {
        if (gameManager != null)
        {
            gameManager.ExecutarInterceptacaoCarne();
        }
    }

    public void CancelarInterceptacao()
    {
        if (gameManager != null)
        {
            gameManager.CancelarInterceptacao();
        }
    }

    public void FecharInterceptacao()
    {
        if (painelInterceptacao != null)
        {
            painelInterceptacao.SetActive(
                false
            );
        }

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
    }
}