using UnityEngine;
using UnityEngine.UI;

public class EspecialUIManager : MonoBehaviour
{
    public GameObject painelElite;

    public Text textoEstoque;
    public Text textoValorLeite;
    public Text textoValorCarne;

    public Button botaoDado;

    void Start()
    {
        painelElite.SetActive(false);
    }

    public void MostrarElite(
        DadosJogador jogador,
        int valorLeite,
        int valorCarne)
    {
        painelElite.SetActive(true);

        int totalLeite =
            jogador.leite +
            jogador.leitePremium;

        int totalCarne =
            jogador.carne +
            jogador.carnePremium;

        textoEstoque.text =
            "Leite disponível: " +
            totalLeite +
            "\nCarne disponível: " +
            totalCarne;

        textoValorLeite.text =
            "Venda de leite: $" +
            valorLeite;

        textoValorCarne.text =
            "Venda de carne: $" +
            valorCarne;

        botaoDado.interactable = false;
    }

    public void FecharElite()
    {
        painelElite.SetActive(false);

        botaoDado.interactable = true;
    }
}