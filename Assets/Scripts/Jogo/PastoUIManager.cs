using UnityEngine;
using UnityEngine.UI;

public class PastoUIManager : MonoBehaviour
{
    public GameObject painelPasto;

    public Text textoNome;
    public Text textoPreco;
    public Text textoTaxa;

    public Button botaoDado;

    void Start()
    {
        painelPasto.SetActive(false);
    }

    public void MostrarPasto(Pasto pasto)
    {
        painelPasto.SetActive(true);

        textoNome.text =
            pasto.nomePasto;

        textoPreco.text =
            "Preço: $" + pasto.precoCompra;

        textoTaxa.text =
            "Arrendamento: $" +
            pasto.taxaArrendamento;

        botaoDado.interactable = false;
    }

    public void FecharPasto()
    {
        painelPasto.SetActive(false);

        botaoDado.interactable = true;
    }
}