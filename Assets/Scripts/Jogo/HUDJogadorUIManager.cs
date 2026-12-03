using UnityEngine;
using UnityEngine.UI;

public class HUDJogadorUIManager : MonoBehaviour
{
    [Header("Identificação")]
    public Text textoNomeJogador;
    public Text textoDinheiro;

    [Header("Condições de Vitória")]
    public Text textoPatrimonio;
    public Slider barraPatrimonio;

    public Text textoLinhagens;
    public Slider barraLinhagens;

    [Header("Recursos")]
    public Text textoLeite;
    public Text textoCarne;

    [Header("Resumo")]
    public Text textoAnimais;

    public Text textoPastos;

    public Text textoCartas;

    [Header("Opcional - progresso das demais condições")]
    public Text textoOutrasCondicoes;

    public void AtualizarHUD(
        string nomeJogador,
        int dinheiro,
        int patrimonio,
        int metaPatrimonio,
        int linhagens,
        int metaLinhagens,
        int leiteTotal,
        int leitePremium,
        int carneTotal,
        int carnePremium,
        int quantidadeAnimais,
        int quantidadePropriedades,
        int quantidadeCartas)
    {
        if (textoNomeJogador != null)
            textoNomeJogador.text = nomeJogador;

        if (textoDinheiro != null)
            textoDinheiro.text = "Dinheiro: $" + dinheiro;

        if (textoPatrimonio != null)
            textoPatrimonio.text =
                "Dinheiro em caixa: $" + patrimonio +
                " / $" + metaPatrimonio;

        if (barraPatrimonio != null)
        {
            barraPatrimonio.minValue = 0f;
            barraPatrimonio.maxValue = Mathf.Max(1, metaPatrimonio);
            barraPatrimonio.value = Mathf.Clamp(
                patrimonio,
                0,
                Mathf.Max(1, metaPatrimonio)
            );
        }

        if (textoLinhagens != null)
            textoLinhagens.text =
                "Rei da Genética (puros): " + linhagens +
                " / " + metaLinhagens;

        if (barraLinhagens != null)
        {
            barraLinhagens.wholeNumbers = true;
            barraLinhagens.minValue = 0f;
            barraLinhagens.maxValue = Mathf.Max(1, metaLinhagens);
            barraLinhagens.value = Mathf.Clamp(
                linhagens,
                0,
                Mathf.Max(1, metaLinhagens)
            );
        }

        if (textoLeite != null)
            textoLeite.text =
                "Leite: " + leiteTotal +
                "  |  Premium: " + leitePremium;

        if (textoCarne != null)
            textoCarne.text =
                "Carne: " + carneTotal +
                "  |  Premium: " + carnePremium;

        if (textoAnimais != null)
            textoAnimais.text =
                "Animais: " + quantidadeAnimais;

        if (textoPastos != null)
            textoPastos.text =
                "Propriedades: " + quantidadePropriedades;

        if (textoCartas != null)
            textoCartas.text =
                "Cartas: " + quantidadeCartas;
    }

    public void AtualizarOutrasCondicoes(string resumo)
    {
        if (textoOutrasCondicoes != null)
            textoOutrasCondicoes.text = resumo;
    }
}