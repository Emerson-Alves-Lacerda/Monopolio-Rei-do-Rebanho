using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelecaoAnimalUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;

    [Header("Painel")]
    public GameObject painelSelecao;
    public Text textoTitulo;
    public Text textoDescricao;
    public Dropdown dropdownAnimais;

    [Header("Controle")]
    public Button botaoDado;

    void Start()
    {
        painelSelecao.SetActive(false);
    }

    public void MostrarMarcaMistica(
        string nomeJogador,
        List<string> nomesAnimais)
    {
        MostrarSelecao(
            "MARCA MÍSTICA",
            nomeJogador +
            ", escolha um animal para receber a Marca Mística.\n" +
            "A produção desse animal será dobrada.",
            nomesAnimais
        );
    }

    public void MostrarGeneticaDePonta(
        string nomeJogador,
        List<string> nomesAnimais)
    {
        MostrarSelecao(
            "GENÉTICA DE PONTA",
            nomeJogador +
            ", escolha um animal comum para receber o aprimoramento genético.\n" +
            "A produção desse animal será dobrada.",
            nomesAnimais
        );
    }

    void MostrarSelecao(
        string titulo,
        string descricao,
        List<string> nomesAnimais)
    {
        painelSelecao.SetActive(true);

        textoTitulo.text =
            titulo;

        textoDescricao.text =
            descricao;

        dropdownAnimais.ClearOptions();

        if (
            nomesAnimais != null &&
            nomesAnimais.Count > 0
        )
        {
            dropdownAnimais.AddOptions(
                nomesAnimais
            );
        }

        botaoDado.interactable =
            false;
    }

    public void ConfirmarSelecaoMarcaMistica()
    {
        if (
            gameManager == null ||
            dropdownAnimais.options.Count == 0
        )
        {
            return;
        }

        gameManager.ConfirmarSelecaoAnimalEspecial(
            dropdownAnimais.value
        );
    }

    public void FecharSelecao()
    {
        painelSelecao.SetActive(false);

        botaoDado.interactable =
            true;
    }
}
