using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class DadosJogador
{
    [Header("Identificação")]
    public string nome;

    [Header("Economia")]
    public int dinheiro;

    public int leite;
    public int leitePremium;

    public int carne;
    public int carnePremium;

    public int alimentacao;
    public int manejo;

    [Header("Coleções")]
    public List<AnimalDoJogador> rebanho;
    public List<Propriedade> propriedades;
    public List<CartaEvento> cartasAcao;

    [Header("Estados")]
    public bool sofreuPenalidadeFinanceira;
    public bool possuiCeleiro;
    public bool possuiInstalacao;
    public bool producaoBloqueadaProximoCiclo;

    public bool protecaoBoletimMeteorologico;

    [Header("Cartas Oficiais - Efeitos Temporários")]
    public bool descontoBlackCowdayPendente;
    public bool estiagemProximaProducao;
    public bool expansaoAgressivaPendente;
    public bool expansaoAgressivaComprouPropriedade;
    public bool metaExportacaoPendente;
    public int metaExportacaoVendas;
    public int metaExportacaoPrazoCiclo;
    public bool dobradinhaProximoDado;
    public bool geneticaPremiumProximaVenda;

    [Header("Cartas Oficiais - Etapa 17.4")]
    [Tooltip("Seca Severa: impede uma movimentação na próxima oportunidade de jogar o dado.")]
    public bool secaSeveraProximoMovimento;

    [Header("Cartas Oficiais - Ações Etapa 17.5")]
    public int embargoCredorIndex = -1;
    public int embargoProducoesRestantes;
    public bool imunidadeNemQueAVacaTussa;
    public bool protecaoQuandoAsVacasCriamAsas;
}

public class GameManagerJogo : MonoBehaviour
{
    #region Referências da interface

    [Header("Interface")]
    public Text textoEvento;
    public Text textoStatusJogador;

    #endregion

    #region Managers

    [Header("Managers")]
    public BoardManager boardManager;
    public BaralhoManager baralhoManager;

    [Header("Cartas Oficiais - Etapa 17")]
    public CatalogoCartasOficiais catalogoCartasOficiais;
    public CartasOficiaisInterativasUIManager cartasOficiaisInterativasUIManager;
    public CartaUIManager cartaUIManager;
    public TurnManager turnManager;
    public PropriedadeUIManager propriedadeUIManager;
    public MercadoUIManager mercadoUIManager;
    public EspecialUIManager especialUIManager;
    public MaoCartasUIManager maoCartasUIManager;
    public SelecaoAnimalUIManager selecaoAnimalUIManager;
    public EventosInterativosUIManager eventosInterativosUIManager;
    public InfraestruturaUIManager infraestruturaUIManager;
    public NegociacaoUIManager negociacaoUIManager;
    public FimDeJogoUIManager fimDeJogoUIManager;
    public BaralhoVisualUIManager baralhoVisualUIManager;
    public HUDJogadorUIManager hudJogadorUIManager;
    public DadoController dadoController;

    #endregion

    #region Configurações econômicas

    [Header("Início da Partida")]
    public int dinheiroInicial = 1000;

    [Range(1, 10)]
    public int animaisIniciaisPorJogador = 2;

    [Header("Economia")]
    public int subsidioSede = 200;
    public int custoReparoBeefalo = 50;

    [Header("Mercado")]
    public int precoLeite = 20;
    public int precoCarne = 30;
    public int multiplicadorPremium = 3;

    [Header("Compra de Animal")]
    [Tooltip("Preço fixo de qualquer animal comprado diretamente do maço.")]
    public int precoAnimalMaco = 200;

    [Header("Casas Especiais")]
    [Range(0, 100)]
    public int percentualMultaQuarentena = 10;

    public int bonusExposicaoAnimalComum = 50;
    public int bonusExposicaoLinhagemPura = 100;

    [Range(1, 10)]
    public int multiplicadorElite = 2;

    [Header("Cartas Positivas")]
    public int bonusLeiteSistemaEstoque = 2;
    public int bonusCarneSistemaEstoque = 2;
    public int bonusMentalidadeLucrativaPorPasto = 50;

    [Header("Cartas Negativas")]
    public int custoDegradacaoSoloPorAnimal = 30;

    [Header("Compatibilidade temporária - efeitos antigos")]
    [Tooltip("Mantido temporariamente enquanto as habilidades antigas são revisadas para o novo tabuleiro.")]
    public int bonusInstalacaoProducao = 1;

    [Header("Queda na Bolsa")]
    [Range(0, 100)]
    public int percentualQuedaBolsa = 20;

    [Header("Condições de Vitória")]
    public int patrimonioParaVitoria = 5000;
    public int linhagensPurasDiferentesParaVitoria = 4;
    public int animaisParaReiRebanho = 10;
    public int propriedadesParaMonopolioEstrutural = 7;
    public int voltasParaVelocista = 10;
    public int mesmaEspecieParaColecionador = 4;

    [Header("Regras escolhidas no Menu")]
    [SerializeField]
    private bool vitoriaEconomicaAtiva = true;

    [SerializeField]
    private bool vitoriaGeneticaAtiva = true;
    private bool vitoriaRebanhoAtiva = false;
    private bool vitoriaEstruturalAtiva = false;
    private bool vitoriaVelocistaAtiva = false;
    private bool vitoriaColecionadorAtiva = false;
    private bool corridaTempoAtiva = false;

    #endregion

    #region Dados da partida

    private DadosJogador[] jogadores;

    private enum TipoInteracaoCarta17_4
    {
        Nenhuma,
        BarganhaForcada,
        RoletaHolandesa
    }

    private TipoInteracaoCarta17_4 tipoInteracao17_4 =
        TipoInteracaoCarta17_4.Nenhuma;
    private bool aguardandoInteracaoCartaOficial = false;
    private int jogadorOrigemInteracao17_4 = -1;
    private int jogadorAlvoInteracao17_4 = -1;
    private List<int> oponentesBarganha17_4 = new List<int>();
    private int[] donosNumerosBarganha17_4 = new int[7];
    private int indiceOponenteBarganha17_4 = 0;
    private int numerosPorOponenteBarganha17_4 = 0;
    private int etapaRoleta17_4 = 0;
    private int indiceCartaDoAlvoRoleta17_4 = -1;

    private int autorLeilaoObrigatorio17_5 = -1;
    private int alvoLeilaoObrigatorio17_5 = -1;

    private int[] voltasCompletasPorJogador;

    private CartaAnimal animalPendente;
    private int jogadorCompraPendente = -1;

    private bool compraCartaVisualPendente = false;
    private int jogadorCartaVisualPendente = -1;
    private TipoBaralhoVisual tipoBaralhoVisualPendente =
        TipoBaralhoVisual.Animal;

    private Propriedade propriedadePendente;
    private int jogadorPropriedadePendente = -1;

    private int jogadorVendaPendente = -1;
    private bool animalColocadoMercadoNestaVisita = false;

    private List<OfertaAnimalMercado> ofertasMercadoCentral =
        new List<OfertaAnimalMercado>();

    private int jogadorElitePendente = -1;

    private bool[] usouCartaAcaoNesteTurno = new bool[4];

    private int atacantePendente = -1;
    private int alvoPendente = -1;

    private CartaEvento cartaAtaquePendente;
    private CartaEvento cartaDefesaPendente;

    private enum SituacaoDefesa
    {
        Nenhuma,
        BlefeDoVaqueiro,
        FocoTuberculose,
        PanePainelEletrico
    }

    private SituacaoDefesa situacaoDefesaPendente =
        SituacaoDefesa.Nenhuma;

    private int jogadorDefesaPendente = -1;

    private CartaEvento eventoNegativoPendente;

    private enum TipoSelecaoAnimal
    {
        Nenhuma,
        MarcaMistica,
        GeneticaDePonta
    }

    private TipoSelecaoAnimal tipoSelecaoAnimalPendente =
        TipoSelecaoAnimal.Nenhuma;

    private int jogadorSelecaoAnimalPendente = -1;

    private List<int> indicesAnimaisSelecao =
        new List<int>();

    private bool jogoEncerrado = false;

    private bool[] fezNegociacaoNesteTurno =
        new bool[4];

    private int jogadorNegociacaoOrigem = -1;
    private int jogadorNegociacaoAlvo = -1;

    private List<int> alvosNegociacao =
        new List<int>();

    private List<int> indicesAnimaisOrigemNegociacao =
        new List<int>();

    private List<int> indicesAnimaisAlvoNegociacao =
        new List<int>();

    private AnimalDoJogador animalOferecidoNegociacao;
    private AnimalDoJogador animalPedidoNegociacao;

    private int dinheiroOferecidoNegociacao = 0;
    private int leiteOferecidoNegociacao = 0;
    private int carneOferecidaNegociacao = 0;

    private int dinheiroPedidoNegociacao = 0;
    private int leitePedidoNegociacao = 0;
    private int carnePedidaNegociacao = 0;

    private int jogadorEventoInterativoPendente = -1;
    private CartaAnimal animalLeilaoPendente;

    private int[] lancesLeilao =
        new int[4];

    private int jogadorLanceAtual = -1;
    private int quantidadeLancesRegistrados = 0;

    private List<int> alvosMercadoClandestino =
        new List<int>();

    #endregion

    #region Inicialização

    void Start()
    {
        int quantidadeJogadores =
            Mathf.Clamp(
                ConfiguracaoPartidaGlobal
                    .quantidadeJogadores,
                2,
                4
            );

        vitoriaEconomicaAtiva =
            ConfiguracaoPartidaGlobal
                .vitoriaEconomicaAtiva;

        vitoriaGeneticaAtiva =
            ConfiguracaoPartidaGlobal
                .vitoriaGeneticaAtiva;
        vitoriaRebanhoAtiva = ConfiguracaoPartidaGlobal.vitoriaRebanhoAtiva;
        vitoriaEstruturalAtiva = ConfiguracaoPartidaGlobal.vitoriaEstruturalAtiva;
        vitoriaVelocistaAtiva = ConfiguracaoPartidaGlobal.vitoriaVelocistaAtiva;
        vitoriaColecionadorAtiva = ConfiguracaoPartidaGlobal.vitoriaColecionadorAtiva;
        corridaTempoAtiva = ConfiguracaoPartidaGlobal.corridaTempoAtiva;

        patrimonioParaVitoria = 5000;
        linhagensPurasDiferentesParaVitoria = 4;
        animaisParaReiRebanho = 10;
        propriedadesParaMonopolioEstrutural = 7;
        voltasParaVelocista = 10;
        mesmaEspecieParaColecionador = 4;

        jogadores =
            new DadosJogador[
                quantidadeJogadores
            ];
        voltasCompletasPorJogador = new int[quantidadeJogadores];

        usouCartaAcaoNesteTurno =
            new bool[
                quantidadeJogadores
            ];

        fezNegociacaoNesteTurno =
            new bool[
                quantidadeJogadores
            ];

        lancesLeilao =
            new int[
                quantidadeJogadores
            ];

        if (turnManager != null)
        {
            turnManager.ConfigurarQuantidadeJogadores(
                quantidadeJogadores
            );
        }

        for (int i = 0; i < jogadores.Length; i++)
        {
            jogadores[i] = new DadosJogador();

            jogadores[i].nome = "Jogador " + (i + 1);

            jogadores[i].dinheiro =
                dinheiroInicial;

            jogadores[i].leite = 0;
            jogadores[i].leitePremium = 0;

            jogadores[i].carne = 0;
            jogadores[i].carnePremium = 0;

            jogadores[i].alimentacao = 0;
            jogadores[i].manejo = 0;

            jogadores[i].rebanho = new List<AnimalDoJogador>();
            jogadores[i].propriedades = new List<Propriedade>();
            jogadores[i].cartasAcao = new List<CartaEvento>();

            jogadores[i].sofreuPenalidadeFinanceira = false;
            jogadores[i].possuiCeleiro = false;
            jogadores[i].possuiInstalacao = false;

            jogadores[i].producaoBloqueadaProximoCiclo = false;
            jogadores[i].protecaoBoletimMeteorologico = false;

            for (
                int a = 0;
                a < animaisIniciaisPorJogador;
                a++
            )
            {
                CartaAnimal animalInicial =
                    baralhoManager.ComprarCartaAnimal();

                if (animalInicial == null)
                {
                    break;
                }

                jogadores[i].rebanho.Add(
                    new AnimalDoJogador(
                        animalInicial
                    )
                );
            }
        }

        textoEvento.text =
            "Partida iniciada com " + quantidadeJogadores + " jogadores!\n" +
            "Regras selecionadas: " + GetResumoRegrasAtivas() + ".";

        MostrarStatusJogador(0);
    }

    #endregion

    #region Resolução das casas

    public bool ResolverCasa(int jogadorIndex, Casa casaAtual)
    {
        if (casaAtual == null)
        {
            return false;
        }

        DadosJogador jogador = jogadores[jogadorIndex];

        switch (casaAtual.tipo)
        {
            case TipoCasa.Alimentacao:
                {
                    jogador.alimentacao += 1;

                    textoEvento.text =
                        jogador.nome +
                        " caiu em Alimentação e ganhou +1 alimentação.";

                    break;
                }

            case TipoCasa.Mercado:
                {
                    jogador.dinheiro += 2;

                    textoEvento.text =
                        jogador.nome +
                        " caiu no Mercado e ganhou +2 de dinheiro.";

                    break;
                }

            case TipoCasa.Manejo:
                {
                    jogador.manejo += 1;

                    textoEvento.text =
                        jogador.nome +
                        " caiu em Manejo e melhorou a fazenda.";

                    break;
                }

            case TipoCasa.Evento:
                {
                    TipoBaralhoVisual tipoSorteado =
                        Random.Range(0, 2) == 0
                        ? TipoBaralhoVisual.Acao
                        : TipoBaralhoVisual.Efeito;

                    if (
                        PrepararBaralhoVisual(
                            jogadorIndex,
                            tipoSorteado
                        )
                    )
                    {
                        return true;
                    }

                    CartaEvento evento =
                        tipoSorteado == TipoBaralhoVisual.Acao
                        ? baralhoManager.ComprarCartaAcao()
                        : baralhoManager.ComprarCartaEfeito();

                    if (evento == null)
                    {
                        textoEvento.text =
                            "Não há cartas disponíveis neste maço de Evento.";

                        break;
                    }

                    cartaUIManager.MostrarEvento(
                        evento
                    );

                    bool aguardandoDecisaoEvento =
                        ResolverCartaEvento(
                            jogadorIndex,
                            evento
                        );

                    if (aguardandoDecisaoEvento)
                    {
                        return true;
                    }

                    break;
                }

            case TipoCasa.Desafio:
                {
                    int acerto = Random.Range(0, 2);

                    if (acerto == 0)
                    {
                        jogador.dinheiro += 3;

                        textoEvento.text =
                            jogador.nome +
                            " acertou o desafio e ganhou +3 de dinheiro.";
                    }
                    else
                    {
                        textoEvento.text =
                            jogador.nome +
                            " errou o desafio e não ganhou bônus.";
                    }

                    break;
                }

            case TipoCasa.Pasto:
            case TipoCasa.Propriedade:
                {
                    Propriedade propriedade =
                        casaAtual.GetComponent<Propriedade>();

                    if (propriedade == null)
                    {
                        if (casaAtual.tipo == TipoCasa.Pasto)
                        {
                            Debug.LogWarning(
                                casaAtual.name +
                                " ainda está usando o tipo antigo Pasto. " +
                                "Se ela for uma das propriedades do novo tabuleiro, " +
                                "mude o Tipo para Propriedade e adicione Propriedade.cs. " +
                                "Se não for propriedade, apenas atualize o Tipo da casa " +
                                "conforme o novo mapa do tabuleiro."
                            );
                        }
                        else
                        {
                            Debug.LogError(
                                casaAtual.name +
                                " está marcada como Propriedade, mas não possui o componente Propriedade."
                            );
                        }

                        break;
                    }

                    if (!propriedade.TemDono())
                    {
                        propriedadePendente =
                            propriedade;

                        jogadorPropriedadePendente =
                            jogadorIndex;

                        if (propriedadeUIManager != null)
                        {
                            propriedadeUIManager.MostrarPropriedade(
                                propriedade
                            );
                        }

                        textoEvento.text =
                            jogador.nome +
                            " pode comprar " +
                            propriedade.nomePropriedade +
                            " por $" +
                            propriedade.precoCompra +
                            ". O arrendamento é $" +
                            propriedade.arrendamentoPorAnimal +
                            " por animal.";

                        MostrarStatusJogador(
                            jogadorIndex
                        );

                        return true;
                    }

                    if (
                        propriedade.donoIndex ==
                        jogadorIndex
                    )
                    {
                        textoEvento.text =
                            jogador.nome +
                            " caiu em " +
                            propriedade.nomePropriedade +
                            ", que já é sua propriedade.";

                        break;
                    }

                    if (jogador.imunidadeNemQueAVacaTussa)
                    {
                        textoEvento.text = jogador.nome +
                            " está imune ao arrendamento de " +
                            propriedade.nomePropriedade +
                            " graças à carta Nem que a Vaca Tussa!.";
                        break;
                    }
                    DadosJogador dono =
                        jogadores[
                            propriedade.donoIndex
                        ];

                    int quantidadeAnimaisCobrados =
                        GetQuantidadeAnimaisParaCobranca(
                            jogadorIndex
                        );

                    int quantidadeJerseysIsentas =
                        ContarAnimaisComHabilidade(
                            jogadorIndex,
                            HabilidadeAnimal.PastejoLeve
                        );

                    int valorPorAnimal =
                        Mathf.Max(
                            0,
                            propriedade.arrendamentoPorAnimal
                        );

                    int valorTotalArrendamento =
                        quantidadeAnimaisCobrados *
                        valorPorAnimal;

                    int taxaPaga =
                        Mathf.Min(
                            jogador.dinheiro,
                            valorTotalArrendamento
                        );

                    jogador.dinheiro -=
                        taxaPaga;

                    dono.dinheiro +=
                        taxaPaga;

                    if (taxaPaga > 0)
                    {
                        jogador.sofreuPenalidadeFinanceira =
                            true;
                    }

                    textoEvento.text =
                        jogador.nome +
                        " caiu em " +
                        propriedade.nomePropriedade +
                        " de " +
                        dono.nome +
                        " e pagou $" +
                        taxaPaga +
                        " de arrendamento.\n" +
                        "Animais cobrados: " +
                        quantidadeAnimaisCobrados +
                        " × $" +
                        valorPorAnimal +
                        " = $" +
                        valorTotalArrendamento +
                        ".";

                    if (quantidadeJerseysIsentas > 0)
                    {
                        textoEvento.text +=
                            "\nPastejo Leve: " +
                            quantidadeJerseysIsentas +
                            " Jersey" +
                            (quantidadeJerseysIsentas > 1 ? "s" : "") +
                            " não entrou na cobrança por animal.";
                    }

                    if (taxaPaga < valorTotalArrendamento)
                    {
                        textoEvento.text +=
                            "\nO jogador não possuía dinheiro suficiente para pagar os $" +
                            valorTotalArrendamento +
                            " completos.";
                    }

                    MostrarStatusJogador(
                        jogadorIndex
                    );

                    MostrarStatusJogador(
                        propriedade.donoIndex
                    );

                    break;
                }

            case TipoCasa.CompraAnimal:
            case TipoCasa.Compra:
                {
                    jogadorCompraPendente =
                        jogadorIndex;

                    if (mercadoUIManager != null)
                    {
                        mercadoUIManager.MostrarCompraAnimal(
                            jogadorIndex,
                            precoAnimalMaco
                        );
                    }
                    else
                    {
                        EscolherCompraAnimalDoMaco();
                    }

                    textoEvento.text =
                        jogador.nome +
                        " chegou à Compra de Animal. Escolha comprar do maço por $" +
                        precoAnimalMaco +
                        " ou consultar o Mercado Central.";

                    MostrarStatusJogador(
                        jogadorIndex
                    );

                    return true;
                }

            case TipoCasa.VendaInsumos:
                {
                    jogadorVendaPendente =
                        jogadorIndex;

                    animalColocadoMercadoNestaVisita =
                        false;

                    if (mercadoUIManager != null)
                    {
                        mercadoUIManager.MostrarMercadoVenda(
                            jogadorIndex
                        );
                    }

                    textoEvento.text =
                        jogador.nome +
                        " chegou à casa de Venda. Pode vender insumos, " +
                        "vender propriedades ao banco e colocar UM animal " +
                        "no Mercado Central.";

                    return true;
                }

            case TipoCasa.Acao:
                {
                    if (
                        PrepararBaralhoVisual(
                            jogadorIndex,
                            TipoBaralhoVisual.Acao
                        )
                    )
                    {
                        return true;
                    }

                    CartaEvento cartaAcao =
                        baralhoManager.ComprarCartaAcao();

                    if (cartaAcao == null)
                    {
                        textoEvento.text =
                            "Não há cartas de Ação disponíveis no baralho.";

                        break;
                    }

                    cartaUIManager.MostrarEvento(
                        cartaAcao
                    );

                    bool aguardandoDecisaoAcao =
                        ResolverCartaEvento(
                            jogadorIndex,
                            cartaAcao
                        );

                    if (aguardandoDecisaoAcao)
                    {
                        return true;
                    }

                    break;
                }

            case TipoCasa.VantagemPenalidade:
                {
                    if (
                        PrepararBaralhoVisual(
                            jogadorIndex,
                            TipoBaralhoVisual.Efeito
                        )
                    )
                    {
                        return true;
                    }

                    CartaEvento cartaEfeito =
                        baralhoManager.ComprarCartaEfeito();

                    if (cartaEfeito == null)
                    {
                        textoEvento.text =
                            "Não há cartas de Efeito disponíveis no baralho.";

                        break;
                    }

                    cartaUIManager.MostrarEvento(
                        cartaEfeito
                    );

                    bool aguardandoDecisaoEfeito =
                        ResolverCartaEvento(
                            jogadorIndex,
                            cartaEfeito
                        );

                    if (aguardandoDecisaoEfeito)
                    {
                        return true;
                    }

                    break;
                }

            case TipoCasa.EventoFixo:
                {
                    EventoFixo eventoFixo =
                        casaAtual.GetComponent<EventoFixo>();

                    if (eventoFixo == null)
                    {
                        Debug.LogError(
                            casaAtual.name +
                            " está marcada como EventoFixo, mas não possui EventoFixo.cs."
                        );

                        break;
                    }

                    bool aguardandoInteracao =
                        AplicarEventoFixo(
                            jogadorIndex,
                            eventoFixo
                        );

                    if (aguardandoInteracao)
                    {
                        return true;
                    }

                    break;
                }

            case TipoCasa.Especial:
                {
                    CasaEspecial especial =
                        casaAtual.GetComponent<CasaEspecial>();

                    if (especial == null)
                    {
                        Debug.LogError(
                            casaAtual.name +
                            " é Especial, mas não possui o componente CasaEspecial."
                        );

                        break;
                    }

                    switch (especial.tipoEspecial)
                    {
                        case TipoCasaEspecial.Sede:
                            {
                                break;
                            }

                        case TipoCasaEspecial.ExposicaoPecuaria:
                            {
                                int bonus =
                                    CalcularBonusExposicao(jogador);

                                jogador.dinheiro += bonus;

                                textoEvento.text =
                                    jogador.nome +
                                    " participou da Exposição Pecuária e recebeu $" +
                                    bonus +
                                    " de bônus.";

                                break;
                            }

                        case TipoCasaEspecial.QuarentenaVeterinaria:
                            {
                                if (jogador.imunidadeNemQueAVacaTussa)
                                {
                                    textoEvento.text = jogador.nome +
                                        " não sofreu a Quarentena: Nem que a Vaca Tussa está ativa.";
                                    break;
                                }
                                if (ConsumirCartaOficialDaMao17_5(
                                        jogadorIndex, IdCartaOficial.HabeasCorpusRural))
                                {
                                    textoEvento.text = jogador.nome +
                                        " utilizou Habeas Corpus Rural: sem multa e sem perder o turno.";
                                    break;
                                }

                                int multa =
                                    Mathf.RoundToInt(
                                        jogador.dinheiro *
                                        (percentualMultaQuarentena / 100f)
                                    );

                                jogador.dinheiro -= multa;
                                jogador.sofreuPenalidadeFinanceira = true;

                                turnManager.BloquearProximoTurno(
                                    jogadorIndex
                                );

                                textoEvento.text =
                                    jogador.nome +
                                    " entrou em Quarentena Veterinária.\n" +
                                    "Perdeu $" +
                                    multa +
                                    " (" +
                                    percentualMultaQuarentena +
                                    "% do dinheiro) e perderá o próximo turno.";

                                break;
                            }

                        case TipoCasaEspecial.FrigorificoLaticinioElite:
                            {
                                int valorLeite =
                                    CalcularVendaLeiteElite(jogador);

                                int valorCarne =
                                    CalcularVendaCarneElite(jogador);

                                jogadorElitePendente =
                                    jogadorIndex;

                                especialUIManager.MostrarElite(
                                    jogador,
                                    valorLeite,
                                    valorCarne
                                );

                                textoEvento.text =
                                    jogador.nome +
                                    " chegou ao Frigorífico/Laticínio Elite.";

                                return true;
                            }
                    }

                    break;
                }
        }

        MostrarStatusJogador(jogadorIndex);

        return false;
    }

    #endregion

    #region Eventos Fixos do tabuleiro

    bool AplicarEventoFixo(
        int jogadorIndex,
        EventoFixo eventoFixo)
    {
        if (
            eventoFixo == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return false;
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        bool penalidadeFixa =
            eventoFixo.tipoEvento == TipoEventoFixo.QuebraMaquinario ||
            eventoFixo.tipoEvento == TipoEventoFixo.PenalidadePropriedadeMaisValiosa ||
            eventoFixo.tipoEvento == TipoEventoFixo.MultaPorAnimal;
        if (penalidadeFixa && jogador.imunidadeNemQueAVacaTussa)
        {
            textoEvento.text = jogador.nome +
                " evitou a penalidade de " + eventoFixo.tipoEvento +
                " com Nem que a Vaca Tussa!.";
            MostrarStatusJogador(jogadorIndex);
            return false;
        }

        switch (eventoFixo.tipoEvento)
        {
            case TipoEventoFixo.BoaSafra:
                {
                    jogador.dinheiro +=
                        200;

                    textoEvento.text =
                        "Boa Safra! " +
                        jogador.nome +
                        " recebeu $200 imediatamente.";

                    break;
                }

            case TipoEventoFixo.TransporteFrigorifico:
                {
                    if (boardManager == null)
                    {
                        Debug.LogError(
                            "GameManagerJogo: BoardManager não foi configurado."
                        );

                        break;
                    }

                    boardManager.MoverJogador(
                        jogadorIndex,
                        19
                    );

                    Casa destino =
                        boardManager.GetCasaAtual(
                            jogadorIndex
                        );

                    textoEvento.text =
                        jogador.nome +
                        " foi transportado diretamente para o Frigorífico/Laticínio.";

                    if (destino != null)
                    {
                        return
                            ResolverCasa(
                                jogadorIndex,
                                destino
                            );
                    }

                    break;
                }

            case TipoEventoFixo.QuebraMaquinario:
                {
                    int valorCobrado =
                        Mathf.Min(
                            jogador.dinheiro,
                            100
                        );

                    jogador.dinheiro -=
                        valorCobrado;

                    if (valorCobrado > 0)
                    {
                        jogador.sofreuPenalidadeFinanceira =
                            true;
                    }

                    textoEvento.text =
                        "Quebra de Maquinário! " +
                        jogador.nome +
                        " pagou $" +
                        valorCobrado +
                        ".";

                    if (valorCobrado < 100)
                    {
                        textoEvento.text +=
                            "\nO jogador não possuía os $100 completos.";
                    }

                    break;
                }

            case TipoEventoFixo.PenalidadePropriedadeMaisValiosa:
                {
                    Propriedade maisValiosa =
                        GetPropriedadeMaisValiosa(
                            jogador
                        );

                    if (maisValiosa == null)
                    {
                        textoEvento.text =
                            jogador.nome +
                            " não possui propriedades. A penalidade foi ignorada.";

                        break;
                    }

                    int metadeValor =
                        Mathf.CeilToInt(
                            maisValiosa.precoCompra /
                            2f
                        );

                    if (jogador.dinheiro >= metadeValor)
                    {
                        jogador.dinheiro -=
                            metadeValor;

                        jogador.sofreuPenalidadeFinanceira =
                            true;

                        textoEvento.text =
                            jogador.nome +
                            " pagou $" +
                            metadeValor +
                            " (metade do valor de " +
                            maisValiosa.nomePropriedade +
                            ").";
                    }
                    else
                    {
                        jogador.propriedades.Remove(
                            maisValiosa
                        );

                        maisValiosa.donoIndex =
                            -1;

                        jogador.sofreuPenalidadeFinanceira =
                            true;

                        textoEvento.text =
                            jogador.nome +
                            " não conseguiu pagar $" +
                            metadeValor +
                            " e perdeu a propriedade " +
                            maisValiosa.nomePropriedade +
                            ".";
                    }

                    break;
                }

            case TipoEventoFixo.MultaPorAnimal:
                {
                    int animaisCobrados =
                        GetQuantidadeAnimaisParaCobranca(
                            jogadorIndex
                        );

                    int total =
                        animaisCobrados *
                        50;

                    int valorCobrado =
                        Mathf.Min(
                            jogador.dinheiro,
                            total
                        );

                    jogador.dinheiro -=
                        valorCobrado;

                    if (valorCobrado > 0)
                    {
                        jogador.sofreuPenalidadeFinanceira =
                            true;
                    }

                    int jerseysIsentas =
                        ContarAnimaisComHabilidade(
                            jogadorIndex,
                            HabilidadeAnimal.PastejoLeve
                        );

                    textoEvento.text =
                        jogador.nome +
                        " pagou $" +
                        valorCobrado +
                        " pela multa de animais.\n" +
                        animaisCobrados +
                        " × $50 = $" +
                        total +
                        ".";

                    if (jerseysIsentas > 0)
                    {
                        textoEvento.text +=
                            "\nPastejo Leve: " +
                            jerseysIsentas +
                            " Jersey" +
                            (jerseysIsentas > 1 ? "s" : "") +
                            " não entrou na cobrança.";
                    }

                    if (valorCobrado < total)
                    {
                        textoEvento.text +=
                            "\nO jogador não possuía dinheiro suficiente para pagar tudo.";
                    }

                    break;
                }

            case TipoEventoFixo.AnimalGratis:
                {
                    CartaAnimal animalGratis =
                        baralhoManager != null
                        ? baralhoManager.ComprarCartaAnimal()
                        : null;

                    if (animalGratis == null)
                    {
                        textoEvento.text =
                            "Não há animais disponíveis no maço.";

                        break;
                    }

                    jogador.rebanho.Add(
                        new AnimalDoJogador(
                            animalGratis
                        )
                    );

                    textoEvento.text =
                        jogador.nome +
                        " recebeu gratuitamente o animal " +
                        animalGratis.nomeAnimal +
                        ".";

                    break;
                }

            case TipoEventoFixo.VoltarQuarentenaSemPunicao:
                {
                    if (boardManager == null)
                    {
                        Debug.LogError(
                            "GameManagerJogo: BoardManager não foi configurado."
                        );

                        break;
                    }

                    boardManager.MoverJogador(
                        jogadorIndex,
                        27
                    );

                    textoEvento.text =
                        jogador.nome +
                        " foi levado de volta à Quarentena Veterinária, " +
                        "mas não sofre nenhuma punição desta vez.";

                    break;
                }

            case TipoEventoFixo.BonusPorInsumo:
                {
                    int quantidadeInsumos =
                        jogador.leite +
                        jogador.leitePremium +
                        jogador.carne +
                        jogador.carnePremium;

                    int bonus =
                        quantidadeInsumos *
                        10;

                    jogador.dinheiro +=
                        bonus;

                    textoEvento.text =
                        jogador.nome +
                        " recebeu $" +
                        bonus +
                        " pelo estoque atual.\n" +
                        quantidadeInsumos +
                        " insumos × $10. Os insumos permanecem no estoque.";

                    break;
                }
        }

        MostrarStatusJogador(
            jogadorIndex
        );

        return false;
    }

    Propriedade GetPropriedadeMaisValiosa(
        DadosJogador jogador)
    {
        if (
            jogador == null ||
            jogador.propriedades == null ||
            jogador.propriedades.Count == 0
        )
        {
            return null;
        }

        Propriedade maisValiosa =
            null;

        for (int i = 0;
             i < jogador.propriedades.Count;
             i++)
        {
            Propriedade atual =
                jogador.propriedades[i];

            if (atual == null)
            {
                continue;
            }

            if (
                maisValiosa == null ||
                atual.precoCompra >
                maisValiosa.precoCompra
            )
            {
                maisValiosa =
                    atual;
            }
        }

        return maisValiosa;
    }

    #endregion

    #region Baralho visual clicável

    bool PrepararBaralhoVisual(
        int jogadorIndex,
        TipoBaralhoVisual tipo)
    {
        if (baralhoVisualUIManager == null)
        {
            Debug.LogWarning(
                "GameManagerJogo: BaralhoVisualUIManager não foi configurado. " +
                "A compra continuará pelo sistema antigo."
            );

            return false;
        }

        compraCartaVisualPendente =
            true;

        jogadorCartaVisualPendente =
            jogadorIndex;

        tipoBaralhoVisualPendente =
            tipo;

        DadosJogador jogador =
            jogadores[jogadorIndex];

        baralhoVisualUIManager.MostrarBaralho(
            tipo,
            jogador.nome
        );

        switch (tipo)
        {
            case TipoBaralhoVisual.Animal:
                textoEvento.text =
                    jogador.nome +
                    " chegou ao baralho de Animais. Clique no verso da carta para comprar.";

                break;

            case TipoBaralhoVisual.Acao:
                textoEvento.text =
                    jogador.nome +
                    " chegou ao baralho de Ação. Clique no verso da carta para comprar.";

                break;

            case TipoBaralhoVisual.Efeito:
                textoEvento.text =
                    jogador.nome +
                    " chegou ao baralho de Efeito. Clique no verso da carta para comprar.";

                break;
        }

        MostrarStatusJogador(
            jogadorIndex
        );

        return true;
    }

    public void ComprarCartaVisualPendente()
    {
        if (
            !compraCartaVisualPendente ||
            jogadorCartaVisualPendente < 0
        )
        {
            return;
        }

        int jogadorIndex =
            jogadorCartaVisualPendente;

        TipoBaralhoVisual tipo =
            tipoBaralhoVisualPendente;

        compraCartaVisualPendente =
            false;

        jogadorCartaVisualPendente =
            -1;

        if (baralhoVisualUIManager != null)
        {
            baralhoVisualUIManager.FecharBaralho();
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        if (tipo == TipoBaralhoVisual.Animal)
        {
            animalPendente =
                baralhoManager.ComprarCartaAnimal();

            if (animalPendente == null)
            {
                textoEvento.text =
                    "Não há animais disponíveis no momento.";

                FinalizarTurnoDepoisDaCartaVisual(
                    jogadorIndex
                );

                return;
            }

            jogadorCompraPendente =
                jogadorIndex;

            cartaUIManager.MostrarAnimal(
                animalPendente
            );

            textoEvento.text =
                jogador.nome +
                " revelou " +
                animalPendente.nomeAnimal +
                ". Preço a pagar: $" +
                PrecoAnimalComBlackCowday(jogadorIndex, precoAnimalMaco) +
                (jogador.descontoBlackCowdayPendente
                    ? " (Black Cowday ativo)." : ".");

            MostrarStatusJogador(
                jogadorIndex
            );

            return;
        }

        if (tipo == TipoBaralhoVisual.Acao)
        {
            CartaEvento cartaAcao =
                baralhoManager.ComprarCartaAcao();

            if (cartaAcao == null)
            {
                textoEvento.text =
                    "Não há cartas de Ação disponíveis no baralho.";

                FinalizarTurnoDepoisDaCartaVisual(
                    jogadorIndex
                );

                return;
            }

            cartaUIManager.MostrarEvento(
                cartaAcao
            );

            bool aguardandoDecisao =
                ResolverCartaEvento(
                    jogadorIndex,
                    cartaAcao
                );

            if (!aguardandoDecisao)
            {
                FinalizarTurnoDepoisDaCartaVisual(
                    jogadorIndex
                );
            }

            return;
        }

        CartaEvento cartaEfeito =
            baralhoManager.ComprarCartaEfeito();

        if (cartaEfeito == null)
        {
            textoEvento.text =
                "Não há cartas de Efeito disponíveis no baralho.";

            FinalizarTurnoDepoisDaCartaVisual(
                jogadorIndex
            );

            return;
        }

        cartaUIManager.MostrarEvento(
            cartaEfeito
        );

        bool aguardandoDecisaoEfeito =
            ResolverCartaEvento(
                jogadorIndex,
                cartaEfeito
            );

        if (!aguardandoDecisaoEfeito)
        {
            FinalizarTurnoDepoisDaCartaVisual(
                jogadorIndex
            );
        }
    }

    void FinalizarTurnoDepoisDaCartaVisual(
        int jogadorAnterior)
    {
        if (jogadorAnterior >= 0)
        {
            MostrarStatusJogador(
                jogadorAnterior
            );
        }

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );
    }

    #endregion

    #region Compra de animais

    public void EscolherCompraAnimalDoMaco()
    {
        if (jogadorCompraPendente < 0)
        {
            return;
        }

        int jogadorIndex =
            jogadorCompraPendente;

        if (mercadoUIManager != null)
        {
            mercadoUIManager.OcultarCompraAnimal();
        }

        if (
            PrepararBaralhoVisual(
                jogadorIndex,
                TipoBaralhoVisual.Animal
            )
        )
        {
            return;
        }

        animalPendente =
            baralhoManager.ComprarCartaAnimal();

        if (animalPendente == null)
        {
            textoEvento.text =
                "Não há animais disponíveis no momento.";

            FinalizarEscolhaCompraAnimal(
                jogadorIndex
            );

            return;
        }

        cartaUIManager.MostrarAnimal(
            animalPendente
        );

        textoEvento.text =
            jogadores[jogadorIndex].nome +
            " revelou " +
            animalPendente.nomeAnimal +
            ". Preço a pagar: $" +
            PrecoAnimalComBlackCowday(jogadorIndex, precoAnimalMaco) +
            (jogadores[jogadorIndex].descontoBlackCowdayPendente
                ? " (Black Cowday ativo)." : ".");
    }

    public void RecusarCasaCompraAnimal()
    {
        if (jogadorCompraPendente < 0)
        {
            return;
        }

        int jogadorAnterior =
            jogadorCompraPendente;

        textoEvento.text =
            jogadores[jogadorAnterior].nome +
            " decidiu não comprar nenhum animal.";

        if (mercadoUIManager != null)
        {
            mercadoUIManager.OcultarCompraAnimal();
        }

        FinalizarEscolhaCompraAnimal(
            jogadorAnterior
        );
    }

    void FinalizarEscolhaCompraAnimal(
        int jogadorAnterior)
    {
        jogadorCompraPendente = -1;
        animalPendente = null;

        MostrarStatusJogador(
            jogadorAnterior
        );

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
    }

    public bool ComprarOfertaMercadoCentral(
        OfertaAnimalMercado oferta)
    {
        if (
            jogadorCompraPendente < 0 ||
            oferta == null ||
            oferta.animal == null ||
            oferta.animal.carta == null ||
            !ofertasMercadoCentral.Contains(oferta)
        )
        {
            return false;
        }

        int compradorIndex =
            jogadorCompraPendente;

        if (oferta.vendedorIndex == compradorIndex)
        {
            textoEvento.text =
                "Você não pode comprar o próprio animal anunciado.";

            return false;
        }

        if (
            oferta.vendedorIndex < 0 ||
            oferta.vendedorIndex >= jogadores.Length
        )
        {
            ofertasMercadoCentral.Remove(
                oferta
            );

            return false;
        }

        DadosJogador comprador =
            jogadores[compradorIndex];

        DadosJogador vendedor =
            jogadores[oferta.vendedorIndex];

        int precoPagoComprador = PrecoAnimalComBlackCowday(
            compradorIndex, oferta.preco);
        bool usouDesconto = comprador.descontoBlackCowdayPendente;

        if (comprador.dinheiro < precoPagoComprador)
        {
            textoEvento.text =
                comprador.nome +
                " não possui $" +
                precoPagoComprador +
                " para comprar " +
                oferta.animal.carta.nomeAnimal +
                ".";

            return false;
        }

        comprador.dinheiro -= precoPagoComprador;
        comprador.descontoBlackCowdayPendente = false;

        vendedor.dinheiro += oferta.preco;

        comprador.rebanho.Add(
            oferta.animal
        );

        ofertasMercadoCentral.Remove(
            oferta
        );

        textoEvento.text =
            comprador.nome +
            " comprou " +
            oferta.animal.carta.nomeAnimal +
            " de " +
            vendedor.nome +
            " por $" + precoPagoComprador +
            (usouDesconto ? " (Black Cowday: banco pagou $" +
             (oferta.preco - precoPagoComprador) +
             "; vendedor recebeu $" + oferta.preco + ")." : ".");

        if (mercadoUIManager != null)
        {
            mercadoUIManager.OcultarCompraAnimal();
        }

        MostrarStatusJogador(
            oferta.vendedorIndex
        );

        FinalizarEscolhaCompraAnimal(
            compradorIndex
        );

        return true;
    }

    public void ComprarAnimalPendente()
    {
        if (
            animalPendente == null ||
            jogadorCompraPendente < 0
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorCompraPendente];

        int precoCobrado = PrecoAnimalComBlackCowday(
            jogadorCompraPendente, precoAnimalMaco);
        bool usouDesconto = jogador.descontoBlackCowdayPendente;
        if (jogador.dinheiro >= precoCobrado)
        {
            jogador.dinheiro -= precoCobrado;
            jogador.descontoBlackCowdayPendente = false;

            jogador.rebanho.Add(
                new AnimalDoJogador(animalPendente)
            );

            textoEvento.text =
                jogador.nome +
                " comprou " +
                animalPendente.nomeAnimal +
                " por $" +
                precoCobrado +
                (usouDesconto ? " (Black Cowday: banco pagou $" +
                 (precoAnimalMaco - precoCobrado) + ")." : ".");
        }
        else
        {
            textoEvento.text =
                jogador.nome +
                " não possui $" +
                precoCobrado +
                " para comprar " +
                animalPendente.nomeAnimal +
                ".";
        }

        FinalizarCompraAnimal();
    }

    public void RecusarAnimalPendente()
    {
        if (
            animalPendente == null ||
            jogadorCompraPendente < 0
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorCompraPendente];

        textoEvento.text =
            jogador.nome +
            " decidiu não comprar " +
            animalPendente.nomeAnimal +
            ".";

        FinalizarCompraAnimal();
    }

    void FinalizarCompraAnimal()
    {
        int jogadorAnterior =
            jogadorCompraPendente;

        cartaUIManager.FecharAnimal();

        animalPendente = null;
        jogadorCompraPendente = -1;

        if (jogadorAnterior >= 0)
        {
            MostrarStatusJogador(
                jogadorAnterior
            );
        }

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
    }

    public void AdicionarAnimal(
        int jogadorIndex,
        CartaAnimal carta)
    {
        if (carta == null)
        {
            return;
        }

        AnimalDoJogador novoAnimal =
            new AnimalDoJogador(carta);

        jogadores[jogadorIndex].rebanho.Add(
            novoAnimal
        );

        MostrarStatusJogador(jogadorIndex);
    }

    public void RemoverAnimal(
        int jogadorIndex,
        AnimalDoJogador animal)
    {
        if (animal == null)
        {
            return;
        }

        jogadores[jogadorIndex].rebanho.Remove(
            animal
        );

        MostrarStatusJogador(jogadorIndex);
    }

    #endregion

    #region Propriedades

    public void ComprarPropriedadePendente()
    {
        if (
            propriedadePendente == null ||
            jogadorPropriedadePendente < 0
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[
                jogadorPropriedadePendente
            ];

        if (
            jogador.dinheiro >=
            propriedadePendente.precoCompra
        )
        {
            jogador.dinheiro -=
                propriedadePendente.precoCompra;

            propriedadePendente.donoIndex =
                jogadorPropriedadePendente;

            jogador.propriedades.Add(
                propriedadePendente
            );

            if (jogador.expansaoAgressivaPendente)
                jogador.expansaoAgressivaComprouPropriedade = true;

            textoEvento.text =
                jogador.nome +
                " comprou " +
                propriedadePendente.nomePropriedade +
                " por $" +
                propriedadePendente.precoCompra +
                ".";
        }
        else
        {
            textoEvento.text =
                jogador.nome +
                " não possui dinheiro suficiente para comprar " +
                propriedadePendente.nomePropriedade +
                ".";
        }

        FinalizarDecisaoPropriedade();
    }

    public void RecusarPropriedadePendente()
    {
        if (
            propriedadePendente == null ||
            jogadorPropriedadePendente < 0
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[
                jogadorPropriedadePendente
            ];

        textoEvento.text =
            jogador.nome +
            " decidiu não comprar " +
            propriedadePendente.nomePropriedade +
            ".";

        FinalizarDecisaoPropriedade();
    }

    void FinalizarDecisaoPropriedade()
    {
        int jogadorAnterior =
            jogadorPropriedadePendente;

        if (propriedadeUIManager != null)
        {
            propriedadeUIManager.FecharPropriedade();
        }

        propriedadePendente =
            null;

        jogadorPropriedadePendente =
            -1;

        if (jogadorAnterior >= 0)
        {
            MostrarStatusJogador(
                jogadorAnterior
            );
        }

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
    }

    public int ContarPropriedadesDoTipo(
        int jogadorIndex,
        TipoPropriedade tipo)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length ||
            jogadores[jogadorIndex].propriedades == null
        )
        {
            return 0;
        }

        int quantidade =
            0;

        foreach (
            Propriedade propriedade
            in jogadores[jogadorIndex].propriedades
        )
        {
            if (
                propriedade != null &&
                propriedade.tipo == tipo
            )
            {
                quantidade++;
            }
        }

        return quantidade;
    }

    #endregion

    #region Status do jogador

    public void MostrarStatusJogador(int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        int totalLeite =
            jogador.leite +
            jogador.leitePremium;

        int totalCarne =
            jogador.carne +
            jogador.carnePremium;

        int patrimonio =
            CalcularPatrimonio(
                jogadorIndex
            );

        int linhagensPurasDiferentes =
            ContarLinhagensPurasDiferentes(
                jogadorIndex
            );

        if (hudJogadorUIManager != null)
        {
            hudJogadorUIManager.AtualizarHUD(
                jogador.nome,
                jogador.dinheiro,
                jogador.dinheiro,
                patrimonioParaVitoria,
                ContarAnimaisPurosAtivos(jogadorIndex),
                linhagensPurasDiferentesParaVitoria,
                totalLeite,
                jogador.leitePremium,
                totalCarne,
                jogador.carnePremium,
                jogador.rebanho.Count,
                jogador.propriedades.Count,
                jogador.cartasAcao.Count
            );
        }

        if (hudJogadorUIManager != null)
            hudJogadorUIManager.AtualizarOutrasCondicoes(
                GetProgressoCondicoesJogador(jogadorIndex)
            );

        if (textoStatusJogador != null)
        {
            textoStatusJogador.text =
                jogador.nome +
                "\nDinheiro: $" +
                jogador.dinheiro +

                "\nDinheiro (meta): $" +
                jogador.dinheiro +
                " / $" + patrimonioParaVitoria +
                "\nPatrimônio total: $" + patrimonio +
                "\nAnimais puros ativos: " +
                ContarAnimaisPurosAtivos(jogadorIndex) +
                " / " + linhagensPurasDiferentesParaVitoria +
                "\n" + GetProgressoCondicoesJogador(jogadorIndex) +

                "\nLeite: " +
                totalLeite +
                " | Premium: " +
                jogador.leitePremium +

                "\nCarne: " +
                totalCarne +
                " | Premium: " +
                jogador.carnePremium +

                "\nAnimais: " +
                jogador.rebanho.Count +
                " | Propriedades: " +
                jogador.propriedades.Count +

                "\nCartas: " +
                jogador.cartasAcao.Count;
        }

        VerificarCondicoesVitoria(
            jogadorIndex
        );
    }

    public string GetNomeJogador(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return "";
        }

        return jogadores[jogadorIndex].nome;
    }

    public List<CartaEvento> GetCartasAcaoJogador(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return new List<CartaEvento>();
        }

        return jogadores[jogadorIndex].cartasAcao;
    }

    public int GetJogadorAtualIndex()
    {
        if (turnManager == null)
        {
            return -1;
        }

        return
            turnManager.GetJogadorAtual();
    }

    public int GetQuantidadeJogadores()
    {
        if (jogadores == null)
        {
            return 0;
        }

        return
            jogadores.Length;
    }

    public bool IdentificarCartaOficial17_5(
        CartaEvento carta, out IdCartaOficial id)
    {
        id = default(IdCartaOficial);
        return catalogoCartasOficiais != null &&
            catalogoCartasOficiais.TentarIdentificar(carta, out id);
    }

    public bool PodeUsarCartaAcaoNesteTurno(
        int jogadorIndex)
    {
        if (
            usouCartaAcaoNesteTurno == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= usouCartaAcaoNesteTurno.Length
        )
        {
            return false;
        }

        return
            !usouCartaAcaoNesteTurno[
                jogadorIndex
            ];
    }


    #endregion

    #region Patrimônio e condições de vitória

    public int CalcularPatrimonio(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return 0;
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        int patrimonio =
            jogador.dinheiro;

        foreach (
            Propriedade propriedade
            in jogador.propriedades
        )
        {
            if (propriedade != null)
            {
                patrimonio +=
                    propriedade.precoCompra;
            }
        }

        foreach (
            AnimalDoJogador animal
            in jogador.rebanho
        )
        {
            if (
                animal != null &&
                animal.carta != null
            )
            {
                patrimonio +=
                    animal.carta.preco;
            }
        }

        foreach (
            OfertaAnimalMercado oferta
            in ofertasMercadoCentral
        )
        {
            if (
                oferta != null &&
                oferta.vendedorIndex == jogadorIndex &&
                oferta.animal != null &&
                oferta.animal.carta != null
            )
            {
                patrimonio +=
                    oferta.animal.carta.preco;
            }
        }

        return patrimonio;
    }

    public int ContarLinhagensPurasDiferentes(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return 0;
        }

        HashSet<string> racasPuras =
            new HashSet<string>();

        foreach (
            AnimalDoJogador animal
            in jogadores[jogadorIndex].rebanho
        )
        {
            if (
                animal == null ||
                animal.carta == null ||
                !animal.carta.linhagemPura
            )
            {
                continue;
            }

            racasPuras.Add(
                animal.carta.nomeAnimal
            );
        }

        return racasPuras.Count;
    }

    public int ContarAnimaisPurosAtivos(int jogadorIndex)
    {
        int total = 0;
        foreach (AnimalDoJogador animal in jogadores[jogadorIndex].rebanho)
            if (animal != null && animal.carta != null && animal.carta.linhagemPura)
                total++;
        return total;
    }

    public int ContarMaiorGrupoMesmaEspecie(int jogadorIndex)
    {
        Dictionary<string, int> grupos = new Dictionary<string, int>();
        int maior = 0;
        foreach (AnimalDoJogador animal in jogadores[jogadorIndex].rebanho)
        {
            if (animal == null || animal.carta == null) continue;
            string especie = animal.carta.nomeAnimal;
            if (string.IsNullOrEmpty(especie)) continue;
            if (!grupos.ContainsKey(especie)) grupos[especie] = 0;
            grupos[especie]++;
            maior = Mathf.Max(maior, grupos[especie]);
        }
        return maior;
    }

    public int GetVoltasCompletas(int jogadorIndex)
    {
        if (voltasCompletasPorJogador == null || jogadorIndex < 0 ||
            jogadorIndex >= voltasCompletasPorJogador.Length) return 0;
        return voltasCompletasPorJogador[jogadorIndex];
    }

    public void RegistrarVoltaCompleta(int jogadorIndex)
    {
        if (jogoEncerrado || voltasCompletasPorJogador == null ||
            jogadorIndex < 0 || jogadorIndex >= voltasCompletasPorJogador.Length) return;
        voltasCompletasPorJogador[jogadorIndex]++;
    }

    int ContarMetasPrincipaisAtivas()
    {
        int total = 0;
        if (vitoriaEconomicaAtiva) total++;
        if (vitoriaRebanhoAtiva) total++;
        if (vitoriaGeneticaAtiva) total++;
        if (vitoriaEstruturalAtiva) total++;
        if (vitoriaVelocistaAtiva) total++;
        if (vitoriaColecionadorAtiva) total++;
        return total;
    }

    int ContarMetasCumpridas(int jogadorIndex)
    {
        DadosJogador j = jogadores[jogadorIndex];
        int total = 0;
        if (vitoriaEconomicaAtiva && j.dinheiro >= patrimonioParaVitoria) total++;
        if (vitoriaRebanhoAtiva && j.rebanho.Count >= animaisParaReiRebanho) total++;
        if (vitoriaGeneticaAtiva && ContarAnimaisPurosAtivos(jogadorIndex) >= linhagensPurasDiferentesParaVitoria) total++;
        if (vitoriaEstruturalAtiva && j.propriedades.Count >= propriedadesParaMonopolioEstrutural) total++;
        if (vitoriaVelocistaAtiva && GetVoltasCompletas(jogadorIndex) >= voltasParaVelocista) total++;
        if (vitoriaColecionadorAtiva && ContarMaiorGrupoMesmaEspecie(jogadorIndex) >= mesmaEspecieParaColecionador) total++;
        return total;
    }

    string GetResumoRegrasAtivas()
    {
        List<string> partes = new List<string>();
        if (vitoriaEconomicaAtiva) partes.Add("Monopólio Financeiro");
        if (vitoriaRebanhoAtiva) partes.Add("Rei do Rebanho");
        if (vitoriaGeneticaAtiva) partes.Add("Rei da Genética");
        if (vitoriaEstruturalAtiva) partes.Add("Monopólio Estrutural");
        if (vitoriaVelocistaAtiva) partes.Add("Velocista");
        if (vitoriaColecionadorAtiva) partes.Add("Colecionador");
        if (corridaTempoAtiva) partes.Add("Corrida contra o Tempo (15 ciclos)");
        return string.Join(" + ", partes.ToArray());
    }

    public string GetProgressoCondicoesJogador(int jogadorIndex)
    {
        if (jogadores == null || jogadorIndex < 0 || jogadorIndex >= jogadores.Length)
            return "";

        DadosJogador j = jogadores[jogadorIndex];
        List<string> linhas = new List<string>();
        if (vitoriaEconomicaAtiva) linhas.Add("Financeiro: $" + j.dinheiro + "/$" + patrimonioParaVitoria);
        if (vitoriaRebanhoAtiva) linhas.Add("Rebanho: " + j.rebanho.Count + "/" + animaisParaReiRebanho);
        if (vitoriaGeneticaAtiva) linhas.Add("Puros: " + ContarAnimaisPurosAtivos(jogadorIndex) + "/" + linhagensPurasDiferentesParaVitoria);
        if (vitoriaEstruturalAtiva) linhas.Add("Propriedades: " + j.propriedades.Count + "/" + propriedadesParaMonopolioEstrutural);
        if (vitoriaVelocistaAtiva) linhas.Add("Voltas: " + GetVoltasCompletas(jogadorIndex) + "/" + voltasParaVelocista);
        if (vitoriaColecionadorAtiva) linhas.Add("Mesma espécie: " + ContarMaiorGrupoMesmaEspecie(jogadorIndex) + "/" + mesmaEspecieParaColecionador);
        if (corridaTempoAtiva && turnManager != null)
            linhas.Add("Ciclos completos: " + turnManager.GetCiclosCompletos() + "/" + ConfiguracaoPartidaGlobal.ciclosLimite);

        return string.Join("\n", linhas.ToArray());
    }

    void VerificarCondicoesVitoria(int jogadorIndex)
    {
        if (jogoEncerrado || jogadores == null ||
            jogadorIndex < 0 || jogadorIndex >= jogadores.Length) return;

        int metas = ContarMetasPrincipaisAtivas();
        if (metas == 0) return;

        if (ContarMetasCumpridas(jogadorIndex) < metas) return;

        EncerrarPartidaComVitoriaImediata(jogadorIndex);
    }

    void EncerrarPartidaComVitoriaImediata(int jogadorIndex)
    {
        if (jogoEncerrado) return;
        jogoEncerrado = true;
        DadosJogador vencedor = jogadores[jogadorIndex];
        string motivo = "Todas as metas selecionadas foram cumpridas";
        string resumo = GetProgressoCondicoesJogador(jogadorIndex);
        if (corridaTempoAtiva && turnManager != null)
            resumo += "\nVitória antecipada no ciclo " + turnManager.GetCicloEmAndamento() + ".";

        textoEvento.text = vencedor.nome + " venceu!\n" + motivo;
        if (fimDeJogoUIManager != null)
            fimDeJogoUIManager.MostrarResultadoPartida(vencedor.nome, motivo, resumo);
        else
            Debug.LogWarning("FimDeJogoUIManager não conectado.");
        if (dadoController != null && dadoController.botaoDado != null)
            dadoController.botaoDado.interactable = false;
    }

    public int CalcularPontuacaoTempo(int jogadorIndex)
    {
        if (jogadores == null || jogadorIndex < 0 || jogadorIndex >= jogadores.Length)
            return 0;

        DadosJogador j = jogadores[jogadorIndex];
        int pontos = Mathf.Max(0, j.dinheiro);
        foreach (AnimalDoJogador a in j.rebanho)
            if (a != null && a.carta != null) pontos += 200;
        foreach (Propriedade propriedade in j.propriedades)
            if (propriedade != null) pontos += Mathf.Max(0, propriedade.precoCompra);

        int premium = Mathf.Max(1, multiplicadorPremium);
        pontos += Mathf.Max(0, j.leite) * precoLeite;
        pontos += Mathf.Max(0, j.leitePremium) * precoLeite * premium;
        pontos += Mathf.Max(0, j.carne) * precoCarne;
        pontos += Mathf.Max(0, j.carnePremium) * precoCarne * premium;
        return pontos;
    }

    public void AoConcluirCiclo(int ciclosCompletos)
    {
        if (jogadores != null)
        {
            foreach (DadosJogador jogador in jogadores)
            {
                if (jogador != null && jogador.metaExportacaoPendente &&
                    ciclosCompletos >= jogador.metaExportacaoPrazoCiclo)
                {
                    jogador.metaExportacaoPendente = false;
                    jogador.metaExportacaoVendas = 0;
                    Debug.Log("Meta de Exportação expirada para " + jogador.nome);
                }
            }
        }

        if (!corridaTempoAtiva || jogoEncerrado ||
            ciclosCompletos < ConfiguracaoPartidaGlobal.ciclosLimite) return;
        EncerrarPartidaPorTempo();
    }

    void EncerrarPartidaPorTempo()
    {
        if (jogoEncerrado || jogadores == null || jogadores.Length == 0) return;
        jogoEncerrado = true;

        List<int> indices = new List<int>();
        for (int i = 0; i < jogadores.Length; i++) indices.Add(i);
        indices.Sort(delegate (int a, int b)
        {
            int cmp = ContarMetasCumpridas(b).CompareTo(ContarMetasCumpridas(a));
            if (cmp != 0) return cmp;
            cmp = CalcularPontuacaoTempo(b).CompareTo(CalcularPontuacaoTempo(a));
            if (cmp != 0) return cmp;
            cmp = jogadores[b].dinheiro.CompareTo(jogadores[a].dinheiro);
            if (cmp != 0) return cmp;
            return a.CompareTo(b);
        });

        int metasAtivas = ContarMetasPrincipaisAtivas();
        int vencedorIndex = indices[0];
        string motivo = "Corrida contra o Tempo: 15 ciclos completos";
        string linhas = "CLASSIFICAÇÃO FINAL\n";
        for (int pos = 0; pos < indices.Count; pos++)
        {
            int i = indices[pos];
            linhas += (pos + 1) + "º - " + jogadores[i].nome;
            if (metasAtivas > 0)
                linhas += " | Metas: " + ContarMetasCumpridas(i) + "/" + metasAtivas;
            linhas += " | " + CalcularPontuacaoTempo(i) + " pontos\n";
        }

        textoEvento.text = jogadores[vencedorIndex].nome +
            " venceu a Corrida contra o Tempo!";
        if (fimDeJogoUIManager != null)
            fimDeJogoUIManager.MostrarResultadoPartida(
                jogadores[vencedorIndex].nome, motivo, linhas
            );
        else
            Debug.LogWarning("FimDeJogoUIManager não conectado.");
        if (dadoController != null && dadoController.botaoDado != null)
            dadoController.botaoDado.interactable = false;
    }

    public bool JogoEstaEncerrado()
    {
        return jogoEncerrado;
    }

    public bool VitoriaEconomicaEstaAtiva()
    {
        return vitoriaEconomicaAtiva;
    }

    public bool VitoriaGeneticaEstaAtiva()
    {
        return vitoriaGeneticaAtiva;
    }

    #endregion

    #region Habilidades dos animais

    public bool JogadorPossuiHabilidade(
        int jogadorIndex,
        HabilidadeAnimal habilidade)
    {
        foreach (
            AnimalDoJogador animal
            in jogadores[jogadorIndex].rebanho
        )
        {
            if (
                animal != null &&
                animal.carta != null &&
                animal.carta.habilidade == habilidade
            )
            {
                return true;
            }
        }

        return false;
    }

    public int GetQuantidadeAnimaisParaCobranca(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return 0;
        }

        int quantidade = 0;

        foreach (
            AnimalDoJogador animal
            in jogadores[jogadorIndex].rebanho
        )
        {
            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (
                animal.carta.habilidade ==
                HabilidadeAnimal.PastejoLeve
            )
            {
                continue;
            }

            quantidade++;
        }

        return quantidade;
    }

    int ContarAnimaisComHabilidade(
        int jogadorIndex,
        HabilidadeAnimal habilidade)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return 0;
        }

        int quantidade = 0;

        foreach (
            AnimalDoJogador animal
            in jogadores[jogadorIndex].rebanho
        )
        {
            if (
                animal != null &&
                animal.carta != null &&
                animal.carta.habilidade == habilidade
            )
            {
                quantidade++;
            }
        }

        return quantidade;
    }

    #endregion

    #region Sede e produção

    public string ProcessarPassagemPelaSede(
        int jogadorIndex)
    {
        return ProcessarPassagemPelaSede(
            jogadorIndex,
            false
        );
    }

    public string ProcessarPassagemPelaSede(
        int jogadorIndex,
        bool parouNaSede)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        bool producaoSabotada =
            jogador.producaoBloqueadaProximoCiclo;

        if (producaoSabotada)
        {
            jogador.producaoBloqueadaProximoCiclo =
                false;
        }

        int leiteNormalProduzido = 0;
        int leitePremiumProduzido = 0;

        int carneNormalProduzida = 0;
        int carnePremiumProduzida = 0;

        int bonusLeiteInstalacao = 0;
        int bonusCarneInstalacao = 0;

        bool tevePenalidade =
            jogador.sofreuPenalidadeFinanceira;

        bool temCeleiro =
            jogador.possuiCeleiro ||
            ContarPropriedadesDoTipo(
                jogadorIndex,
                TipoPropriedade.Celeiro
            ) > 0;

        bool temInstalacao =
            jogador.possuiInstalacao ||
            ContarPropriedadesDoTipo(
                jogadorIndex,
                TipoPropriedade.Instalacao
            ) > 0;

        jogador.sofreuPenalidadeFinanceira = false;

        if (!producaoSabotada)
        {
            foreach (
                AnimalDoJogador animal
                in jogador.rebanho
            )
            {
                if (
                    animal == null ||
                    animal.carta == null
                )
                {
                    continue;
                }

                int leite =
                    animal.GetProducaoLeite();

                int carne =
                    animal.GetProducaoCarne();

                if (
                    animal.carta.habilidade ==
                    HabilidadeAnimal.MetabolismoSensivel &&
                    tevePenalidade &&
                    !jogador.protecaoQuandoAsVacasCriamAsas
                )
                {
                    leite /= 2;
                }

                if (
                    animal.carta.habilidade ==
                    HabilidadeAnimal.LeitePremium
                )
                {
                    leitePremiumProduzido +=
                        leite;
                }
                else
                {
                    leiteNormalProduzido +=
                        leite;
                }

                if (
                    animal.carta.habilidade ==
                    HabilidadeAnimal.MarmoreioSuperior &&
                    (!tevePenalidade || jogador.protecaoQuandoAsVacasCriamAsas)
                )
                {
                    carnePremiumProduzida +=
                        carne;
                }
                else
                {
                    carneNormalProduzida +=
                        carne;
                }
            }

            if (temInstalacao)
            {
                int leiteAntesDoBonus =
                    leiteNormalProduzido +
                    leitePremiumProduzido;

                int carneAntesDoBonus =
                    carneNormalProduzida +
                    carnePremiumProduzida;

                if (leiteAntesDoBonus > 0)
                {
                    bonusLeiteInstalacao =
                        bonusInstalacaoProducao;

                    leiteNormalProduzido +=
                        bonusLeiteInstalacao;
                }

                if (carneAntesDoBonus > 0)
                {
                    bonusCarneInstalacao =
                        bonusInstalacaoProducao;

                    carneNormalProduzida +=
                        bonusCarneInstalacao;
                }
            }
        }

        jogador.leite +=
            leiteNormalProduzido;

        jogador.leitePremium +=
            leitePremiumProduzido;

        jogador.carne +=
            carneNormalProduzida;

        jogador.carnePremium +=
            carnePremiumProduzida;

        bool aplicouEstiagem = jogador.estiagemProximaProducao;
        if (aplicouEstiagem)
        {
            int corteLeite = leiteNormalProduzido / 2;
            int corteLeitePremium = leitePremiumProduzido / 2;
            int corteCarne = carneNormalProduzida / 2;
            int corteCarnePremium = carnePremiumProduzida / 2;
            jogador.leite -= leiteNormalProduzido - corteLeite;
            jogador.leitePremium -= leitePremiumProduzido - corteLeitePremium;
            jogador.carne -= carneNormalProduzida - corteCarne;
            jogador.carnePremium -= carnePremiumProduzida - corteCarnePremium;
            leiteNormalProduzido = corteLeite;
            leitePremiumProduzido = corteLeitePremium;
            carneNormalProduzida = corteCarne;
            carnePremiumProduzida = corteCarnePremium;
            jogador.estiagemProximaProducao = false;
        }

        string mensagemEmbargo17_5 = "";
        if (jogador.embargoProducoesRestantes > 0)
        {
            int credorIndex = jogador.embargoCredorIndex;
            if (credorIndex >= 0 && credorIndex < jogadores.Length &&
                credorIndex != jogadorIndex)
            {
                DadosJogador credor = jogadores[credorIndex];
                int leiteEnviado = leiteNormalProduzido / 2;
                int leitePremiumEnviado = leitePremiumProduzido / 2;
                int carneEnviada = carneNormalProduzida / 2;
                int carnePremiumEnviada = carnePremiumProduzida / 2;
                jogador.leite -= leiteEnviado;
                jogador.leitePremium -= leitePremiumEnviado;
                jogador.carne -= carneEnviada;
                jogador.carnePremium -= carnePremiumEnviada;
                credor.leite += leiteEnviado;
                credor.leitePremium += leitePremiumEnviado;
                credor.carne += carneEnviada;
                credor.carnePremium += carnePremiumEnviada;
                leiteNormalProduzido -= leiteEnviado;
                leitePremiumProduzido -= leitePremiumEnviado;
                carneNormalProduzida -= carneEnviada;
                carnePremiumProduzida -= carnePremiumEnviada;
                mensagemEmbargo17_5 = "\nEmbargo: " + credor.nome +
                    " recebeu " + (leiteEnviado + leitePremiumEnviado) +
                    " Leite e " + (carneEnviada + carnePremiumEnviada) +
                    " Carne (metade da produção de " + jogador.nome + ").";
            }
            jogador.embargoProducoesRestantes--;
            if (jogador.embargoProducoesRestantes <= 0)
                jogador.embargoCredorIndex = -1;
        }

        jogador.dinheiro +=
            subsidioSede;

        int quantidadeBeefalos = 0;

        foreach (
            AnimalDoJogador animal
            in jogador.rebanho
        )
        {
            if (
                animal != null &&
                animal.carta != null &&
                animal.carta.habilidade ==
                HabilidadeAnimal.ForcaIndomavel
            )
            {
                quantidadeBeefalos++;
            }
        }

        int custoBeefalo = 0;

        if (
            quantidadeBeefalos > 0 &&
            !temCeleiro &&
            !temInstalacao &&
            !jogador.protecaoQuandoAsVacasCriamAsas
        )
        {
            int custoTotal =
                quantidadeBeefalos *
                custoReparoBeefalo;

            custoBeefalo =
                Mathf.Min(
                    jogador.dinheiro,
                    custoTotal
                );

            jogador.dinheiro -=
                custoBeefalo;

            jogador.sofreuPenalidadeFinanceira =
                true;
        }

        string resultadoExpansao = ResolverExpansaoNaSede(jogadorIndex);

        RegistrarVoltaCompleta(jogadorIndex);
        MostrarStatusJogador(jogadorIndex);

        int totalLeiteProduzido =
            leiteNormalProduzido +
            leitePremiumProduzido;

        int totalCarneProduzida =
            carneNormalProduzida +
            carnePremiumProduzida;

        string movimentoNaSede =
            parouNaSede
            ? " completou uma volta e PAROU na Sede!\n"
            : " completou uma volta e PASSOU pela Sede!\n";

        string mensagem =
            jogador.nome +
            movimentoNaSede +
            "+$" +
            subsidioSede +
            " de subsídio\n" +
            "+" +
            totalLeiteProduzido +
            " Leite\n" +
            "+" +
            totalCarneProduzida +
            " Carne";

        if (leitePremiumProduzido > 0)
        {
            mensagem +=
                "\nLeite Premium: +" +
                leitePremiumProduzido;
        }

        if (carnePremiumProduzida > 0)
        {
            mensagem +=
                "\nCarne Premium: +" +
                carnePremiumProduzida;
        }

        if (
            bonusLeiteInstalacao > 0 ||
            bonusCarneInstalacao > 0
        )
        {
            mensagem +=
                "\nInstalação de Produção: ";

            if (bonusLeiteInstalacao > 0)
            {
                mensagem +=
                    "+" +
                    bonusLeiteInstalacao +
                    " Leite";
            }

            if (
                bonusLeiteInstalacao > 0 &&
                bonusCarneInstalacao > 0
            )
            {
                mensagem +=
                    " e ";
            }

            if (bonusCarneInstalacao > 0)
            {
                mensagem +=
                    "+" +
                    bonusCarneInstalacao +
                    " Carne";
            }

            mensagem += ".";
        }

        if (producaoSabotada)
        {
            mensagem +=
                "\nProdução zerada devido a Rebanho Assustado.";
        }

        if (aplicouEstiagem)
            mensagem += "\nEstiagem: produção desta passagem reduzida pela metade.";

        if (!string.IsNullOrEmpty(resultadoExpansao))
            mensagem += "\n" + resultadoExpansao;

        if (tevePenalidade)
        {
            mensagem +=
                "\nHouve penalidade no ciclo anterior.";
        }

        if (custoBeefalo > 0)
        {
            mensagem +=
                "\n-$" +
                custoBeefalo +
                " em reparos causados pelo Beefalo.";
        }
        else if (
            quantidadeBeefalos > 0 &&
            (
                temCeleiro ||
                temInstalacao
            )
        )
        {
            mensagem +=
                "\nA infraestrutura da fazenda evitou os reparos do Beefalo.";
        }

        return mensagem + mensagemEmbargo17_5;
    }

    public void DefinirMensagemEvento(
        string mensagem)
    {
        if (textoEvento == null)
        {
            return;
        }

        textoEvento.text =
            mensagem ?? "";
    }

    public void LimparMensagemEvento()
    {
        DefinirMensagemEvento(
            ""
        );
    }

    public void AcrescentarMensagemEvento(
        string mensagem)
    {
        if (string.IsNullOrEmpty(mensagem))
        {
            return;
        }

        textoEvento.text =
            mensagem +
            "\n\n" +
            textoEvento.text;
    }

    #endregion

    #region Negociação entre jogadores

    public void AbrirNegociacaoAtual()
    {
        if (
            turnManager == null ||
            negociacaoUIManager == null
        )
        {
            return;
        }

        int jogadorAtual =
            turnManager.GetJogadorAtual();

        if (
            jogadorAtual < 0 ||
            jogadorAtual >= jogadores.Length
        )
        {
            return;
        }

        if (
            fezNegociacaoNesteTurno[
                jogadorAtual
            ]
        )
        {
            textoEvento.text =
                jogadores[jogadorAtual].nome +
                " já realizou uma proposta de negociação neste turno.";

            return;
        }

        jogadorNegociacaoOrigem =
            jogadorAtual;

        jogadorNegociacaoAlvo =
            -1;

        LimparValoresNegociacao();

        alvosNegociacao.Clear();

        List<string> nomesAlvos =
            new List<string>();

        for (int i = 0; i < jogadores.Length; i++)
        {
            if (i == jogadorAtual)
            {
                continue;
            }

            alvosNegociacao.Add(
                i
            );

            nomesAlvos.Add(
                jogadores[i].nome
            );
        }

        if (alvosNegociacao.Count == 0)
        {
            textoEvento.text =
                "Não existe outro jogador disponível para negociação.";

            LimparNegociacaoCompleta();

            return;
        }

        List<string> animaisOrigem =
            PrepararAnimaisOrigemNegociacao(
                jogadorAtual
            );

        DadosJogador origem =
            jogadores[jogadorAtual];

        negociacaoUIManager.MostrarNegociacao(
            origem.nome,
            origem.dinheiro,
            GetTotalLeite(origem),
            GetTotalCarne(origem),
            nomesAlvos,
            animaisOrigem
        );

        AtualizarAlvoNegociacao(
            0
        );

        textoEvento.text =
            origem.nome +
            " iniciou uma negociação.";
    }

    List<string> PrepararAnimaisOrigemNegociacao(
        int jogadorIndex)
    {
        indicesAnimaisOrigemNegociacao.Clear();

        List<string> nomes =
            new List<string>();

        indicesAnimaisOrigemNegociacao.Add(
            -1
        );

        nomes.Add(
            "Nenhum animal"
        );

        DadosJogador jogador =
            jogadores[jogadorIndex];

        for (int i = 0; i < jogador.rebanho.Count; i++)
        {
            AnimalDoJogador animal =
                jogador.rebanho[i];

            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            indicesAnimaisOrigemNegociacao.Add(
                i
            );

            nomes.Add(
                GetNomeAnimalNegociacao(
                    animal
                )
            );
        }

        return nomes;
    }

    public void AtualizarAlvoNegociacao(
        int indiceOpcaoAlvo)
    {
        if (
            jogadorNegociacaoOrigem < 0 ||
            indiceOpcaoAlvo < 0 ||
            indiceOpcaoAlvo >= alvosNegociacao.Count
        )
        {
            return;
        }

        jogadorNegociacaoAlvo =
            alvosNegociacao[
                indiceOpcaoAlvo
            ];

        DadosJogador alvo =
            jogadores[
                jogadorNegociacaoAlvo
            ];

        indicesAnimaisAlvoNegociacao.Clear();

        List<string> animaisAlvo =
            new List<string>();

        indicesAnimaisAlvoNegociacao.Add(
            -1
        );

        animaisAlvo.Add(
            "Nenhum animal"
        );

        for (int i = 0; i < alvo.rebanho.Count; i++)
        {
            AnimalDoJogador animal =
                alvo.rebanho[i];

            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            indicesAnimaisAlvoNegociacao.Add(
                i
            );

            animaisAlvo.Add(
                GetNomeAnimalNegociacao(
                    animal
                )
            );
        }

        negociacaoUIManager.AtualizarDadosAlvo(
            alvo.nome,
            alvo.dinheiro,
            GetTotalLeite(alvo),
            GetTotalCarne(alvo),
            animaisAlvo
        );
    }

    string GetNomeAnimalNegociacao(
        AnimalDoJogador animal)
    {
        if (
            animal == null ||
            animal.carta == null
        )
        {
            return "Animal";
        }

        string nome =
            animal.carta.nomeAnimal;

        if (animal.carta.linhagemPura)
        {
            nome += " ★";
        }

        if (animal.geneticaDePonta)
        {
            nome += " ◆";
        }

        if (animal.marcaMistica)
        {
            nome += " ✦";
        }

        return nome;
    }

    public void ProporNegociacao(
        int indiceOpcaoAlvo,
        int indiceAnimalOferecido,
        int dinheiroOferecido,
        int leiteOferecido,
        int carneOferecida,
        int indiceAnimalPedido,
        int dinheiroPedido,
        int leitePedido,
        int carnePedida)
    {
        if (
            jogadorNegociacaoOrigem < 0 ||
            jogadorNegociacaoOrigem >= jogadores.Length
        )
        {
            return;
        }

        AtualizarAlvoNegociacao(
            indiceOpcaoAlvo
        );

        if (
            jogadorNegociacaoAlvo < 0 ||
            jogadorNegociacaoAlvo >= jogadores.Length
        )
        {
            return;
        }

        if (
            dinheiroOferecido < 0 ||
            leiteOferecido < 0 ||
            carneOferecida < 0 ||
            dinheiroPedido < 0 ||
            leitePedido < 0 ||
            carnePedida < 0
        )
        {
            negociacaoUIManager.MostrarErroProposta(
                "Os valores da negociação não podem ser negativos."
            );

            return;
        }

        DadosJogador origem =
            jogadores[
                jogadorNegociacaoOrigem
            ];

        DadosJogador alvo =
            jogadores[
                jogadorNegociacaoAlvo
            ];

        AnimalDoJogador animalOferecido =
            GetAnimalSelecionadoNegociacao(
                origem,
                indicesAnimaisOrigemNegociacao,
                indiceAnimalOferecido
            );

        AnimalDoJogador animalPedido =
            GetAnimalSelecionadoNegociacao(
                alvo,
                indicesAnimaisAlvoNegociacao,
                indiceAnimalPedido
            );

        bool ofertaVazia =
            animalOferecido == null &&
            dinheiroOferecido == 0 &&
            leiteOferecido == 0 &&
            carneOferecida == 0;

        bool pedidoVazio =
            animalPedido == null &&
            dinheiroPedido == 0 &&
            leitePedido == 0 &&
            carnePedida == 0;

        if (
            ofertaVazia &&
            pedidoVazio
        )
        {
            negociacaoUIManager.MostrarErroProposta(
                "A negociação precisa possuir pelo menos um item, recurso ou valor."
            );

            return;
        }

        if (origem.dinheiro < dinheiroOferecido)
        {
            negociacaoUIManager.MostrarErroProposta(
                origem.nome +
                " não possui $" +
                dinheiroOferecido +
                " para oferecer."
            );

            return;
        }

        if (
            GetTotalLeite(origem) <
            leiteOferecido
        )
        {
            negociacaoUIManager.MostrarErroProposta(
                origem.nome +
                " não possui " +
                leiteOferecido +
                " unidades de Leite."
            );

            return;
        }

        if (
            GetTotalCarne(origem) <
            carneOferecida
        )
        {
            negociacaoUIManager.MostrarErroProposta(
                origem.nome +
                " não possui " +
                carneOferecida +
                " unidades de Carne."
            );

            return;
        }

        if (alvo.dinheiro < dinheiroPedido)
        {
            negociacaoUIManager.MostrarErroProposta(
                alvo.nome +
                " não possui $" +
                dinheiroPedido +
                " para entregar."
            );

            return;
        }

        if (
            GetTotalLeite(alvo) <
            leitePedido
        )
        {
            negociacaoUIManager.MostrarErroProposta(
                alvo.nome +
                " não possui " +
                leitePedido +
                " unidades de Leite."
            );

            return;
        }

        if (
            GetTotalCarne(alvo) <
            carnePedida
        )
        {
            negociacaoUIManager.MostrarErroProposta(
                alvo.nome +
                " não possui " +
                carnePedida +
                " unidades de Carne."
            );

            return;
        }

        animalOferecidoNegociacao =
            animalOferecido;

        animalPedidoNegociacao =
            animalPedido;

        dinheiroOferecidoNegociacao =
            dinheiroOferecido;

        leiteOferecidoNegociacao =
            leiteOferecido;

        carneOferecidaNegociacao =
            carneOferecida;

        dinheiroPedidoNegociacao =
            dinheiroPedido;

        leitePedidoNegociacao =
            leitePedido;

        carnePedidaNegociacao =
            carnePedida;

        fezNegociacaoNesteTurno[
            jogadorNegociacaoOrigem
        ] = true;

        string resumo =
            MontarResumoNegociacao(
                origem,
                alvo
            );

        negociacaoUIManager.MostrarRespostaNegociacao(
            resumo
        );

        textoEvento.text =
            origem.nome +
            " enviou uma proposta para " +
            alvo.nome +
            ".";
    }

    AnimalDoJogador GetAnimalSelecionadoNegociacao(
        DadosJogador jogador,
        List<int> mapaIndices,
        int indiceOpcao)
    {
        if (
            jogador == null ||
            mapaIndices == null ||
            indiceOpcao < 0 ||
            indiceOpcao >= mapaIndices.Count
        )
        {
            return null;
        }

        int indiceRebanho =
            mapaIndices[
                indiceOpcao
            ];

        if (indiceRebanho < 0)
        {
            return null;
        }

        if (
            indiceRebanho >= jogador.rebanho.Count
        )
        {
            return null;
        }

        return jogador.rebanho[
            indiceRebanho
        ];
    }

    string MontarResumoNegociacao(
        DadosJogador origem,
        DadosJogador alvo)
    {
        string resumo =
            alvo.nome +
            ", " +
            origem.nome +
            " propôs a seguinte negociação:\n\n";

        resumo +=
            "VOCÊ RECEBE:\n" +
            MontarItensNegociacao(
                animalOferecidoNegociacao,
                dinheiroOferecidoNegociacao,
                leiteOferecidoNegociacao,
                carneOferecidaNegociacao
            );

        resumo +=
            "\n\nVOCÊ ENTREGA:\n" +
            MontarItensNegociacao(
                animalPedidoNegociacao,
                dinheiroPedidoNegociacao,
                leitePedidoNegociacao,
                carnePedidaNegociacao
            );

        resumo +=
            "\n\nDeseja aceitar?";

        return resumo;
    }

    string MontarItensNegociacao(
        AnimalDoJogador animal,
        int dinheiro,
        int leite,
        int carne)
    {
        string texto = "";
        bool possuiItem = false;

        if (animal != null)
        {
            texto +=
                "Animal: " +
                GetNomeAnimalNegociacao(
                    animal
                );

            possuiItem = true;
        }

        if (dinheiro > 0)
        {
            if (possuiItem)
            {
                texto += "\n";
            }

            texto +=
                "Dinheiro: $" +
                dinheiro;

            possuiItem = true;
        }

        if (leite > 0)
        {
            if (possuiItem)
            {
                texto += "\n";
            }

            texto +=
                "Leite: " +
                leite;

            possuiItem = true;
        }

        if (carne > 0)
        {
            if (possuiItem)
            {
                texto += "\n";
            }

            texto +=
                "Carne: " +
                carne;

            possuiItem = true;
        }

        if (!possuiItem)
        {
            texto =
                "Nada";
        }

        return texto;
    }

    public void AceitarNegociacao()
    {
        string erro;

        if (
            !ValidarNegociacaoPendente(
                out erro
            )
        )
        {
            textoEvento.text =
                erro;

            if (negociacaoUIManager != null)
            {
                negociacaoUIManager.MostrarErroResposta(
                    erro
                );
            }

            return;
        }

        int origemIndex =
            jogadorNegociacaoOrigem;

        int alvoIndex =
            jogadorNegociacaoAlvo;

        DadosJogador origem =
            jogadores[
                origemIndex
            ];

        DadosJogador alvo =
            jogadores[
                alvoIndex
            ];

        origem.dinheiro =
            origem.dinheiro -
            dinheiroOferecidoNegociacao +
            dinheiroPedidoNegociacao;

        alvo.dinheiro =
            alvo.dinheiro -
            dinheiroPedidoNegociacao +
            dinheiroOferecidoNegociacao;

        int leiteNormalOrigem;
        int leitePremiumOrigem;

        int leiteNormalAlvo;
        int leitePremiumAlvo;

        RetirarLeiteNegociacao(
            origem,
            leiteOferecidoNegociacao,
            out leiteNormalOrigem,
            out leitePremiumOrigem
        );

        RetirarLeiteNegociacao(
            alvo,
            leitePedidoNegociacao,
            out leiteNormalAlvo,
            out leitePremiumAlvo
        );

        AdicionarLeiteNegociacao(
            alvo,
            leiteNormalOrigem,
            leitePremiumOrigem
        );

        AdicionarLeiteNegociacao(
            origem,
            leiteNormalAlvo,
            leitePremiumAlvo
        );

        int carneNormalOrigem;
        int carnePremiumOrigem;

        int carneNormalAlvo;
        int carnePremiumAlvo;

        RetirarCarneNegociacao(
            origem,
            carneOferecidaNegociacao,
            out carneNormalOrigem,
            out carnePremiumOrigem
        );

        RetirarCarneNegociacao(
            alvo,
            carnePedidaNegociacao,
            out carneNormalAlvo,
            out carnePremiumAlvo
        );

        AdicionarCarneNegociacao(
            alvo,
            carneNormalOrigem,
            carnePremiumOrigem
        );

        AdicionarCarneNegociacao(
            origem,
            carneNormalAlvo,
            carnePremiumAlvo
        );

        if (animalOferecidoNegociacao != null)
        {
            origem.rebanho.Remove(
                animalOferecidoNegociacao
            );
        }

        if (animalPedidoNegociacao != null)
        {
            alvo.rebanho.Remove(
                animalPedidoNegociacao
            );
        }

        if (animalOferecidoNegociacao != null)
        {
            alvo.rebanho.Add(
                animalOferecidoNegociacao
            );
        }

        if (animalPedidoNegociacao != null)
        {
            origem.rebanho.Add(
                animalPedidoNegociacao
            );
        }

        textoEvento.text =
            alvo.nome +
            " aceitou a proposta de " +
            origem.nome +
            ". A negociação foi concluída.";

        MostrarStatusJogador(
            origemIndex
        );

        MostrarStatusJogador(
            alvoIndex
        );

        FinalizarNegociacao(
            origemIndex
        );
    }

    public void RecusarNegociacao()
    {
        if (
            jogadorNegociacaoOrigem < 0 ||
            jogadorNegociacaoAlvo < 0
        )
        {
            return;
        }

        int origemIndex =
            jogadorNegociacaoOrigem;

        DadosJogador origem =
            jogadores[
                origemIndex
            ];

        DadosJogador alvo =
            jogadores[
                jogadorNegociacaoAlvo
            ];

        textoEvento.text =
            alvo.nome +
            " recusou a proposta de " +
            origem.nome +
            ".";

        FinalizarNegociacao(
            origemIndex
        );
    }

    public void CancelarNegociacaoAtual()
    {
        int origemIndex =
            jogadorNegociacaoOrigem;

        if (negociacaoUIManager != null)
        {
            negociacaoUIManager.FecharTodos();
        }

        LimparNegociacaoCompleta();

        if (
            origemIndex >= 0 &&
            origemIndex < jogadores.Length
        )
        {
            textoEvento.text =
                jogadores[origemIndex].nome +
                " cancelou a negociação antes de enviar a proposta.";

            MostrarStatusJogador(
                origemIndex
            );
        }
    }

    bool ValidarNegociacaoPendente(
        out string erro)
    {
        erro = "";

        if (
            jogadorNegociacaoOrigem < 0 ||
            jogadorNegociacaoOrigem >= jogadores.Length ||
            jogadorNegociacaoAlvo < 0 ||
            jogadorNegociacaoAlvo >= jogadores.Length
        )
        {
            erro =
                "A negociação não possui jogadores válidos.";

            return false;
        }

        DadosJogador origem =
            jogadores[
                jogadorNegociacaoOrigem
            ];

        DadosJogador alvo =
            jogadores[
                jogadorNegociacaoAlvo
            ];

        if (
            origem.dinheiro <
            dinheiroOferecidoNegociacao
        )
        {
            erro =
                origem.nome +
                " não possui mais o dinheiro oferecido.";

            return false;
        }

        if (
            alvo.dinheiro <
            dinheiroPedidoNegociacao
        )
        {
            erro =
                alvo.nome +
                " não possui mais o dinheiro solicitado.";

            return false;
        }

        if (
            GetTotalLeite(origem) <
            leiteOferecidoNegociacao
        )
        {
            erro =
                origem.nome +
                " não possui mais o Leite oferecido.";

            return false;
        }

        if (
            GetTotalLeite(alvo) <
            leitePedidoNegociacao
        )
        {
            erro =
                alvo.nome +
                " não possui mais o Leite solicitado.";

            return false;
        }

        if (
            GetTotalCarne(origem) <
            carneOferecidaNegociacao
        )
        {
            erro =
                origem.nome +
                " não possui mais a Carne oferecida.";

            return false;
        }

        if (
            GetTotalCarne(alvo) <
            carnePedidaNegociacao
        )
        {
            erro =
                alvo.nome +
                " não possui mais a Carne solicitada.";

            return false;
        }

        if (
            animalOferecidoNegociacao != null &&
            !origem.rebanho.Contains(
                animalOferecidoNegociacao
            )
        )
        {
            erro =
                "O animal oferecido não está mais disponível.";

            return false;
        }

        if (
            animalPedidoNegociacao != null &&
            !alvo.rebanho.Contains(
                animalPedidoNegociacao
            )
        )
        {
            erro =
                "O animal solicitado não está mais disponível.";

            return false;
        }

        return true;
    }

    void RetirarLeiteNegociacao(
        DadosJogador jogador,
        int quantidade,
        out int normal,
        out int premium)
    {
        normal =
            Mathf.Min(
                jogador.leite,
                quantidade
            );

        jogador.leite -=
            normal;

        int restante =
            quantidade -
            normal;

        premium =
            Mathf.Min(
                jogador.leitePremium,
                restante
            );

        jogador.leitePremium -=
            premium;
    }

    void AdicionarLeiteNegociacao(
        DadosJogador jogador,
        int normal,
        int premium)
    {
        jogador.leite +=
            normal;

        jogador.leitePremium +=
            premium;
    }

    void RetirarCarneNegociacao(
        DadosJogador jogador,
        int quantidade,
        out int normal,
        out int premium)
    {
        normal =
            Mathf.Min(
                jogador.carne,
                quantidade
            );

        jogador.carne -=
            normal;

        int restante =
            quantidade -
            normal;

        premium =
            Mathf.Min(
                jogador.carnePremium,
                restante
            );

        jogador.carnePremium -=
            premium;
    }

    void AdicionarCarneNegociacao(
        DadosJogador jogador,
        int normal,
        int premium)
    {
        jogador.carne +=
            normal;

        jogador.carnePremium +=
            premium;
    }

    void FinalizarNegociacao(
        int jogadorOrigemAnterior)
    {
        if (negociacaoUIManager != null)
        {
            negociacaoUIManager.FecharTodos();
        }

        LimparNegociacaoCompleta();

        if (
            jogadorOrigemAnterior >= 0 &&
            jogadorOrigemAnterior < jogadores.Length
        )
        {
            MostrarStatusJogador(
                jogadorOrigemAnterior
            );
        }
    }

    void LimparValoresNegociacao()
    {
        animalOferecidoNegociacao =
            null;

        animalPedidoNegociacao =
            null;

        dinheiroOferecidoNegociacao = 0;
        leiteOferecidoNegociacao = 0;
        carneOferecidaNegociacao = 0;

        dinheiroPedidoNegociacao = 0;
        leitePedidoNegociacao = 0;
        carnePedidaNegociacao = 0;
    }

    void LimparNegociacaoCompleta()
    {
        jogadorNegociacaoOrigem =
            -1;

        jogadorNegociacaoAlvo =
            -1;

        alvosNegociacao.Clear();

        indicesAnimaisOrigemNegociacao.Clear();
        indicesAnimaisAlvoNegociacao.Clear();

        LimparValoresNegociacao();
    }

    #endregion

    #region Infraestrutura da fazenda

    public void AbrirInfraestruturaAtual()
    {
        if (
            turnManager == null ||
            infraestruturaUIManager == null
        )
        {
            return;
        }

        int jogadorIndex =
            turnManager.GetJogadorAtual();

        if (
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return;
        }

        AtualizarPainelInfraestrutura(
            jogadorIndex
        );
    }

    public void ComprarCeleiroAtual()
    {
        if (textoEvento != null)
        {
            textoEvento.text =
                "O Celeiro agora é uma propriedade do tabuleiro. " +
                "Ele só pode ser comprado ao parar em uma casa Celeiro sem dono.";
        }
    }

    public void ComprarInstalacaoAtual()
    {
        if (textoEvento != null)
        {
            textoEvento.text =
                "A Instalação agora é uma propriedade do tabuleiro. " +
                "Ela só pode ser comprada ao parar em uma casa Instalação sem dono.";
        }
    }

    void AtualizarPainelInfraestrutura(
        int jogadorIndex)
    {
        if (
            infraestruturaUIManager == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        string resumoRebanho =
            MontarResumoRebanhoFazenda(
                jogador
            );

        string resumoPropriedades =
            MontarResumoPropriedadesFazenda(
                jogador
            );

        string resumoEfeitos =
            MontarResumoEfeitosFazenda(
                jogador
            );

        int patrimonio =
            CalcularPatrimonio(
                jogadorIndex
            );

        int linhagens =
            ContarLinhagensPurasDiferentes(
                jogadorIndex
            );

        infraestruturaUIManager.MostrarInfraestrutura(
            jogador.nome,
            jogador.dinheiro,
            patrimonio,
            patrimonioParaVitoria,
            linhagens,
            linhagensPurasDiferentesParaVitoria,
            resumoRebanho,
            resumoPropriedades,
            resumoEfeitos
        );
    }

    string MontarResumoRebanhoFazenda(
        DadosJogador jogador)
    {
        if (
            jogador == null ||
            jogador.rebanho == null ||
            jogador.rebanho.Count == 0
        )
        {
            return
                "Nenhum animal no rebanho.";
        }

        string texto =
            "";

        for (int i = 0;
             i < jogador.rebanho.Count;
             i++)
        {
            AnimalDoJogador animal =
                jogador.rebanho[i];

            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (!string.IsNullOrEmpty(texto))
            {
                texto +=
                    "\n";
            }

            texto +=
                "• " +
                animal.carta.nomeAnimal;

            if (animal.carta.linhagemPura)
            {
                texto +=
                    " [Linhagem Pura]";
            }

            if (animal.geneticaDePonta)
            {
                texto +=
                    " [Genética de Ponta]";
            }

            if (animal.marcaMistica)
            {
                texto +=
                    " [Marca Mística]";
            }

            int leite =
                animal.GetProducaoLeite();

            int carne =
                animal.GetProducaoCarne();

            if (
                leite > 0 ||
                carne > 0
            )
            {
                texto +=
                    "\n   Produção: ";

                bool colocouRecurso =
                    false;

                if (leite > 0)
                {
                    texto +=
                        leite +
                        " Leite";

                    colocouRecurso =
                        true;
                }

                if (carne > 0)
                {
                    if (colocouRecurso)
                    {
                        texto +=
                            " | ";
                    }

                    texto +=
                        carne +
                        " Carne";
                }
            }
        }

        if (string.IsNullOrEmpty(texto))
        {
            return
                "Nenhum animal no rebanho.";
        }

        return texto;
    }

    string MontarResumoPropriedadesFazenda(
        DadosJogador jogador)
    {
        if (
            jogador == null ||
            jogador.propriedades == null ||
            jogador.propriedades.Count == 0
        )
        {
            return
                "Nenhuma propriedade adquirida.";
        }

        string texto =
            "";

        for (int i = 0;
             i < jogador.propriedades.Count;
             i++)
        {
            Propriedade propriedade =
                jogador.propriedades[i];

            if (propriedade == null)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(texto))
            {
                texto +=
                    "\n";
            }

            texto +=
                "• " +
                propriedade.nomePropriedade +
                " [" +
                propriedade.GetNomeTipo() +
                "] | Compra: $" +
                propriedade.precoCompra +
                " | Arrendamento: $" +
                propriedade.arrendamentoPorAnimal +
                " por animal";
        }

        if (string.IsNullOrEmpty(texto))
        {
            return
                "Nenhuma propriedade adquirida.";
        }

        return texto;
    }

    string MontarResumoEfeitosFazenda(
        DadosJogador jogador)
    {
        if (jogador == null)
        {
            return
                "Nenhum efeito ativo.";
        }

        string texto =
            "";

        if (jogador.protecaoBoletimMeteorologico)
        {
            texto +=
                "• Boletim Meteorológico: ATIVO";
        }

        if (jogador.producaoBloqueadaProximoCiclo)
        {
            if (!string.IsNullOrEmpty(texto))
            {
                texto +=
                    "\n";
            }

            texto +=
                "• Rebanho Assustado: próxima produção na Sede bloqueada";
        }

        if (jogador.descontoBlackCowdayPendente)
            texto += "\n• Black Cowday: desconto de 50% na próxima compra de animal";
        if (jogador.estiagemProximaProducao)
            texto += "\n• Estiagem: próxima produção da Sede pela metade";
        if (jogador.expansaoAgressivaPendente)
            texto += jogador.expansaoAgressivaComprouPropriedade
                ? "\n• Expansão Agressiva: compra realizada, receberá $150 na Sede"
                : "\n• Expansão Agressiva: compre propriedade antes da Sede";
        if (jogador.metaExportacaoPendente)
            texto += "\n• Meta de Exportação: $" + jogador.metaExportacaoVendas +
                "/$150 até o ciclo " + jogador.metaExportacaoPrazoCiclo;
        if (jogador.dobradinhaProximoDado)
            texto += "\n• Dobradinha: 2 dados na próxima jogada";
        if (jogador.geneticaPremiumProximaVenda)
            texto += "\n• Genética Premium: próxima venda de insumos ×3";
        if (jogador.secaSeveraProximoMovimento)
            texto += "\n• Seca Severa: próximo movimento de dado bloqueado";

        if (jogador.embargoProducoesRestantes > 0)
            texto += "\n• Embargo Comercial: " +
                jogador.embargoProducoesRestantes +
                " produção(ões) pendente(s) para " +
                GetNomeJogador(jogador.embargoCredorIndex);
        if (jogador.imunidadeNemQueAVacaTussa)
            texto += "\n• Nem que a Vaca Tussa!: proteção ativa";
        if (jogador.protecaoQuandoAsVacasCriamAsas)
            texto += "\n• Quando as Vacas Criarem Asas: habilidades negativas suspensas";

        if (jogador.sofreuPenalidadeFinanceira)
        {
            if (!string.IsNullOrEmpty(texto))
            {
                texto +=
                    "\n";
            }

            texto +=
                "• Penalidade financeira registrada neste ciclo";
        }

        if (string.IsNullOrEmpty(texto))
        {
            texto =
                "Nenhum efeito ativo.";
        }

        return texto;
    }

    #endregion

    #region Mercado

    int CalcularValorEstoque(
        DadosJogador jogador)
    {
        int valor = 0;

        valor +=
            jogador.leite *
            precoLeite;

        valor +=
            jogador.leitePremium *
            precoLeite *
            multiplicadorPremium;

        valor +=
            jogador.carne *
            precoCarne;

        valor +=
            jogador.carnePremium *
            precoCarne *
            multiplicadorPremium;

        return valor;
    }

    public int GetValorEstoqueProximaVenda(int jogadorIndex)
    {
        int valorBase = GetValorEstoqueJogador(jogadorIndex);
        if (jogadores == null || jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length) return 0;
        return jogadores[jogadorIndex].geneticaPremiumProximaVenda
            ? valorBase * 3 : valorBase;
    }

    public int GetPrecoAnimalMacoParaJogador(int jogadorIndex)
    {
        return PrecoAnimalComBlackCowday(jogadorIndex, precoAnimalMaco);
    }

    public int GetPrecoOfertaAnimalParaJogador(int jogadorIndex, int precoOferta)
    {
        return PrecoAnimalComBlackCowday(jogadorIndex, precoOferta);
    }

    public bool TemBlackCowday(int jogadorIndex)
    {
        return jogadores != null && jogadorIndex >= 0 &&
               jogadorIndex < jogadores.Length &&
               jogadores[jogadorIndex].descontoBlackCowdayPendente;
    }

    public bool TemGeneticaPremium(int jogadorIndex)
    {
        return jogadores != null && jogadorIndex >= 0 &&
               jogadorIndex < jogadores.Length &&
               jogadores[jogadorIndex].geneticaPremiumProximaVenda;
    }

    public int GetValorEstoqueJogador(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return 0;
        }

        return
            CalcularValorEstoque(
                jogadores[jogadorIndex]
            );
    }

    public string GetResumoEstoqueMercado(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length
        )
        {
            return "Estoque indisponível.";
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        return
            "Leite: " + jogador.leite +
            " | Premium: " + jogador.leitePremium +
            "\nCarne: " + jogador.carne +
            " | Premium: " + jogador.carnePremium;
    }

    public List<AnimalDoJogador> GetAnimaisJogadorParaMercado(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length ||
            jogadores[jogadorIndex].rebanho == null
        )
        {
            return new List<AnimalDoJogador>();
        }

        return
            new List<AnimalDoJogador>(
                jogadores[jogadorIndex].rebanho
            );
    }

    public List<Propriedade> GetPropriedadesJogadorParaVenda(
        int jogadorIndex)
    {
        if (
            jogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length ||
            jogadores[jogadorIndex].propriedades == null
        )
        {
            return new List<Propriedade>();
        }

        return
            new List<Propriedade>(
                jogadores[jogadorIndex].propriedades
            );
    }

    public List<OfertaAnimalMercado> GetOfertasMercadoCentral(
        int compradorIndex)
    {
        List<OfertaAnimalMercado> resultado =
            new List<OfertaAnimalMercado>();

        for (int i = 0;
             i < ofertasMercadoCentral.Count;
             i++)
        {
            OfertaAnimalMercado oferta =
                ofertasMercadoCentral[i];

            if (
                oferta == null ||
                oferta.animal == null ||
                oferta.animal.carta == null ||
                oferta.vendedorIndex == compradorIndex
            )
            {
                continue;
            }

            resultado.Add(
                oferta
            );
        }

        return resultado;
    }

    public bool JaColocouAnimalMercadoNestaVisita()
    {
        return
            animalColocadoMercadoNestaVisita;
    }

    public void VenderEstoquePendente()
    {
        if (jogadorVendaPendente < 0)
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorVendaPendente];

        int valorBase = CalcularValorEstoque(jogador);
        bool temGeneticaPremium = jogador.geneticaPremiumProximaVenda;
        int valorVenda = temGeneticaPremium ? valorBase * 3 : valorBase;

        if (valorVenda <= 0)
        {
            textoEvento.text =
                jogador.nome +
                " não possui insumos para vender.";

            if (mercadoUIManager != null)
            {
                mercadoUIManager.AtualizarMercadoVenda();
            }

            return;
        }

        jogador.dinheiro += valorVenda;
        if (temGeneticaPremium)
            jogador.geneticaPremiumProximaVenda = false;
        string mensagemMeta = RegistrarVendaMetaExportacao(
            jogadorVendaPendente, valorVenda);

        jogador.leite = 0;
        jogador.leitePremium = 0;
        jogador.carne = 0;
        jogador.carnePremium = 0;

        textoEvento.text =
            jogador.nome +
            " vendeu todos os insumos ao banco por $" +
            valorVenda +
            (temGeneticaPremium ? " (Genética Premium: venda ×3)." : ".") +
            mensagemMeta +
            " O jogador ainda pode usar as outras opções da casa de Venda.";

        MostrarStatusJogador(
            jogadorVendaPendente
        );

        if (mercadoUIManager != null)
        {
            mercadoUIManager.AtualizarMercadoVenda();
        }
    }

    public bool ColocarAnimalNoMercadoCentral(
        int indiceAnimal,
        int precoDefinido)
    {
        if (jogadorVendaPendente < 0)
        {
            return false;
        }

        DadosJogador jogador =
            jogadores[jogadorVendaPendente];

        if (animalColocadoMercadoNestaVisita)
        {
            textoEvento.text =
                "Nesta visita à casa de Venda, já foi colocado um animal no Mercado Central.";

            return false;
        }

        if (precoDefinido <= 0)
        {
            textoEvento.text =
                "Defina um preço maior que zero para o animal.";

            return false;
        }

        if (
            indiceAnimal < 0 ||
            indiceAnimal >= jogador.rebanho.Count
        )
        {
            return false;
        }

        AnimalDoJogador animal =
            jogador.rebanho[indiceAnimal];

        if (
            animal == null ||
            animal.carta == null
        )
        {
            return false;
        }

        jogador.rebanho.RemoveAt(
            indiceAnimal
        );

        OfertaAnimalMercado oferta =
            new OfertaAnimalMercado(
                jogadorVendaPendente,
                animal,
                precoDefinido
            );

        ofertasMercadoCentral.Add(
            oferta
        );

        animalColocadoMercadoNestaVisita =
            true;

        textoEvento.text =
            jogador.nome +
            " colocou " +
            animal.carta.nomeAnimal +
            " no Mercado Central por $" +
            precoDefinido +
            ".";

        MostrarStatusJogador(
            jogadorVendaPendente
        );

        if (mercadoUIManager != null)
        {
            mercadoUIManager.AtualizarMercadoVenda();
        }

        return true;
    }

    public bool VenderPropriedadeAoBanco(
        int indicePropriedade)
    {
        if (jogadorVendaPendente < 0)
        {
            return false;
        }

        DadosJogador jogador =
            jogadores[jogadorVendaPendente];

        if (
            indicePropriedade < 0 ||
            indicePropriedade >= jogador.propriedades.Count
        )
        {
            return false;
        }

        Propriedade propriedade =
            jogador.propriedades[indicePropriedade];

        if (propriedade == null)
        {
            return false;
        }

        int valor =
            propriedade.precoCompra;

        jogador.propriedades.RemoveAt(
            indicePropriedade
        );

        propriedade.donoIndex =
            -1;

        jogador.dinheiro +=
            valor;

        textoEvento.text =
            jogador.nome +
            " vendeu " +
            propriedade.nomePropriedade +
            " ao banco por $" +
            valor +
            ". A propriedade voltou a ficar disponível para compra.";

        MostrarStatusJogador(
            jogadorVendaPendente
        );

        if (mercadoUIManager != null)
        {
            mercadoUIManager.AtualizarMercadoVenda();
        }

        return true;
    }

    public void FecharMercadoSemVender()
    {
        if (jogadorVendaPendente < 0)
        {
            if (mercadoUIManager != null)
            {
                mercadoUIManager.OcultarMercadoVenda();
            }

            if (dadoController != null)
            {
                dadoController.TentarLiberarDado();
            }

            return;
        }

        int jogadorAnterior =
            jogadorVendaPendente;

        DadosJogador jogador =
            jogadores[jogadorAnterior];

        textoEvento.text =
            jogador.nome +
            " encerrou suas operações na casa de Venda.";

        jogadorVendaPendente =
            -1;

        animalColocadoMercadoNestaVisita =
            false;

        if (mercadoUIManager != null)
        {
            mercadoUIManager.OcultarMercadoVenda();
        }

        MostrarStatusJogador(
            jogadorAnterior
        );

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
    }

    #endregion

    #region Cantos especiais

    int CalcularBonusExposicao(
        DadosJogador jogador)
    {
        int bonus = 0;

        foreach (
            AnimalDoJogador animal
            in jogador.rebanho
        )
        {
            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (animal.carta.linhagemPura)
            {
                bonus +=
                    bonusExposicaoLinhagemPura;
            }
            else
            {
                bonus +=
                    bonusExposicaoAnimalComum;
            }
        }

        return bonus;
    }

    int CalcularVendaLeiteElite(
        DadosJogador jogador)
    {
        int valor = 0;

        valor +=
            jogador.leite *
            precoLeite *
            multiplicadorElite;

        valor +=
            jogador.leitePremium *
            precoLeite *
            multiplicadorPremium;

        return valor;
    }

    int CalcularVendaCarneElite(
        DadosJogador jogador)
    {
        int valor = 0;

        valor +=
            jogador.carne *
            precoCarne *
            multiplicadorElite;

        valor +=
            jogador.carnePremium *
            precoCarne *
            multiplicadorPremium *
            multiplicadorElite;

        return valor;
    }

    public void VenderLeiteElite()
    {
        if (jogadorElitePendente < 0)
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorElitePendente];

        int jogadorIndex = jogadorElitePendente;
        bool bonusGenetica = jogador.geneticaPremiumProximaVenda;
        int valorNormal = jogador.leite * precoLeite +
            jogador.leitePremium * precoLeite * multiplicadorPremium;
        int valor = bonusGenetica && valorNormal > 0
            ? valorNormal * 3 : CalcularVendaLeiteElite(jogador);
        if (valor > 0 && bonusGenetica)
            jogador.geneticaPremiumProximaVenda = false;

        jogador.dinheiro += valor;
        string mensagemMeta = RegistrarVendaMetaExportacao(jogadorIndex, valor);

        jogador.leite = 0;
        jogador.leitePremium = 0;

        textoEvento.text =
            jogador.nome +
            " vendeu todo o leite no Laticínio Elite por $" +
            valor +
            (bonusGenetica && valor > 0
                ? " (Genética Premium ×3, sem bônus Elite)." : ".") +
            mensagemMeta;

        FinalizarElite();
    }

    public void VenderCarneElite()
    {
        if (jogadorElitePendente < 0)
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorElitePendente];

        int jogadorIndex = jogadorElitePendente;
        bool bonusGenetica = jogador.geneticaPremiumProximaVenda;
        int valorNormal = jogador.carne * precoCarne +
            jogador.carnePremium * precoCarne * multiplicadorPremium;
        int valor = bonusGenetica && valorNormal > 0
            ? valorNormal * 3 : CalcularVendaCarneElite(jogador);
        if (valor > 0 && bonusGenetica)
            jogador.geneticaPremiumProximaVenda = false;

        jogador.dinheiro += valor;
        string mensagemMeta = RegistrarVendaMetaExportacao(jogadorIndex, valor);

        jogador.carne = 0;
        jogador.carnePremium = 0;

        textoEvento.text =
            jogador.nome +
            " vendeu toda a carne no Frigorífico Elite por $" +
            valor +
            (bonusGenetica && valor > 0
                ? " (Genética Premium ×3, sem bônus Elite)." : ".") +
            mensagemMeta;

        FinalizarElite();
    }

    public void RecusarVendaElite()
    {
        if (jogadorElitePendente < 0)
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorElitePendente];

        textoEvento.text =
            jogador.nome +
            " decidiu não vender seus produtos no estabelecimento Elite.";

        FinalizarElite();
    }

    void FinalizarElite()
    {
        int jogadorAnterior =
            jogadorElitePendente;

        especialUIManager.FecharElite();

        jogadorElitePendente = -1;

        if (jogadorAnterior >= 0)
        {
            MostrarStatusJogador(
                jogadorAnterior
            );
        }

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );
    }

    #endregion

    #region Cartas de evento - compra e resolução

    bool ResolverCartaEvento(
        int jogadorIndex,
        CartaEvento carta)
    {
        if (carta == null)
        {
            return false;
        }

        DadosJogador jogador =
            jogadores[jogadorIndex];

        if (
            carta.grupo ==
            GrupoCartaEvento.Acao
        )
        {
            jogador.cartasAcao.Add(
                carta
            );

            textoEvento.text =
                jogador.nome +
                " recebeu a carta de Ação: " +
                carta.titulo +
                ".";

            MostrarStatusJogador(
                jogadorIndex
            );

            return false;
        }

        return AplicarCartaEfeito(
            jogadorIndex,
            carta
        );
    }

    bool AplicarCartaEfeito(
        int jogadorIndex,
        CartaEvento carta)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        IdCartaOficial idRevisao17_6;
        bool cartaIdentificada17_6 = IdentificarCartaOficial17_5(
            carta, out idRevisao17_6);
        bool impostoGlobal17_6 = cartaIdentificada17_6 &&
            idRevisao17_6 == IdCartaOficial.ImpostoSobreRiqueza;
        bool oscilacaoNegativa17_6 = cartaIdentificada17_6 &&
            idRevisao17_6 == IdCartaOficial.OscilacaoDeMercado &&
            jogador.rebanho != null && jogador.rebanho.Count >= 3;
        bool efeitoNegativo17_6 = !impostoGlobal17_6 &&
            (carta.tipo == TipoCartaEvento.Negativa ||
             oscilacaoNegativa17_6);

        if (efeitoNegativo17_6 &&
            BloquearEfeitoNegativo17_5(jogadorIndex, carta))
        {
            MostrarStatusJogador(jogadorIndex);
            return false;
        }

        if (
            efeitoNegativo17_6 &&
            jogador.protecaoBoletimMeteorologico
        )
        {
            jogador.protecaoBoletimMeteorologico =
                false;

            textoEvento.text =
                jogador.nome +
                " estava preparado pelo Boletim Meteorológico e anulou o efeito de " +
                carta.titulo +
                ".";

            MostrarStatusJogador(
                jogadorIndex
            );

            return false;
        }

        aguardandoInteracaoCartaOficial = false;
        if (TentarResolverCartaOficialEtapa17_2(jogadorIndex, carta))
        {
            for (int indice = 0; indice < jogadores.Length; indice++)
            {
                if (indice != jogadorIndex)
                    MostrarStatusJogador(indice);
            }
            MostrarStatusJogador(jogadorIndex);
            return aguardandoInteracaoCartaOficial;
        }

        switch (carta.efeito)
        {
            case EfeitoCartaEvento.GeneticaDePonta:
                {
                    bool aguardandoEscolha =
                        TentarAplicarGeneticaDePonta(
                            jogadorIndex,
                            carta
                        );

                    if (aguardandoEscolha)
                    {
                        return true;
                    }

                    break;
                }

            case EfeitoCartaEvento.SistemaDeEstoqueEficiente:
                {
                    jogador.leite +=
                        bonusLeiteSistemaEstoque;

                    jogador.carne +=
                        bonusCarneSistemaEstoque;

                    textoEvento.text =
                        jogador.nome +
                        " ativou Sistema de Estoque Eficiente e recuperou +" +
                        bonusLeiteSistemaEstoque +
                        " Leite e +" +
                        bonusCarneSistemaEstoque +
                        " Carne.";

                    break;
                }

            case EfeitoCartaEvento.BoletimMeteorologico:
                {
                    jogador.protecaoBoletimMeteorologico =
                        true;

                    textoEvento.text =
                        jogador.nome +
                        " recebeu um Boletim Meteorológico e estará protegido contra o próximo evento negativo.";

                    break;
                }

            case EfeitoCartaEvento.MentalidadeLucrativa:
                {
                    int quantidadePastos =
                        ContarPropriedadesDoTipo(
                            jogadorIndex,
                            TipoPropriedade.Pasto
                        );

                    int bonus =
                        quantidadePastos *
                        bonusMentalidadeLucrativaPorPasto;

                    jogador.dinheiro +=
                        bonus;

                    textoEvento.text =
                        jogador.nome +
                        " recebeu $" +
                        bonus +
                        " por possuir " +
                        quantidadePastos +
                        " Pasto" +
                        (quantidadePastos == 1 ? "." : "s.");

                    break;
                }

            case EfeitoCartaEvento.DegradacaoDoSolo:
                {
                    int animaisCobrados =
                        GetQuantidadeAnimaisParaCobranca(
                            jogadorIndex
                        );

                    int custo =
                        animaisCobrados *
                        custoDegradacaoSoloPorAnimal;

                    int valorPago =
                        Mathf.Min(
                            jogador.dinheiro,
                            custo
                        );

                    jogador.dinheiro -=
                        valorPago;

                    jogador.sofreuPenalidadeFinanceira =
                        true;

                    textoEvento.text =
                        jogador.nome +
                        " sofreu Degradação do Solo e pagou $" +
                        valorPago +
                        ".";

                    break;
                }

            case EfeitoCartaEvento.FocoDeTuberculoseBovina:
                {
                    bool aguardandoDefesa =
                        TentarAplicarTuberculose(
                            jogadorIndex,
                            carta
                        );

                    if (aguardandoDefesa)
                    {
                        return true;
                    }

                    break;
                }

            case EfeitoCartaEvento.QuedaNaBolsa:
                {
                    int perda =
                        Mathf.RoundToInt(
                            jogador.dinheiro *
                            (percentualQuedaBolsa / 100f)
                        );

                    perda =
                        Mathf.Min(
                            jogador.dinheiro,
                            perda
                        );

                    jogador.dinheiro -=
                        perda;

                    jogador.sofreuPenalidadeFinanceira =
                        true;

                    textoEvento.text =
                        jogador.nome +
                        " sofreu uma Queda na Bolsa e perdeu $" +
                        perda +
                        " (" +
                        percentualQuedaBolsa +
                        "% do dinheiro atual).";

                    break;
                }

            case EfeitoCartaEvento.PaneNoPainelEletrico:
                {
                    bool aguardandoDefesa =
                        TentarAplicarPaneEletrica(
                            jogadorIndex,
                            carta
                        );

                    if (aguardandoDefesa)
                    {
                        return true;
                    }

                    break;
                }

            case EfeitoCartaEvento.MarcaMistica:
                {
                    bool aguardandoEscolha =
                        TentarAplicarMarcaMistica(
                            jogadorIndex,
                            carta
                        );

                    if (aguardandoEscolha)
                    {
                        return true;
                    }

                    break;
                }

            case EfeitoCartaEvento.AllInNoLeilao:
                {
                    bool aguardandoLeilao =
                        IniciarAllInNoLeilao(
                            jogadorIndex
                        );

                    if (aguardandoLeilao)
                    {
                        return true;
                    }

                    break;
                }

            case EfeitoCartaEvento.MercadoClandestino:
                {
                    bool aguardandoTroca =
                        IniciarMercadoClandestino(
                            jogadorIndex
                        );

                    if (aguardandoTroca)
                    {
                        return true;
                    }

                    break;
                }

            default:
                {
                    textoEvento.text =
                        jogador.nome +
                        " recebeu o efeito: " +
                        carta.titulo +
                        ".";

                    break;
                }
        }

        MostrarStatusJogador(
            jogadorIndex
        );

        return false;
    }

    #endregion

    #region Cartas Oficiais - Etapa 17.3 (temporários)

    int PrecoAnimalComBlackCowday(int jogadorIndex, int precoOriginal)
    {
        if (jogadores == null || jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length) return precoOriginal;
        if (!jogadores[jogadorIndex].descontoBlackCowdayPendente)
            return precoOriginal;
        return (Mathf.Max(0, precoOriginal) + 1) / 2;
    }

    string ResolverExpansaoNaSede(int jogadorIndex)
    {
        DadosJogador jogador = jogadores[jogadorIndex];
        if (!jogador.expansaoAgressivaPendente) return "";
        bool comprou = jogador.expansaoAgressivaComprouPropriedade;
        jogador.expansaoAgressivaPendente = false;
        jogador.expansaoAgressivaComprouPropriedade = false;
        if (comprou)
        {
            jogador.dinheiro += 150;
            return "Expansão Agressiva cumprida: +$150 de cashback.";
        }
        if (jogador.imunidadeNemQueAVacaTussa)
            return "Expansão Agressiva não cumprida: multa anulada " +
                   "por Nem que a Vaca Tussa!.";
        int multa = CobrarDinheiroCartaOficial(jogador, 100);
        return "Expansão Agressiva não cumprida: multa de $" + multa +
               " (máximo $100).";
    }

    string RegistrarVendaMetaExportacao(int jogadorIndex, int valorRecebido)
    {
        if (jogadores == null || jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length || valorRecebido <= 0) return "";
        DadosJogador jogador = jogadores[jogadorIndex];
        if (!jogador.metaExportacaoPendente) return "";
        jogador.metaExportacaoVendas += valorRecebido;
        if (jogador.metaExportacaoVendas < 150)
            return "\nMeta de Exportação: $" + jogador.metaExportacaoVendas +
                   "/$150 vendidos até o ciclo " +
                   jogador.metaExportacaoPrazoCiclo + ".";

        jogador.metaExportacaoPendente = false;
        jogador.metaExportacaoVendas = 0;
        jogador.dinheiro += 300;
        return "\nMeta de Exportação CUMPRIDA: +$300 do banco!";
    }

    public bool ConsumirDobradinhaAoRolar(int jogadorIndex)
    {
        if (jogadores == null || jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length) return false;
        if (!jogadores[jogadorIndex].dobradinhaProximoDado)
            return false;
        jogadores[jogadorIndex].dobradinhaProximoDado = false;
        return true;
    }

    #endregion

    #region Cartas oficiais - Etapa 17.2 (seis efeitos imediatos)

    bool TentarResolverCartaOficialEtapa17_2(int jogadorIndex, CartaEvento carta)
    {
        if (catalogoCartasOficiais == null || carta == null)
            return false;

        IdCartaOficial id;
        if (!catalogoCartasOficiais.TentarIdentificar(carta, out id))
            return false;

        DadosJogador jogador = jogadores[jogadorIndex];

        if (carta.tipo == TipoCartaEvento.Negativa &&
            id != IdCartaOficial.ImpostoSobreRiqueza &&
            jogador.protecaoBoletimMeteorologico)
        {
            jogador.protecaoBoletimMeteorologico = false;
            textoEvento.text = jogador.nome +
                " anulou " + carta.titulo + " com Boletim Meteorológico.";
            return true;
        }

        switch (id)
        {
            case IdCartaOficial.SubsidioGovernamental:
                {
                    jogador.dinheiro += 150;
                    textoEvento.text = "Subsídio Governamental: " +
                        jogador.nome + " recebeu $150 do banco.";
                    break;
                }

            case IdCartaOficial.OscilacaoDeMercado:
                {
                    int animais = jogador.rebanho != null
                        ? jogador.rebanho.Count : 0;

                    if (animais >= 3)
                    {
                        int pago = CobrarDinheiroCartaOficial(jogador, 100);
                        textoEvento.text = "Oscilação de Mercado: " +
                            jogador.nome + " possui " + animais +
                            " animais e pagou $" + pago + " (multa de $100).";
                    }
                    else
                    {
                        jogador.dinheiro += 100;
                        textoEvento.text = "Oscilação de Mercado: " +
                            jogador.nome + " possui " + animais +
                            " animais e recebeu $100.";
                    }
                    break;
                }

            case IdCartaOficial.ManutencaoCara:
                {
                    int quantidadeCeleiros = ContarPropriedadesDoTipo(
                        jogadorIndex, TipoPropriedade.Celeiro);
                    int quantidadeInstalacoes = ContarPropriedadesDoTipo(
                        jogadorIndex, TipoPropriedade.Instalacao);
                    int quantidade = quantidadeCeleiros + quantidadeInstalacoes;
                    int total = quantidade * 100;
                    int pago = CobrarDinheiroCartaOficial(jogador, total);

                    textoEvento.text = "Manutenção Cara: " + jogador.nome +
                        " possui " + quantidadeCeleiros + " Celeiro(s) e " +
                        quantidadeInstalacoes + " Instalação(ões).\n" +
                        quantidade + " × $100 = $" + total +
                        ". Valor pago: $" + pago + ".";
                    break;
                }

            case IdCartaOficial.SurtoMycobacteriumBovis:
                {
                    int animais = jogador.rebanho != null
                        ? jogador.rebanho.Count : 0;
                    int total = animais * 25;
                    int pago = CobrarDinheiroCartaOficial(jogador, total);

                    textoEvento.text = "Surto de Mycobacterium bovis: " +
                        jogador.nome + " deve pagar $25 por animal.\n" +
                        animais + " × $25 = $" + total +
                        ". Valor pago: $" + pago + ".";
                    break;
                }

            case IdCartaOficial.ImpostoSobreRiqueza:
                {
                    ResolverImpostoSobreRiquezaOficial();
                    break;
                }

            case IdCartaOficial.ApostaDeSorte:
                {
                    string resultados = "";
                    int recebido = 0;
                    int pago = 0;

                    for (int rolagem = 1; rolagem <= 3; rolagem++)
                    {
                        int resultado = Random.Range(1, 7);
                        resultados += "\nDado " + rolagem + ": " + resultado;

                        if (resultado >= 5)
                        {
                            jogador.dinheiro += 100;
                            recebido += 100;
                            resultados += " (+$100)";
                        }
                        else if (resultado <= 2)
                        {
                            int cobranca = jogador.imunidadeNemQueAVacaTussa
                                ? 0 : CobrarDinheiroCartaOficial(jogador, 50);
                            pago += cobranca;
                            resultados += cobranca == 0 &&
                                jogador.imunidadeNemQueAVacaTussa
                                ? " (perda anulada pela imunidade)"
                                : " (-$" + cobranca + ")";
                        }
                        else
                        {
                            resultados += " (sem alteração)";
                        }
                    }

                    textoEvento.text = "Aposta de Sorte: " + jogador.nome +
                        " jogou o dado 3 vezes (sem movimentar o peão)." +
                        resultados + "\nTotal recebido: $" + recebido +
                        " | Total pago: $" + pago + ".";
                    break;
                }

            case IdCartaOficial.BlackCowday:
                {
                    jogador.descontoBlackCowdayPendente = true;
                    textoEvento.text = "Black Cowday: o banco pagará metade do preço " +
                        "da PRÓXIMA compra de animal do maço ou do Mercado Central.";
                    break;
                }

            case IdCartaOficial.Estiagem:
                {
                    jogador.estiagemProximaProducao = true;
                    textoEvento.text = "Estiagem: a PRÓXIMA produção na Sede " +
                        "será reduzida pela metade (inclusive leite/carne premium).";
                    break;
                }

            case IdCartaOficial.ExpansaoAgressiva:
                {
                    if (!jogador.expansaoAgressivaPendente)
                    {
                        jogador.expansaoAgressivaPendente = true;
                        jogador.expansaoAgressivaComprouPropriedade = false;
                    }
                    textoEvento.text = "Expansão Agressiva: compre uma propriedade " +
                        "antes da próxima passagem pela Sede: +$150. " +
                        "Se não comprar, pagará até $100.";
                    break;
                }

            case IdCartaOficial.MetaDeExportacao:
                {
                    if (!jogador.metaExportacaoPendente)
                    {
                        jogador.metaExportacaoPendente = true;
                        jogador.metaExportacaoVendas = 0;
                        jogador.metaExportacaoPrazoCiclo =
                            (turnManager != null ? turnManager.GetCicloEmAndamento() : 1) + 2;
                    }
                    textoEvento.text = "Meta de Exportação: venda pelo menos $150 " +
                        "em insumos até o fim do ciclo " +
                        jogador.metaExportacaoPrazoCiclo +
                        " para receber $300 do banco. " +
                        "Progresso: $" + jogador.metaExportacaoVendas + "/$150.";
                    break;
                }

            case IdCartaOficial.Dobradinha:
                {
                    jogador.dobradinhaProximoDado = true;
                    textoEvento.text = "Dobradinha: na sua próxima jogada efetiva, " +
                        "serão rolados DOIS dados e o peão andará a soma.";
                    break;
                }

            case IdCartaOficial.GeneticaPremium:
                {
                    jogador.geneticaPremiumProximaVenda = true;
                    textoEvento.text = "Genética Premium: sua próxima venda de " +
                        "insumos renderá 3 vezes o preço normal. Não se acumula " +
                        "com o multiplicador do Frigorífico/Laticínio.";
                    break;
                }

            case IdCartaOficial.SecaSevera:
                {
                    jogador.secaSeveraProximoMovimento = true;
                    textoEvento.text = "Seca Severa: " + jogador.nome +
                        " NÃO poderá se movimentar na próxima oportunidade de jogar o dado. " +
                        "Poderá usar os outros menus antes de encerrar esse turno.";
                    break;
                }

            case IdCartaOficial.BarganhaForcada:
                {
                    aguardandoInteracaoCartaOficial =
                        IniciarBarganhaForcada17_4(jogadorIndex);
                    break;
                }

            case IdCartaOficial.RoletaHolandesa:
                {
                    aguardandoInteracaoCartaOficial =
                        IniciarRoletaHolandesa17_4(jogadorIndex);
                    break;
                }

            default:
                {
                    textoEvento.text = "A carta oficial '" + carta.titulo +
                        "' foi cadastrada, mas seu efeito ainda será " +
                        "implementado nas próximas etapas. " +
                        "Não ative as 22 cartas no baralho nesta fase.";
                    Debug.LogWarning("Etapa 17.3: efeito oficial pendente: " +
                        carta.titulo);
                    break;
                }
        }

        return true;
    }

    #region Etapa 17.4 - Barganha Forçada, Roleta Holandesa e Seca Severa

    public bool ConsumirSecaSeveraAoTentarRolar(int jogadorIndex)
    {
        if (jogadores == null || jogadorIndex < 0 ||
            jogadorIndex >= jogadores.Length)
            return false;

        if (!jogadores[jogadorIndex].secaSeveraProximoMovimento)
            return false;

        jogadores[jogadorIndex].secaSeveraProximoMovimento = false;
        return true;
    }

    bool IniciarBarganhaForcada17_4(int jogadorIndex)
    {
        if (jogadores == null || jogadores.Length < 2) return false;

        if (jogadores.Length == 2)
        {
            int outro = jogadorIndex == 0 ? 1 : 0;
            TrocarRebanhosInteiros17_4(jogadorIndex, outro);
            textoEvento.text = "Barganha Forçada: partida de 2 jogadores. " +
                GetNomeJogador(jogadorIndex) + " trocou TODO o seu rebanho com " +
                GetNomeJogador(outro) + ".";
            return false;
        }

        if (cartasOficiaisInterativasUIManager == null ||
            cartasOficiaisInterativasUIManager.painelInteracao == null)
        {
            textoEvento.text = "Barganha Forçada: falta configurar " +
                "CartasOficiaisInterativasUIManager no GameManager. " +
                "O efeito não foi aplicado para evitar uma escolha automática incorreta.";
            Debug.LogError("Etapa 17.4: painel de Barganha não configurado.");
            return false;
        }

        LimparInteracao17_4();
        tipoInteracao17_4 = TipoInteracaoCarta17_4.BarganhaForcada;
        jogadorOrigemInteracao17_4 = jogadorIndex;
        numerosPorOponenteBarganha17_4 = jogadores.Length == 3 ? 3 : 2;

        for (int i = 1; i <= 6; i++) donosNumerosBarganha17_4[i] = -1;
        for (int passo = 1; passo < jogadores.Length; passo++)
            oponentesBarganha17_4.Add((jogadorIndex + passo) % jogadores.Length);

        MostrarProximoJogadorBarganha17_4();
        if (cartaUIManager != null) cartaUIManager.FecharEvento();
        textoEvento.text = "Barganha Forçada: cada adversário escolhe " +
            numerosPorOponenteBarganha17_4 +
            " números diferentes e exclusivos. Depois será rolado 1 dado.";
        return true;
    }

    void MostrarProximoJogadorBarganha17_4()
    {
        int atual = oponentesBarganha17_4[indiceOponenteBarganha17_4];
        bool[] indisponiveis = new bool[6];
        for (int numero = 1; numero <= 6; numero++)
            indisponiveis[numero - 1] = donosNumerosBarganha17_4[numero] >= 0;

        cartasOficiaisInterativasUIManager.MostrarBarganha(
            GetNomeJogador(atual), numerosPorOponenteBarganha17_4,
            indisponiveis);
    }

    public void ConfirmarNumerosBarganha17_4(List<int> numeros)
    {
        if (tipoInteracao17_4 != TipoInteracaoCarta17_4.BarganhaForcada)
            return;

        if (numeros == null || numeros.Count != numerosPorOponenteBarganha17_4)
        {
            cartasOficiaisInterativasUIManager.MostrarErro(
                "Selecione exatamente " + numerosPorOponenteBarganha17_4 + " números.");
            return;
        }

        HashSet<int> escolhidos = new HashSet<int>();
        foreach (int numero in numeros)
        {
            if (numero < 1 || numero > 6 ||
                donosNumerosBarganha17_4[numero] >= 0 || !escolhidos.Add(numero))
            {
                cartasOficiaisInterativasUIManager.MostrarErro(
                    "Números repetidos ou já escolhidos por outro jogador.");
                return;
            }
        }

        int donoAtual = oponentesBarganha17_4[indiceOponenteBarganha17_4];
        foreach (int numero in numeros)
            donosNumerosBarganha17_4[numero] = donoAtual;

        indiceOponenteBarganha17_4++;
        if (indiceOponenteBarganha17_4 < oponentesBarganha17_4.Count)
        {
            MostrarProximoJogadorBarganha17_4();
            return;
        }

        int resultado = Random.Range(1, 7);
        int escolhido = donosNumerosBarganha17_4[resultado];
        int autor = jogadorOrigemInteracao17_4;

        if (escolhido < 0 || autor < 0)
        {
            ConcluirInteracao17_4("Barganha Forçada: não foi possível " +
                "identificar o dono do número " + resultado + ".");
            return;
        }

        TrocarRebanhosInteiros17_4(autor, escolhido);
        ConcluirInteracao17_4(
            "Barganha Forçada: dado sorteado = " + resultado + ".\n" +
            GetNomeJogador(autor) + " trocou TODO o rebanho com " +
            GetNomeJogador(escolhido) + ".");
    }

    bool IniciarRoletaHolandesa17_4(int jogadorIndex)
    {
        if (jogadores[jogadorIndex].rebanho.Count == 0)
        {
            textoEvento.text = "Roleta Holandesa: você não possui animais " +
                "no rebanho ativo para trocar.";
            return false;
        }

        List<int> indices = new List<int>();
        List<string> nomes = new List<string>();
        for (int i = 0; i < jogadores.Length; i++)
        {
            if (i == jogadorIndex || jogadores[i].rebanho.Count == 0)
                continue;
            indices.Add(i);
            nomes.Add(GetNomeJogador(i) + " (" + jogadores[i].rebanho.Count +
                " cartas viradas)");
        }
        if (indices.Count == 0)
        {
            textoEvento.text = "Roleta Holandesa: nenhum adversário possui " +
                "animais ativos para uma troca.";
            return false;
        }
        if (cartasOficiaisInterativasUIManager == null ||
            cartasOficiaisInterativasUIManager.painelInteracao == null)
        {
            textoEvento.text = "Roleta Holandesa: falta configurar " +
                "CartasOficiaisInterativasUIManager no GameManager. " +
                "A troca foi cancelada por segurança.";
            Debug.LogError("Etapa 17.4: painel de Roleta não configurado.");
            return false;
        }

        LimparInteracao17_4();
        tipoInteracao17_4 = TipoInteracaoCarta17_4.RoletaHolandesa;
        jogadorOrigemInteracao17_4 = jogadorIndex;
        etapaRoleta17_4 = 0;

        cartasOficiaisInterativasUIManager.MostrarAlvosRoleta(
            GetNomeJogador(jogadorIndex), indices, nomes);
        if (cartaUIManager != null) cartaUIManager.FecharEvento();
        textoEvento.text = "Roleta Holandesa: escolha um adversário. " +
            "Cada jogador escolherá uma carta virada para baixo " +
            "do rebanho do outro.";
        return true;
    }

    public void ConfirmarAlvoRoleta17_4(int alvoIndex)
    {
        if (tipoInteracao17_4 != TipoInteracaoCarta17_4.RoletaHolandesa ||
            etapaRoleta17_4 != 0 || alvoIndex < 0 ||
            alvoIndex >= jogadores.Length ||
            alvoIndex == jogadorOrigemInteracao17_4 ||
            jogadores[alvoIndex].rebanho.Count == 0)
        {
            if (cartasOficiaisInterativasUIManager != null)
                cartasOficiaisInterativasUIManager.MostrarErro("Selecione um alvo válido.");
            return;
        }

        jogadorAlvoInteracao17_4 = alvoIndex;
        EmbaralharRebanho17_4(jogadores[jogadorOrigemInteracao17_4].rebanho);
        EmbaralharRebanho17_4(jogadores[alvoIndex].rebanho);
        etapaRoleta17_4 = 1;
        cartasOficiaisInterativasUIManager.MostrarCartaViradaRoleta(
            GetNomeJogador(jogadorOrigemInteracao17_4),
            GetNomeJogador(jogadorAlvoInteracao17_4),
            jogadores[alvoIndex].rebanho.Count);
    }

    public void ConfirmarCartaViradaRoleta17_4(int indiceCarta)
    {
        if (tipoInteracao17_4 != TipoInteracaoCarta17_4.RoletaHolandesa)
            return;

        int autor = jogadorOrigemInteracao17_4;
        int alvo = jogadorAlvoInteracao17_4;
        if (autor < 0 || alvo < 0) return;

        if (etapaRoleta17_4 == 1)
        {
            if (indiceCarta < 0 || indiceCarta >= jogadores[alvo].rebanho.Count)
                return;
            indiceCartaDoAlvoRoleta17_4 = indiceCarta;
            etapaRoleta17_4 = 2;
            cartasOficiaisInterativasUIManager.MostrarCartaViradaRoleta(
                GetNomeJogador(alvo), GetNomeJogador(autor),
                jogadores[autor].rebanho.Count);
            return;
        }

        if (etapaRoleta17_4 != 2 || indiceCarta < 0 ||
            indiceCarta >= jogadores[autor].rebanho.Count ||
            indiceCartaDoAlvoRoleta17_4 < 0 ||
            indiceCartaDoAlvoRoleta17_4 >= jogadores[alvo].rebanho.Count)
            return;

        AnimalDoJogador cartaDoAutor = jogadores[autor].rebanho[indiceCarta];
        AnimalDoJogador cartaDoAlvo =
            jogadores[alvo].rebanho[indiceCartaDoAlvoRoleta17_4];

        jogadores[autor].rebanho.RemoveAt(indiceCarta);
        jogadores[alvo].rebanho.RemoveAt(indiceCartaDoAlvoRoleta17_4);
        jogadores[autor].rebanho.Add(cartaDoAlvo);
        jogadores[alvo].rebanho.Add(cartaDoAutor);

        string nomeGanhoAutor = cartaDoAlvo.carta != null ?
            cartaDoAlvo.carta.nomeAnimal : "animal";
        string nomeGanhoAlvo = cartaDoAutor.carta != null ?
            cartaDoAutor.carta.nomeAnimal : "animal";

        ConcluirInteracao17_4("Roleta Holandesa: " +
            GetNomeJogador(autor) + " recebeu " + nomeGanhoAutor +
            " e " + GetNomeJogador(alvo) + " recebeu " + nomeGanhoAlvo + ".");
    }

    void EmbaralharRebanho17_4(List<AnimalDoJogador> animais)
    {
        if (animais == null) return;
        for (int i = animais.Count - 1; i > 0; i--)
        {
            int posicaoSorteada = Random.Range(0, i + 1);
            AnimalDoJogador auxiliar = animais[i];
            animais[i] = animais[posicaoSorteada];
            animais[posicaoSorteada] = auxiliar;
        }
    }

    void TrocarRebanhosInteiros17_4(int origem, int destino)
    {
        if (origem < 0 || destino < 0 || origem == destino ||
            origem >= jogadores.Length || destino >= jogadores.Length)
            return;
        List<AnimalDoJogador> provisoria = jogadores[origem].rebanho;
        jogadores[origem].rebanho = jogadores[destino].rebanho;
        jogadores[destino].rebanho = provisoria;
    }

    void ConcluirInteracao17_4(string mensagem)
    {
        int origem = jogadorOrigemInteracao17_4;
        int alvo = jogadorAlvoInteracao17_4;
        if (tipoInteracao17_4 == TipoInteracaoCarta17_4.BarganhaForcada)
        {
            alvo = -1;
        }

        if (cartasOficiaisInterativasUIManager != null)
            cartasOficiaisInterativasUIManager.FecharPainel();

        LimparInteracao17_4();
        textoEvento.text = mensagem;

        if (origem >= 0)
            MostrarStatusJogador(origem);
        if (alvo >= 0)
            MostrarStatusJogador(alvo);
        for (int i = 0; i < jogadores.Length; i++)
            if (i != origem && i != alvo) MostrarStatusJogador(i);

        if (!JogoEstaEncerrado() && turnManager != null)
        {
            turnManager.FinalizarTurno();
            MostrarStatusJogador(turnManager.GetJogadorAtual());
        }
        if (dadoController != null)
            dadoController.TentarLiberarDado();
    }

    void LimparInteracao17_4()
    {
        aguardandoInteracaoCartaOficial = false;
        tipoInteracao17_4 = TipoInteracaoCarta17_4.Nenhuma;
        jogadorOrigemInteracao17_4 = -1;
        jogadorAlvoInteracao17_4 = -1;
        indiceOponenteBarganha17_4 = 0;
        numerosPorOponenteBarganha17_4 = 0;
        oponentesBarganha17_4.Clear();
        for (int n = 1; n <= 6; n++) donosNumerosBarganha17_4[n] = -1;
        etapaRoleta17_4 = 0;
        indiceCartaDoAlvoRoleta17_4 = -1;
    }

    #endregion

    int CobrarDinheiroCartaOficial(DadosJogador jogador, int valor)
    {
        if (jogador == null) return 0;

        int pago = Mathf.Min(Mathf.Max(0, jogador.dinheiro),
                               Mathf.Max(0, valor));
        jogador.dinheiro -= pago;
        if (pago > 0)
            jogador.sofreuPenalidadeFinanceira = true;
        return pago;
    }

    void ResolverImpostoSobreRiquezaOficial()
    {
        if (jogadores == null || jogadores.Length < 2)
        {
            textoEvento.text = "Imposto sobre Riqueza: jogadores insuficientes.";
            return;
        }

        int maior = int.MinValue;
        int menor = int.MaxValue;
        for (int i = 0; i < jogadores.Length; i++)
        {
            int propriedades = jogadores[i].propriedades != null
                ? jogadores[i].propriedades.Count : 0;
            maior = Mathf.Max(maior, propriedades);
            menor = Mathf.Min(menor, propriedades);
        }

        if (maior == menor)
        {
            textoEvento.text = "Imposto sobre Riqueza: todos possuem " +
                maior + " propriedade(s). Nenhuma transferência.";
            return;
        }

        List<int> pagadores = new List<int>();
        List<int> recebedores = new List<int>();
        for (int i = 0; i < jogadores.Length; i++)
        {
            int propriedades = jogadores[i].propriedades != null
                ? jogadores[i].propriedades.Count : 0;
            if (propriedades == maior) pagadores.Add(i);
            if (propriedades == menor) recebedores.Add(i);
        }

        if (pagadores.Count == 0 || recebedores.Count == 0)
        {
            textoEvento.text = "Imposto sobre Riqueza não foi cobrado: " +
                "nenhum pagador elegível (possível imunidade ativa).";
            return;
        }

        int totalArrecadado = 0;
        int partesProtegidas = 0;
        int parte = 150 / pagadores.Count;
        int resto = 150 % pagadores.Count;
        for (int i = 0; i < pagadores.Count; i++)
        {
            int devido = parte + (i < resto ? 1 : 0);
            int indicePagador = pagadores[i];
            DadosJogador pagador = jogadores[indicePagador];

            if (pagador.imunidadeNemQueAVacaTussa)
            {
                partesProtegidas++;
                continue;
            }
            if (devido > 0 && ConsumirCartaOficialDaMao17_5(
                    indicePagador, IdCartaOficial.VigilanciaPecuaria))
            {
                partesProtegidas++;
                continue;
            }
            if (devido > 0 && pagador.protecaoBoletimMeteorologico)
            {
                pagador.protecaoBoletimMeteorologico = false;
                partesProtegidas++;
                continue;
            }
            totalArrecadado += CobrarDinheiroCartaOficial(pagador, devido);
        }

        int recebidoBase = totalArrecadado / recebedores.Count;
        int restoRecebido = totalArrecadado % recebedores.Count;
        for (int i = 0; i < recebedores.Count; i++)
        {
            jogadores[recebedores[i]].dinheiro +=
                recebidoBase + (i < restoRecebido ? 1 : 0);
        }

        textoEvento.text = "Imposto sobre Riqueza: " +
            pagadores.Count + " jogador(es) com " + maior +
            " propriedade(s) foram considerados. Total transferido: $" +
            totalArrecadado + " para " + recebedores.Count +
            " jogador(es) com " + menor + " propriedade(s).";
        if (partesProtegidas > 0)
            textoEvento.text += "\n" + partesProtegidas +
                " parcela(s) de cobrança anulada(s) por proteção.";
        if (totalArrecadado < 150 && partesProtegidas == 0)
            textoEvento.text += "\nA transferência foi menor que $150 " +
                "porque os pagadores não tinham dinheiro suficiente.";
        else if (totalArrecadado < 150 && partesProtegidas > 0)
            textoEvento.text += "\nO valor efetivo pode ser menor que $150 " +
                "devido às proteções e/ou ao saldo disponível.";
    }

    #endregion

    #region Seleção especial de animal

    bool TentarAplicarMarcaMistica(
        int jogadorIndex,
        CartaEvento carta)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        indicesAnimaisSelecao.Clear();

        List<string> nomesAnimais =
            new List<string>();

        for (int i = 0; i < jogador.rebanho.Count; i++)
        {
            AnimalDoJogador animal =
                jogador.rebanho[i];

            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (animal.marcaMistica)
            {
                continue;
            }

            indicesAnimaisSelecao.Add(
                i
            );

            string nome =
                animal.carta.nomeAnimal;

            if (animal.carta.linhagemPura)
            {
                nome += " ★";
            }

            if (animal.geneticaDePonta)
            {
                nome += " ◆";
            }

            nomesAnimais.Add(
                nome
            );
        }

        if (indicesAnimaisSelecao.Count == 0)
        {
            textoEvento.text =
                jogador.nome +
                " recebeu Marca Mística, mas não possui animal elegível para receber a marca.";

            return false;
        }

        tipoSelecaoAnimalPendente =
            TipoSelecaoAnimal.MarcaMistica;

        jogadorSelecaoAnimalPendente =
            jogadorIndex;

        if (cartaUIManager != null)
        {
            cartaUIManager.FecharEvento();
        }

        selecaoAnimalUIManager.MostrarMarcaMistica(
            jogador.nome,
            nomesAnimais
        );

        textoEvento.text =
            jogador.nome +
            " recebeu Marca Mística.\nEscolha um animal para dobrar sua produção.";

        return true;
    }

    bool TentarAplicarGeneticaDePonta(
        int jogadorIndex,
        CartaEvento carta)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        indicesAnimaisSelecao.Clear();

        List<string> nomesAnimais =
            new List<string>();

        for (int i = 0; i < jogador.rebanho.Count; i++)
        {
            AnimalDoJogador animal =
                jogador.rebanho[i];

            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (
                animal.carta.linhagemPura ||
                animal.geneticaDePonta
            )
            {
                continue;
            }

            indicesAnimaisSelecao.Add(
                i
            );

            string nome =
                animal.carta.nomeAnimal;

            if (animal.marcaMistica)
            {
                nome += " ✦";
            }

            nomesAnimais.Add(
                nome
            );
        }

        if (indicesAnimaisSelecao.Count == 0)
        {
            textoEvento.text =
                jogador.nome +
                " recebeu Genética de Ponta, mas não possui animal comum elegível para o aprimoramento.";

            return false;
        }

        tipoSelecaoAnimalPendente =
            TipoSelecaoAnimal.GeneticaDePonta;

        jogadorSelecaoAnimalPendente =
            jogadorIndex;

        if (cartaUIManager != null)
        {
            cartaUIManager.FecharEvento();
        }

        selecaoAnimalUIManager.MostrarGeneticaDePonta(
            jogador.nome,
            nomesAnimais
        );

        textoEvento.text =
            jogador.nome +
            " recebeu Genética de Ponta.\nEscolha um animal comum para dobrar sua produção.";

        return true;
    }

    public void ConfirmarSelecaoAnimalEspecial(
        int indiceOpcao)
    {
        if (
            jogadorSelecaoAnimalPendente < 0 ||
            indicesAnimaisSelecao == null ||
            indicesAnimaisSelecao.Count == 0 ||
            tipoSelecaoAnimalPendente ==
            TipoSelecaoAnimal.Nenhuma
        )
        {
            return;
        }

        if (
            indiceOpcao < 0 ||
            indiceOpcao >= indicesAnimaisSelecao.Count
        )
        {
            return;
        }

        int jogadorAnterior =
            jogadorSelecaoAnimalPendente;

        DadosJogador jogador =
            jogadores[jogadorAnterior];

        int indiceRebanho =
            indicesAnimaisSelecao[
                indiceOpcao
            ];

        if (
            indiceRebanho < 0 ||
            indiceRebanho >= jogador.rebanho.Count
        )
        {
            return;
        }

        AnimalDoJogador animal =
            jogador.rebanho[indiceRebanho];

        if (
            animal == null ||
            animal.carta == null
        )
        {
            return;
        }

        if (
            tipoSelecaoAnimalPendente ==
            TipoSelecaoAnimal.MarcaMistica
        )
        {
            animal.marcaMistica =
                true;

            textoEvento.text =
                jogador.nome +
                " aplicou Marca Mística em " +
                animal.carta.nomeAnimal +
                ".\nA produção desse animal agora é dobrada.";
        }
        else if (
            tipoSelecaoAnimalPendente ==
            TipoSelecaoAnimal.GeneticaDePonta
        )
        {
            animal.geneticaDePonta =
                true;

            textoEvento.text =
                jogador.nome +
                " aplicou Genética de Ponta em " +
                animal.carta.nomeAnimal +
                ".\nEsse animal agora recebe o mesmo bônus de produção de uma Linhagem Pura.";
        }

        if (selecaoAnimalUIManager != null)
        {
            selecaoAnimalUIManager.FecharSelecao();
        }

        LimparSelecaoAnimalPendente();

        MostrarStatusJogador(
            jogadorAnterior
        );

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );
    }

    public void ConfirmarMarcaMistica(
        int indiceOpcao)
    {
        ConfirmarSelecaoAnimalEspecial(
            indiceOpcao
        );
    }

    void LimparSelecaoAnimalPendente()
    {
        jogadorSelecaoAnimalPendente =
            -1;

        tipoSelecaoAnimalPendente =
            TipoSelecaoAnimal.Nenhuma;

        indicesAnimaisSelecao.Clear();
    }

    #endregion

    #region Eventos interativos - All-In e Mercado Clandestino

    bool IniciarAllInNoLeilao(
        int jogadorIndex)
    {
        CartaAnimal animal =
            baralhoManager.ComprarCartaAnimal();

        if (animal == null)
        {
            textoEvento.text =
                "All-In no Leilão foi ativado, mas não há animal disponível no baralho.";

            return false;
        }

        jogadorEventoInterativoPendente =
            jogadorIndex;

        animalLeilaoPendente =
            animal;

        for (int i = 0; i < lancesLeilao.Length; i++)
        {
            lancesLeilao[i] = 0;
        }

        quantidadeLancesRegistrados =
            0;

        jogadorLanceAtual =
            jogadorIndex;

        if (cartaUIManager != null)
        {
            cartaUIManager.FecharEvento();
        }

        eventosInterativosUIManager.MostrarLeilao(
            animalLeilaoPendente,
            jogadores[jogadorLanceAtual].nome,
            jogadores[jogadorLanceAtual].dinheiro
        );

        textoEvento.text =
            "All-In no Leilão!\n" +
            "Todos os jogadores farão um lance secreto por " +
            animalLeilaoPendente.nomeAnimal +
            ".";

        return true;
    }

    public void RegistrarLanceLeilao(
        int valorLance)
    {
        if (
            animalLeilaoPendente == null ||
            jogadorLanceAtual < 0 ||
            jogadorLanceAtual >= jogadores.Length
        )
        {
            return;
        }

        DadosJogador jogador =
            jogadores[jogadorLanceAtual];

        if (valorLance < 0)
        {
            eventosInterativosUIManager.MostrarErroLeilao(
                "O lance não pode ser negativo."
            );

            return;
        }

        if (valorLance > jogador.dinheiro)
        {
            eventosInterativosUIManager.MostrarErroLeilao(
                jogador.nome +
                " possui apenas $" +
                jogador.dinheiro +
                "."
            );

            return;
        }

        lancesLeilao[
            jogadorLanceAtual
        ] = valorLance;

        quantidadeLancesRegistrados++;

        if (
            quantidadeLancesRegistrados >=
            jogadores.Length
        )
        {
            ResolverAllInNoLeilao();

            return;
        }

        jogadorLanceAtual =
            (jogadorLanceAtual + 1) %
            jogadores.Length;

        eventosInterativosUIManager.PrepararProximoLance(
            jogadores[jogadorLanceAtual].nome,
            jogadores[jogadorLanceAtual].dinheiro
        );
    }

    void ResolverAllInNoLeilao()
    {
        if (animalLeilaoPendente == null)
        {
            return;
        }

        int maiorLance = 0;

        for (int i = 0; i < lancesLeilao.Length; i++)
        {
            if (lancesLeilao[i] > maiorLance)
            {
                maiorLance =
                    lancesLeilao[i];
            }
        }

        if (maiorLance <= 0)
        {
            textoEvento.text =
                "O leilão de " +
                animalLeilaoPendente.nomeAnimal +
                " terminou sem nenhum lance.";

            FinalizarEventoInterativo();

            return;
        }

        List<int> empatados =
            new List<int>();

        for (int i = 0; i < lancesLeilao.Length; i++)
        {
            if (lancesLeilao[i] == maiorLance)
            {
                empatados.Add(i);
            }
        }

        int indiceSorteado =
            Random.Range(
                0,
                empatados.Count
            );

        int vencedorIndex =
            empatados[indiceSorteado];

        DadosJogador vencedor =
            jogadores[vencedorIndex];

        vencedor.dinheiro -=
            maiorLance;

        vencedor.rebanho.Add(
            new AnimalDoJogador(
                animalLeilaoPendente
            )
        );

        textoEvento.text =
            vencedor.nome +
            " venceu o All-In no Leilão com um lance de $" +
            maiorLance +
            " e recebeu " +
            animalLeilaoPendente.nomeAnimal +
            ".";

        MostrarStatusJogador(
            vencedorIndex
        );

        FinalizarEventoInterativo();
    }

    bool IniciarMercadoClandestino(
        int jogadorIndex)
    {
        jogadorEventoInterativoPendente =
            jogadorIndex;

        alvosMercadoClandestino.Clear();

        List<string> nomesAlvos =
            new List<string>();

        for (int i = 0; i < jogadores.Length; i++)
        {
            if (i == jogadorIndex)
            {
                continue;
            }

            if (
                ExisteTrocaClandestinaPossivel(
                    jogadorIndex,
                    i
                )
            )
            {
                alvosMercadoClandestino.Add(
                    i
                );

                nomesAlvos.Add(
                    jogadores[i].nome
                );
            }
        }

        if (alvosMercadoClandestino.Count == 0)
        {
            jogadorEventoInterativoPendente =
                -1;

            textoEvento.text =
                jogadores[jogadorIndex].nome +
                " ativou Mercado Clandestino, mas não existe nenhuma troca possível no momento.";

            return false;
        }

        if (cartaUIManager != null)
        {
            cartaUIManager.FecharEvento();
        }

        eventosInterativosUIManager.MostrarMercadoClandestino(
            jogadores[jogadorIndex].nome,
            nomesAlvos
        );

        textoEvento.text =
            jogadores[jogadorIndex].nome +
            " entrou no Mercado Clandestino.\n" +
            "Escolha um oponente e force uma troca de 1 a 3 insumos.";

        return true;
    }

    bool ExisteTrocaClandestinaPossivel(
        int atacanteIndex,
        int alvoIndex)
    {
        DadosJogador atacante =
            jogadores[atacanteIndex];

        DadosJogador alvo =
            jogadores[alvoIndex];

        int leiteAtacante =
            GetTotalLeite(atacante);

        int carneAtacante =
            GetTotalCarne(atacante);

        int leiteAlvo =
            GetTotalLeite(alvo);

        int carneAlvo =
            GetTotalCarne(alvo);

        if (
            leiteAtacante >= 1 &&
            carneAlvo >= 1
        )
        {
            return true;
        }

        if (
            carneAtacante >= 1 &&
            leiteAlvo >= 1
        )
        {
            return true;
        }

        return false;
    }

    public void ConfirmarMercadoClandestino(
        int indiceAlvoOpcao,
        int tipoTroca,
        int quantidade)
    {
        if (
            jogadorEventoInterativoPendente < 0 ||
            jogadorEventoInterativoPendente >= jogadores.Length
        )
        {
            return;
        }

        if (
            indiceAlvoOpcao < 0 ||
            indiceAlvoOpcao >= alvosMercadoClandestino.Count
        )
        {
            return;
        }

        if (
            quantidade < 1 ||
            quantidade > 3
        )
        {
            eventosInterativosUIManager.MostrarErroMercadoClandestino(
                "A quantidade deve ser de 1 a 3."
            );

            return;
        }

        int atacanteIndex =
            jogadorEventoInterativoPendente;

        int alvoIndex =
            alvosMercadoClandestino[
                indiceAlvoOpcao
            ];

        DadosJogador atacante =
            jogadores[atacanteIndex];

        DadosJogador alvo =
            jogadores[alvoIndex];

        if (tipoTroca == 0)
        {
            if (
                GetTotalLeite(atacante) < quantidade
            )
            {
                eventosInterativosUIManager.MostrarErroMercadoClandestino(
                    atacante.nome +
                    " não possui " +
                    quantidade +
                    " unidades de Leite para oferecer."
                );

                return;
            }

            if (
                GetTotalCarne(alvo) < quantidade
            )
            {
                eventosInterativosUIManager.MostrarErroMercadoClandestino(
                    alvo.nome +
                    " não possui " +
                    quantidade +
                    " unidades de Carne."
                );

                return;
            }

            TransferirLeite(
                atacante,
                alvo,
                quantidade
            );

            TransferirCarne(
                alvo,
                atacante,
                quantidade
            );

            textoEvento.text =
                atacante.nome +
                " forçou " +
                alvo.nome +
                " a trocar " +
                quantidade +
                " Leite por " +
                quantidade +
                " Carne no Mercado Clandestino.";
        }
        else if (tipoTroca == 1)
        {
            if (
                GetTotalCarne(atacante) < quantidade
            )
            {
                eventosInterativosUIManager.MostrarErroMercadoClandestino(
                    atacante.nome +
                    " não possui " +
                    quantidade +
                    " unidades de Carne para oferecer."
                );

                return;
            }

            if (
                GetTotalLeite(alvo) < quantidade
            )
            {
                eventosInterativosUIManager.MostrarErroMercadoClandestino(
                    alvo.nome +
                    " não possui " +
                    quantidade +
                    " unidades de Leite."
                );

                return;
            }

            TransferirCarne(
                atacante,
                alvo,
                quantidade
            );

            TransferirLeite(
                alvo,
                atacante,
                quantidade
            );

            textoEvento.text =
                atacante.nome +
                " forçou " +
                alvo.nome +
                " a trocar " +
                quantidade +
                " Carne por " +
                quantidade +
                " Leite no Mercado Clandestino.";
        }
        else
        {
            return;
        }

        MostrarStatusJogador(
            atacanteIndex
        );

        MostrarStatusJogador(
            alvoIndex
        );

        FinalizarEventoInterativo();
    }

    int GetTotalLeite(
        DadosJogador jogador)
    {
        return
            jogador.leite +
            jogador.leitePremium;
    }

    int GetTotalCarne(
        DadosJogador jogador)
    {
        return
            jogador.carne +
            jogador.carnePremium;
    }

    void TransferirLeite(
        DadosJogador origem,
        DadosJogador destino,
        int quantidade)
    {
        int restante =
            quantidade;

        int normal =
            Mathf.Min(
                origem.leite,
                restante
            );

        origem.leite -=
            normal;

        destino.leite +=
            normal;

        restante -=
            normal;

        if (restante > 0)
        {
            int premium =
                Mathf.Min(
                    origem.leitePremium,
                    restante
                );

            origem.leitePremium -=
                premium;

            destino.leitePremium +=
                premium;
        }
    }

    void TransferirCarne(
        DadosJogador origem,
        DadosJogador destino,
        int quantidade)
    {
        int restante =
            quantidade;

        int normal =
            Mathf.Min(
                origem.carne,
                restante
            );

        origem.carne -=
            normal;

        destino.carne +=
            normal;

        restante -=
            normal;

        if (restante > 0)
        {
            int premium =
                Mathf.Min(
                    origem.carnePremium,
                    restante
                );

            origem.carnePremium -=
                premium;

            destino.carnePremium +=
                premium;
        }
    }

    void FinalizarEventoInterativo()
    {
        int jogadorAnterior =
            jogadorEventoInterativoPendente;

        if (eventosInterativosUIManager != null)
        {
            eventosInterativosUIManager.FecharTodos();
        }

        jogadorEventoInterativoPendente =
            -1;

        animalLeilaoPendente =
            null;

        jogadorLanceAtual =
            -1;

        quantidadeLancesRegistrados =
            0;

        alvosMercadoClandestino.Clear();

        if (jogadorAnterior >= 0)
        {
            MostrarStatusJogador(
                jogadorAnterior
            );
        }

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );
    }

    #endregion

    #region Sete Cartas Oficiais de Ação

    bool ConsumirCartaOficialDaMao17_5(int indiceJogador, IdCartaOficial id)
    {
        if (jogadores == null || indiceJogador < 0 ||
            indiceJogador >= jogadores.Length ||
            jogadores[indiceJogador].cartasAcao == null)
            return false;
        List<CartaEvento> mao = jogadores[indiceJogador].cartasAcao;
        for (int i = 0; i < mao.Count; i++)
        {
            IdCartaOficial identificado;
            if (IdentificarCartaOficial17_5(mao[i], out identificado) &&
                identificado == id)
            {
                mao.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    bool BloquearEfeitoNegativo17_5(int alvo, CartaEvento carta)
    {
        if (alvo < 0 || alvo >= jogadores.Length) return false;
        DadosJogador afetado = jogadores[alvo];
        if (afetado.imunidadeNemQueAVacaTussa)
        {
            textoEvento.text = afetado.nome + " está protegido por " +
                "Nem que a Vaca Tussa! e anulou " + carta.titulo + ".";
            return true;
        }
        if (ConsumirCartaOficialDaMao17_5(alvo,
                IdCartaOficial.VigilanciaPecuaria))
        {
            textoEvento.text = afetado.nome +
                " consumiu Vigilância Pecuária e anulou " + carta.titulo + ".";
            return true;
        }
        return false;
    }

    bool BloquearAcaoOfensiva17_5(int alvo, CartaEvento carta)
    {
        if (alvo < 0 || alvo >= jogadores.Length) return false;
        DadosJogador vitima = jogadores[alvo];
        if (vitima.imunidadeNemQueAVacaTussa)
        {
            textoEvento.text = vitima.nome +
                " anulou " + carta.titulo + " com Nem que a Vaca Tussa!.";
            return true;
        }
        if (ConsumirCartaOficialDaMao17_5(alvo,
                IdCartaOficial.VigilanciaPecuaria))
        {
            textoEvento.text = vitima.nome +
                " consumiu Vigilância Pecuária e bloqueou " + carta.titulo + ".";
            return true;
        }
        return false;
    }

    bool UsarCartaOficial17_5(int autorIndex, int alvoIndex,
        CartaEvento carta, IdCartaOficial id)
    {
        if (id == IdCartaOficial.HabeasCorpusRural ||
            id == IdCartaOficial.VigilanciaPecuaria)
        {
            textoEvento.text = carta.titulo +
                " é uma defesa reativa e não pode ser ativada manualmente.";
            return false;
        }
        bool ofensiva = id == IdCartaOficial.EmbargoComercial ||
            id == IdCartaOficial.RebanhoAssustado ||
            id == IdCartaOficial.LeilaoObrigatorio;
        if (ofensiva && (alvoIndex < 0 || alvoIndex >= jogadores.Length ||
            alvoIndex == autorIndex))
        {
            textoEvento.text = "Escolha um adversário válido.";
            return false;
        }

        DadosJogador atacante = jogadores[autorIndex];
        DadosJogador alvo = ofensiva ? jogadores[alvoIndex] : null;
        if (id == IdCartaOficial.LeilaoObrigatorio &&
            (alvo.rebanho == null || alvo.rebanho.Count == 0))
        {
            textoEvento.text = "O alvo não possui animais ativos para anunciar.";
            return false;
        }
        if (id == IdCartaOficial.LeilaoObrigatorio &&
            (cartasOficiaisInterativasUIManager == null ||
            cartasOficiaisInterativasUIManager.painelInteracao == null ||
            cartasOficiaisInterativasUIManager.dropdownCartaOculta == null))
        {
            textoEvento.text = "Configure o painel interativo para Leilão Obrigatório.";
            return false;
        }
        if (id == IdCartaOficial.EmbargoComercial &&
            alvo.embargoProducoesRestantes > 0)
        {
            textoEvento.text = "O alvo já está sob Embargo Comercial.";
            return false;
        }

        bool bloqueada = ofensiva && BloquearAcaoOfensiva17_5(alvoIndex, carta);
        if (!bloqueada)
        {
            switch (id)
            {
                case IdCartaOficial.EmbargoComercial:
                    alvo.embargoCredorIndex = autorIndex;
                    alvo.embargoProducoesRestantes = 2;
                    textoEvento.text = "Embargo Comercial: " + atacante.nome +
                        " receberá metade das PRÓXIMAS 2 produções na Sede de " +
                        alvo.nome + ".";
                    break;

                case IdCartaOficial.RebanhoAssustado:
                    alvo.producaoBloqueadaProximoCiclo = true;
                    textoEvento.text = "Rebanho Assustado: a próxima produção " +
                        "na Sede de " + alvo.nome + " será zero.";
                    break;

                case IdCartaOficial.LeilaoObrigatorio:
                    autorLeilaoObrigatorio17_5 = autorIndex;
                    alvoLeilaoObrigatorio17_5 = alvoIndex;
                    List<string> nomes = new List<string>();
                    foreach (AnimalDoJogador animal in alvo.rebanho)
                        nomes.Add(animal != null && animal.carta != null
                            ? animal.carta.nomeAnimal : "Animal");
                    cartasOficiaisInterativasUIManager.MostrarAnimaisLeilao17_5(
                        alvo.nome, nomes);
                    textoEvento.text = "Leilão Obrigatório: " + alvo.nome +
                        " deve selecionar um animal para anunciar por $150.";
                    break;

                case IdCartaOficial.NemQueAVacaTussa:
                    atacante.imunidadeNemQueAVacaTussa = true;
                    textoEvento.text = atacante.nome +
                        " ativou Nem que a Vaca Tussa! e está protegido " +
                        "até o começo do próximo turno dele.";
                    break;

                case IdCartaOficial.QuandoAsVacasCriaremAsas:
                    atacante.protecaoQuandoAsVacasCriamAsas = true;
                    textoEvento.text = atacante.nome +
                        " ativou Quando as Vacas Criarem Asas: sem penalidades " +
                        "negativas das habilidades dos animais até o próximo turno dele.";
                    break;

                default:
                    textoEvento.text = "Carta oficial sem ação manual cadastrada: " +
                        carta.titulo;
                    return false;
            }
        }

        atacante.cartasAcao.Remove(carta);
        usouCartaAcaoNesteTurno[autorIndex] = true;
        MostrarStatusJogador(autorIndex);
        if (ofensiva) MostrarStatusJogador(alvoIndex);
        return true;
    }

    public void ConfirmarAnimalLeilaoObrigatorio17_5(int indiceAnimal)
    {
        if (autorLeilaoObrigatorio17_5 < 0 ||
            alvoLeilaoObrigatorio17_5 < 0 ||
            alvoLeilaoObrigatorio17_5 >= jogadores.Length)
            return;

        int alvoIndex = alvoLeilaoObrigatorio17_5;
        DadosJogador alvo = jogadores[alvoIndex];
        if (indiceAnimal < 0 || indiceAnimal >= alvo.rebanho.Count)
        {
            if (cartasOficiaisInterativasUIManager != null)
                cartasOficiaisInterativasUIManager.MostrarErro(
                    "Selecione um animal válido do rebanho.");
            return;
        }
        AnimalDoJogador animal = alvo.rebanho[indiceAnimal];
        if (animal == null || animal.carta == null) return;
        alvo.rebanho.RemoveAt(indiceAnimal);
        ofertasMercadoCentral.Add(new OfertaAnimalMercado(
            alvoIndex, animal, 150));
        textoEvento.text = "Leilão Obrigatório: " + alvo.nome +
            " anunciou " + animal.carta.nomeAnimal +
            " no Mercado Central por $150.";

        autorLeilaoObrigatorio17_5 = -1;
        alvoLeilaoObrigatorio17_5 = -1;
        if (cartasOficiaisInterativasUIManager != null)
            cartasOficiaisInterativasUIManager.FecharPainel();
        MostrarStatusJogador(alvoIndex);
        if (mercadoUIManager != null)
            mercadoUIManager.AtualizarMercadoVenda();
        if (dadoController != null) dadoController.TentarLiberarDado();
    }

    #endregion

    #region Cartas de ação - acesso da interface

    public bool UsarCartaAcao(
        int indiceCarta,
        int alvoIndex)
    {
        int jogadorAtual =
            turnManager.GetJogadorAtual();

        DadosJogador atacante =
            jogadores[jogadorAtual];

        if (
            indiceCarta < 0 ||
            indiceCarta >= atacante.cartasAcao.Count
        )
        {
            return false;
        }

        if (
            usouCartaAcaoNesteTurno[
                jogadorAtual
            ]
        )
        {
            textoEvento.text =
                atacante.nome +
                " já usou uma carta de Ação neste turno.";

            return false;
        }

        CartaEvento carta =
            atacante.cartasAcao[
                indiceCarta
            ];

        IdCartaOficial idOficial;
        if (IdentificarCartaOficial17_5(carta, out idOficial))
        {
            return UsarCartaOficial17_5(
                jogadorAtual, alvoIndex, carta, idOficial);
        }

        if (
            carta.efeito ==
            EfeitoCartaEvento.BlefeDoVaqueiro
        )
        {
            if (
                alvoIndex < 0 ||
                alvoIndex >= jogadores.Length ||
                alvoIndex == jogadorAtual
            )
            {
                return false;
            }

            atacantePendente =
                jogadorAtual;

            alvoPendente =
                alvoIndex;

            cartaAtaquePendente =
                carta;

            usouCartaAcaoNesteTurno[
                jogadorAtual
            ] = true;

            TentarResolverBlefe();

            return true;
        }

        if (
            carta.efeito ==
            EfeitoCartaEvento.InterceptacaoDeDados
        )
        {
            if (
                alvoIndex < 0 ||
                alvoIndex >= jogadores.Length ||
                alvoIndex == jogadorAtual
            )
            {
                return false;
            }

            atacantePendente =
                jogadorAtual;

            alvoPendente =
                alvoIndex;

            cartaAtaquePendente =
                carta;

            usouCartaAcaoNesteTurno[
                jogadorAtual
            ] = true;

            maoCartasUIManager.MostrarInterceptacao(
                jogadores[jogadorAtual].nome,
                jogadores[alvoIndex].nome
            );

            return true;
        }


        if (
            carta.efeito ==
            EfeitoCartaEvento.SabotagemQuimica
        )
        {
            if (
                alvoIndex < 0 ||
                alvoIndex >= jogadores.Length ||
                alvoIndex == jogadorAtual
            )
            {
                return false;
            }

            atacantePendente =
                jogadorAtual;

            alvoPendente =
                alvoIndex;

            cartaAtaquePendente =
                carta;

            usouCartaAcaoNesteTurno[
                jogadorAtual
            ] = true;

            jogadores[
                alvoIndex
            ].producaoBloqueadaProximoCiclo =
                true;

            textoEvento.text =
                jogadores[jogadorAtual].nome +
                " usou Sabotagem Química contra " +
                jogadores[alvoIndex].nome +
                ".\nA próxima produção do alvo será zerada.";

            ConsumirCartaAtaque();

            return true;
        }

        textoEvento.text =
            "A carta " +
            carta.titulo +
            " ainda não foi implementada.";

        return false;
    }

    #endregion

    #region Blefe do Vaqueiro, defesas e eventos negativos

    void TentarResolverBlefe()
    {
        if (
            atacantePendente < 0 ||
            alvoPendente < 0
        )
        {
            return;
        }

        DadosJogador alvo =
            jogadores[alvoPendente];

        if (alvo.rebanho.Count == 0)
        {
            textoEvento.text =
                alvo.nome +
                " não possui animais para serem roubados.";

            ConsumirCartaAtaque();

            return;
        }

        AnimalDoJogador longhorn =
            BuscarLonghornDisponivel(
                alvoPendente
            );

        if (longhorn != null)
        {
            longhorn.protecaoUsadaNesteTurno =
                true;

            textoEvento.text =
                "O Texas Longhorn de " +
                alvo.nome +
                " protegeu o rebanho e bloqueou o Blefe do Vaqueiro!";

            ConsumirCartaAtaque();

            return;
        }

        cartaDefesaPendente =
            BuscarCartaDefesa(
                alvoPendente,
                EfeitoCartaEvento.CercaEletricaReforcada
            );

        if (cartaDefesaPendente != null)
        {
            situacaoDefesaPendente =
                SituacaoDefesa.BlefeDoVaqueiro;

            jogadorDefesaPendente =
                alvoPendente;

            maoCartasUIManager.MostrarDefesa(
                alvo.nome +
                " possui Cerca Elétrica Reforçada.\n\n" +
                "Deseja utilizá-la para impedir o roubo?"
            );

            return;
        }

        ExecutarRouboVaca();
    }

    AnimalDoJogador BuscarLonghornDisponivel(
        int jogadorIndex)
    {
        foreach (
            AnimalDoJogador animal
            in jogadores[jogadorIndex].rebanho
        )
        {
            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (
                animal.carta.habilidade ==
                HabilidadeAnimal.InstintoProtetor &&
                !animal.protecaoUsadaNesteTurno
            )
            {
                return animal;
            }
        }

        return null;
    }

    CartaEvento BuscarCartaDefesa(
        int jogadorIndex,
        EfeitoCartaEvento efeitoDefesa)
    {
        foreach (
            CartaEvento carta
            in jogadores[jogadorIndex].cartasAcao
        )
        {
            if (
                carta != null &&
                carta.efeito == efeitoDefesa
            )
            {
                return carta;
            }
        }

        return null;
    }

    bool TentarAplicarTuberculose(
        int jogadorIndex,
        CartaEvento evento)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        CartaEvento certificado =
            BuscarCartaDefesa(
                jogadorIndex,
                EfeitoCartaEvento.CertificadoSanitario
            );

        if (certificado != null)
        {
            cartaDefesaPendente =
                certificado;

            eventoNegativoPendente =
                evento;

            jogadorDefesaPendente =
                jogadorIndex;

            situacaoDefesaPendente =
                SituacaoDefesa.FocoTuberculose;

            if (cartaUIManager != null)
            {
                cartaUIManager.FecharEvento();
            }

            maoCartasUIManager.MostrarDefesa(
                jogador.nome +
                " sofreu Foco de Tuberculose Bovina.\n\n" +
                "Você possui Certificado Sanitário de Excelência.\n" +
                "Deseja utilizá-lo?"
            );

            return true;
        }

        AplicarTuberculose(
            jogadorIndex
        );

        return false;
    }

    void AplicarTuberculose(
        int jogadorIndex)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        List<AnimalDoJogador> animaisVulneraveis =
            new List<AnimalDoJogador>();

        foreach (
            AnimalDoJogador animal
            in jogador.rebanho
        )
        {
            if (
                animal == null ||
                animal.carta == null
            )
            {
                continue;
            }

            if (
                animal.carta.habilidade ==
                HabilidadeAnimal.CascaGrossa
            )
            {
                continue;
            }

            animaisVulneraveis.Add(
                animal
            );
        }

        if (animaisVulneraveis.Count == 0)
        {
            textoEvento.text =
                jogador.nome +
                " sofreu Foco de Tuberculose, mas não possui animais vulneráveis.";

            return;
        }

        int indice =
            Random.Range(
                0,
                animaisVulneraveis.Count
            );

        AnimalDoJogador animalAfetado =
            animaisVulneraveis[indice];

        jogador.rebanho.Remove(
            animalAfetado
        );

        textoEvento.text =
            jogador.nome +
            " sofreu Foco de Tuberculose Bovina e perdeu " +
            animalAfetado.carta.nomeAnimal +
            ".";
    }

    bool TentarAplicarPaneEletrica(
        int jogadorIndex,
        CartaEvento evento)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        CartaEvento seguro =
            BuscarCartaDefesa(
                jogadorIndex,
                EfeitoCartaEvento.SeguroMaquinario
            );

        if (seguro != null)
        {
            cartaDefesaPendente =
                seguro;

            eventoNegativoPendente =
                evento;

            jogadorDefesaPendente =
                jogadorIndex;

            situacaoDefesaPendente =
                SituacaoDefesa.PanePainelEletrico;

            if (cartaUIManager != null)
            {
                cartaUIManager.FecharEvento();
            }

            maoCartasUIManager.MostrarDefesa(
                jogador.nome +
                " sofreu Pane no Painel Elétrico.\n\n" +
                "Você possui Seguro de Maquinário.\n" +
                "Deseja utilizá-lo?"
            );

            return true;
        }

        AplicarPaneEletrica(
            jogadorIndex
        );

        return false;
    }

    void AplicarPaneEletrica(
        int jogadorIndex)
    {
        DadosJogador jogador =
            jogadores[jogadorIndex];

        turnManager.BloquearProximoTurno(
            jogadorIndex
        );

        int quantidadeGir =
            ContarAnimaisComHabilidade(
                jogadorIndex,
                HabilidadeAnimal.ResilienciaTropical
            );

        if (quantidadeGir > 0)
        {
            jogador.leite +=
                quantidadeGir;
        }

        textoEvento.text =
            jogador.nome +
            " sofreu uma Pane no Painel Elétrico e perderá o próximo turno.";

        if (quantidadeGir > 0)
        {
            textoEvento.text +=
                "\nResiliência Tropical: +" +
                quantidadeGir +
                " Leite.";
        }

        MostrarStatusJogador(
            jogadorIndex
        );
    }

    public void ConfirmarUsoDefesa()
    {
        if (
            jogadorDefesaPendente < 0 ||
            cartaDefesaPendente == null
        )
        {
            return;
        }

        int jogadorAnterior =
            jogadorDefesaPendente;

        SituacaoDefesa situacao =
            situacaoDefesaPendente;

        DadosJogador jogador =
            jogadores[jogadorAnterior];

        string nomeDefesa =
            cartaDefesaPendente.titulo;

        jogador.cartasAcao.Remove(
            cartaDefesaPendente
        );

        if (
            situacao ==
            SituacaoDefesa.BlefeDoVaqueiro
        )
        {
            textoEvento.text =
                jogador.nome +
                " usou " +
                nomeDefesa +
                " e impediu o roubo.";

            if (maoCartasUIManager != null)
            {
                maoCartasUIManager.FecharDefesa();
            }

            LimparDefesaPendente();

            ConsumirCartaAtaque();

            return;
        }

        if (
            situacao ==
            SituacaoDefesa.FocoTuberculose
        )
        {
            textoEvento.text =
                jogador.nome +
                " usou " +
                nomeDefesa +
                " e evitou o Foco de Tuberculose Bovina.";
        }
        else if (
            situacao ==
            SituacaoDefesa.PanePainelEletrico
        )
        {
            textoEvento.text =
                jogador.nome +
                " usou " +
                nomeDefesa +
                " e evitou a Pane no Painel Elétrico.";
        }

        if (maoCartasUIManager != null)
        {
            maoCartasUIManager.FecharDefesa();
        }

        LimparDefesaPendente();

        FinalizarDecisaoEventoDefensivo(
            jogadorAnterior
        );
    }

    public void RecusarUsoDefesa()
    {
        if (jogadorDefesaPendente < 0)
        {
            return;
        }

        int jogadorAnterior =
            jogadorDefesaPendente;

        SituacaoDefesa situacao =
            situacaoDefesaPendente;

        if (maoCartasUIManager != null)
        {
            maoCartasUIManager.FecharDefesa();
        }

        LimparDefesaPendente();

        if (
            situacao ==
            SituacaoDefesa.BlefeDoVaqueiro
        )
        {
            ExecutarRouboVaca();

            return;
        }

        if (
            situacao ==
            SituacaoDefesa.FocoTuberculose
        )
        {
            AplicarTuberculose(
                jogadorAnterior
            );
        }
        else if (
            situacao ==
            SituacaoDefesa.PanePainelEletrico
        )
        {
            AplicarPaneEletrica(
                jogadorAnterior
            );
        }

        FinalizarDecisaoEventoDefensivo(
            jogadorAnterior
        );
    }

    void LimparDefesaPendente()
    {
        cartaDefesaPendente = null;
        eventoNegativoPendente = null;

        jogadorDefesaPendente = -1;

        situacaoDefesaPendente =
            SituacaoDefesa.Nenhuma;
    }

    void FinalizarDecisaoEventoDefensivo(
        int jogadorAnterior)
    {
        if (cartaUIManager != null)
        {
            cartaUIManager.FecharEvento();
        }

        MostrarStatusJogador(
            jogadorAnterior
        );

        turnManager.FinalizarTurno();

        MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );
    }

    void ExecutarRouboVaca()
    {
        if (
            atacantePendente < 0 ||
            alvoPendente < 0
        )
        {
            return;
        }

        DadosJogador atacante =
            jogadores[atacantePendente];

        DadosJogador alvo =
            jogadores[alvoPendente];

        if (alvo.rebanho.Count == 0)
        {
            textoEvento.text =
                alvo.nome +
                " não possui animais para serem roubados.";

            ConsumirCartaAtaque();

            return;
        }

        int indiceAleatorio =
            Random.Range(
                0,
                alvo.rebanho.Count
            );

        AnimalDoJogador animalRoubado =
            alvo.rebanho[indiceAleatorio];

        alvo.rebanho.RemoveAt(
            indiceAleatorio
        );

        atacante.rebanho.Add(
            animalRoubado
        );

        textoEvento.text =
            atacante.nome +
            " roubou " +
            animalRoubado.carta.nomeAnimal +
            " de " +
            alvo.nome +
            "!";

        ConsumirCartaAtaque();
    }

    void ConsumirCartaAtaque()
    {
        int atacanteAnterior =
            atacantePendente;

        int alvoAnterior =
            alvoPendente;

        if (
            atacantePendente >= 0 &&
            cartaAtaquePendente != null
        )
        {
            jogadores[
                atacantePendente
            ].cartasAcao.Remove(
                cartaAtaquePendente
            );
        }

        atacantePendente = -1;
        alvoPendente = -1;

        cartaAtaquePendente = null;

        LimparDefesaPendente();

        if (maoCartasUIManager != null)
        {
            maoCartasUIManager.FecharDefesa();
        }

        if (atacanteAnterior >= 0)
        {
            MostrarStatusJogador(
                atacanteAnterior
            );
        }

        if (alvoAnterior >= 0)
        {
            MostrarStatusJogador(
                alvoAnterior
            );
        }
    }

    #endregion

    #region Interceptação de Dados

    public void ExecutarInterceptacaoLeite()
    {
        if (
            atacantePendente < 0 ||
            alvoPendente < 0
        )
        {
            return;
        }

        DadosJogador atacante =
            jogadores[atacantePendente];

        DadosJogador alvo =
            jogadores[alvoPendente];

        int leiteAtacante =
            atacante.leite;

        int leitePremiumAtacante =
            atacante.leitePremium;

        atacante.leite =
            alvo.leite;

        atacante.leitePremium =
            alvo.leitePremium;

        alvo.leite =
            leiteAtacante;

        alvo.leitePremium =
            leitePremiumAtacante;

        textoEvento.text =
            atacante.nome +
            " usou Interceptação de Dados e trocou todo o estoque de leite com " +
            alvo.nome +
            ".";

        if (maoCartasUIManager != null)
        {
            maoCartasUIManager.FecharInterceptacao();
        }

        ConsumirCartaAtaque();
    }

    public void ExecutarInterceptacaoCarne()
    {
        if (
            atacantePendente < 0 ||
            alvoPendente < 0
        )
        {
            return;
        }

        DadosJogador atacante =
            jogadores[atacantePendente];

        DadosJogador alvo =
            jogadores[alvoPendente];

        int carneAtacante =
            atacante.carne;

        int carnePremiumAtacante =
            atacante.carnePremium;

        atacante.carne =
            alvo.carne;

        atacante.carnePremium =
            alvo.carnePremium;

        alvo.carne =
            carneAtacante;

        alvo.carnePremium =
            carnePremiumAtacante;

        textoEvento.text =
            atacante.nome +
            " usou Interceptação de Dados e trocou todo o estoque de carne com " +
            alvo.nome +
            ".";

        if (maoCartasUIManager != null)
        {
            maoCartasUIManager.FecharInterceptacao();
        }

        ConsumirCartaAtaque();
    }

    public void CancelarInterceptacao()
    {
        int jogadorAnterior =
            atacantePendente;

        if (maoCartasUIManager != null)
        {
            maoCartasUIManager.FecharInterceptacao();
        }

        if (
            jogadorAnterior < 0 ||
            jogadorAnterior >= jogadores.Length
        )
        {
            atacantePendente = -1;
            alvoPendente = -1;
            cartaAtaquePendente = null;
            cartaDefesaPendente = null;

            return;
        }

        if (
            jogadorAnterior >= 0 &&
            jogadorAnterior < usouCartaAcaoNesteTurno.Length
        )
        {
            usouCartaAcaoNesteTurno[
                jogadorAnterior
            ] = false;
        }

        atacantePendente = -1;
        alvoPendente = -1;

        cartaAtaquePendente = null;
        cartaDefesaPendente = null;

        textoEvento.text =
            jogadores[jogadorAnterior].nome +
            " cancelou a Interceptação de Dados. " +
            "A carta não foi utilizada.";

        MostrarStatusJogador(
            jogadorAnterior
        );
    }


    #endregion

    #region Controle de turnos das cartas

    public void IniciarNovoTurno(
        int jogadorIndex)
    {
        if (jogadores != null && jogadorIndex >= 0 &&
            jogadorIndex < jogadores.Length)
        {
            jogadores[jogadorIndex].imunidadeNemQueAVacaTussa = false;
            jogadores[jogadorIndex].protecaoQuandoAsVacasCriamAsas = false;
        }
        if (
            jogadorIndex >= 0 &&
            jogadorIndex < usouCartaAcaoNesteTurno.Length
        )
        {
            usouCartaAcaoNesteTurno[
                jogadorIndex
            ] = false;
        }

        if (
            jogadorIndex >= 0 &&
            jogadorIndex < fezNegociacaoNesteTurno.Length
        )
        {
            fezNegociacaoNesteTurno[
                jogadorIndex
            ] = false;
        }

        foreach (
            DadosJogador jogador
            in jogadores
        )
        {
            foreach (
                AnimalDoJogador animal
                in jogador.rebanho
            )
            {
                if (animal != null)
                {
                    animal.protecaoUsadaNesteTurno =
                        false;
                }
            }
        }
    }

    #endregion
}