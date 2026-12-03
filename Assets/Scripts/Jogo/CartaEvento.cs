using UnityEngine;

public enum GrupoCartaEvento
{
    Acao,
    Efeito
}

public enum TipoCartaEvento
{
    // AÇÃO
    Ofensiva,
    Defensiva,

    // EFEITO
    Positiva,
    Negativa,
    Desafio,
    Neutra
}

public enum EfeitoCartaEvento
{
    Nenhum,

    // DEFENSIVAS
    CercaEletricaReforcada,
    CertificadoSanitario,
    SeguroMaquinario,

    // OFENSIVAS
    BlefeDoVaqueiro,
    InterceptacaoDeDados,
    SabotagemQuimica,

    // POSITIVAS
    GeneticaDePonta,
    SistemaDeEstoqueEficiente,
    BoletimMeteorologico,
    MentalidadeLucrativa,

    // NEGATIVAS
    FocoDeTuberculoseBovina,
    PaneNoPainelEletrico,
    DegradacaoDoSolo,
    QuedaNaBolsa,

    // DESAFIOS / INTERATIVAS
    MarcaMistica,
    AllInNoLeilao,
    MercadoClandestino
}

[CreateAssetMenu(
    fileName = "NovaCartaEvento",
    menuName = "Jogo/Cartas/Evento"
)]
public class CartaEvento : ScriptableObject
{
    [Header("Identificação")]
    public string titulo;

    [TextArea(3, 7)]
    public string descricao;

    public GrupoCartaEvento grupo;
    public TipoCartaEvento tipo;
    public EfeitoCartaEvento efeito;

    [Header("Valor")]
    public int valor;

    [Header("Visual")]
    public Sprite imagem;
}