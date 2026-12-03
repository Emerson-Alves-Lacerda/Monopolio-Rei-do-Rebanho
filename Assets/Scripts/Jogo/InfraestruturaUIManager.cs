using UnityEngine;
using UnityEngine.UI;

public class InfraestruturaUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;
    public DadoController dadoController;

    [Header("Painel Fazenda")]
    public GameObject painelInfraestrutura;

    [Header("Cabeçalho")]
    public Text textoTitulo;
    public Text textoDinheiro;
    public Text textoPatrimonio;
    public Text textoLinhagens;

    [Header("Rebanho")]
    public Text textoRebanho;

    [Header("Propriedades")]
    public Text textoPastos;

    [Header("Efeitos")]
    public Text textoEfeitos;

    [Header("Compatibilidade")]
    public Button botaoDado;

    void Start()
    {
        if (painelInfraestrutura != null)
        {
            painelInfraestrutura.SetActive(false);
        }
    }

    public void AbrirInfraestrutura()
    {
        if (gameManager != null)
        {
            gameManager.AbrirInfraestruturaAtual();
        }
    }

    public void MostrarInfraestrutura(
        string nomeJogador,
        int dinheiro,
        int patrimonio,
        int metaPatrimonio,
        int linhagens,
        int metaLinhagens,
        string resumoRebanho,
        string resumoPropriedades,
        string resumoEfeitos)
    {
        if (painelInfraestrutura != null)
            painelInfraestrutura.SetActive(true);

        if (textoTitulo != null)
            textoTitulo.text = "FAZENDA - " + nomeJogador;

        if (textoDinheiro != null)
            textoDinheiro.text =
                "Dinheiro disponível: $" + dinheiro;

        if (textoPatrimonio != null)
            textoPatrimonio.text =
                "Patrimônio: $" + patrimonio +
                " / $" + metaPatrimonio;

        if (textoLinhagens != null)
            textoLinhagens.text =
                "Linhagens Puras: " + linhagens +
                " / " + metaLinhagens;

        if (textoRebanho != null)
            textoRebanho.text = resumoRebanho;

        if (textoPastos != null)
            textoPastos.text = resumoPropriedades;

        if (textoEfeitos != null)
            textoEfeitos.text = resumoEfeitos;

        if (botaoDado != null)
            botaoDado.interactable = false;
    }

    public void FecharInfraestrutura()
    {
        if (painelInfraestrutura != null)
        {
            painelInfraestrutura.SetActive(false);
        }

        if (dadoController != null)
        {
            dadoController.TentarLiberarDado();
        }
        else if (botaoDado != null)
        {
            botaoDado.interactable = true;
        }
    }
}