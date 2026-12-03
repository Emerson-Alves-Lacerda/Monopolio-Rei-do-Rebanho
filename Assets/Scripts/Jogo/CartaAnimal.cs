using UnityEngine;

public enum AptidaoAnimal
{
    Leite,
    Carne,
    Mista
}

public enum HabilidadeAnimal
{
    CascaGrossa,            // Nelore
    MarmoreioSuperior,      // Wagyu
    InstintoProtetor,       // Texas Longhorn
    MetabolismoSensivel,    // Holandesa
    PastejoLeve,            // Jersey
    ResilienciaTropical,    // Gir Leiteiro
    ForcaIndomavel,         // Beefalo
    LeitePremium            // Pardo-Suíço
}

[CreateAssetMenu(
    fileName = "NovoAnimal",
    menuName = "Jogo/Cartas/Animal"
)]
public class CartaAnimal : ScriptableObject
{
    [Header("Identificação")]
    public string nomeAnimal;

    public AptidaoAnimal aptidao;

    [TextArea(2, 5)]
    public string caracteristicaPrincipal;

    [TextArea(2, 5)]
    public string descricaoHabilidade;

    public HabilidadeAnimal habilidade;


    [Header("Produção")]
    public int producaoLeite;
    public int producaoCarne;


    [Header("Compra")]
    public int preco;


    [Header("Carta")]
    public bool linhagemPura;

    public Sprite imagem;
}