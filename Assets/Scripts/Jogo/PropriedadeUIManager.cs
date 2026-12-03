using UnityEngine;
using UnityEngine.UI;

public class PropriedadeUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;
    public DadoController dadoController;

    [Header("Painel")]
    public GameObject painelPropriedade;

    [Header("Textos")]
    public Text textoTitulo;
    public Text textoTipo;
    public Text textoPreco;
    public Text textoArrendamento;

    [Header("Botões")]
    public Button botaoComprar;
    public Button botaoRecusar;

    void Start()
    {
        if (painelPropriedade != null)
        {
            painelPropriedade.SetActive(false);
        }
    }

    public void MostrarPropriedade(
        Propriedade propriedade)
    {
        if (propriedade == null)
        {
            return;
        }

        if (painelPropriedade != null)
        {
            painelPropriedade.SetActive(true);
        }

        if (textoTitulo != null)
        {
            textoTitulo.text =
                propriedade.nomePropriedade;
        }

        if (textoTipo != null)
        {
            textoTipo.text =
                "Tipo: " +
                propriedade.GetNomeTipo();
        }

        if (textoPreco != null)
        {
            textoPreco.text =
                "Preço de compra: $" +
                propriedade.precoCompra;
        }

        if (textoArrendamento != null)
        {
            textoArrendamento.text =
                "Arrendamento: $" +
                propriedade.arrendamentoPorAnimal +
                " por animal";
        }

        if (botaoComprar != null)
        {
            botaoComprar.interactable = true;
        }

        if (botaoRecusar != null)
        {
            botaoRecusar.interactable = true;
        }
    }

    public void Comprar()
    {
        if (gameManager != null)
        {
            gameManager.ComprarPropriedadePendente();
        }
    }

    public void Recusar()
    {
        if (gameManager != null)
        {
            gameManager.RecusarPropriedadePendente();
        }
    }

    public void FecharPropriedade()
    {
        if (painelPropriedade != null)
        {
            painelPropriedade.SetActive(false);
        }
    }
}