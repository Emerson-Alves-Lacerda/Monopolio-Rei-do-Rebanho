using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EventosInterativosUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;
    public Button botaoDado;

    [Header("All-In no Leilão")]
    public GameObject painelLeilao;
    public Text textoTituloLeilao;
    public Text textoAnimalLeilao;
    public Text textoJogadorLance;
    public Text textoMensagemLeilao;
    public Image imagemAnimalLeilao;
    public InputField inputLance;

    [Header("Mercado Clandestino")]
    public GameObject painelMercadoClandestino;
    public Text textoTituloMercado;
    public Text textoDescricaoMercado;
    public Text textoErroMercado;
    public Dropdown dropdownAlvo;
    public Dropdown dropdownTipoTroca;
    public Dropdown dropdownQuantidade;

    void Start()
    {
        painelLeilao.SetActive(false);
        painelMercadoClandestino.SetActive(false);

        PrepararOpcoesFixasMercado();
    }

    public void MostrarLeilao(
        CartaAnimal animal,
        string nomeJogador,
        int dinheiroJogador)
    {
        painelMercadoClandestino.SetActive(false);
        painelLeilao.SetActive(true);

        textoTituloLeilao.text =
            "ALL-IN NO LEILÃO";

        textoAnimalLeilao.text =
            animal.nomeAnimal +
            "\nPreço da carta: $" +
            animal.preco;

        imagemAnimalLeilao.sprite =
            animal.imagem;

        imagemAnimalLeilao.enabled =
            animal.imagem != null;

        PrepararProximoLance(
            nomeJogador,
            dinheiroJogador
        );

        botaoDado.interactable =
            false;
    }

    public void PrepararProximoLance(
        string nomeJogador,
        int dinheiroJogador)
    {
        textoJogadorLance.text =
            nomeJogador +
            "\nDinheiro disponível: $" +
            dinheiroJogador;

        textoMensagemLeilao.text =
            "Digite seu lance secreto.\n" +
            "Use 0 para não apostar.";

        inputLance.text =
            "";

        inputLance.ActivateInputField();
    }

    public void ConfirmarLance()
    {
        if (gameManager == null)
        {
            return;
        }

        int valor = 0;

        if (
            string.IsNullOrEmpty(
                inputLance.text
            )
        )
        {
            valor = 0;
        }
        else if (
            !int.TryParse(
                inputLance.text,
                out valor
            )
        )
        {
            MostrarErroLeilao(
                "Digite apenas números inteiros."
            );

            return;
        }

        gameManager.RegistrarLanceLeilao(
            valor
        );
    }

    public void MostrarErroLeilao(
        string mensagem)
    {
        textoMensagemLeilao.text =
            mensagem;
    }

    void PrepararOpcoesFixasMercado()
    {
        dropdownTipoTroca.ClearOptions();

        dropdownTipoTroca.AddOptions(
            new List<string>
            {
                "Dar Leite / Receber Carne",
                "Dar Carne / Receber Leite"
            }
        );

        dropdownQuantidade.ClearOptions();

        dropdownQuantidade.AddOptions(
            new List<string>
            {
                "1",
                "2",
                "3"
            }
        );
    }

    public void MostrarMercadoClandestino(
        string nomeJogador,
        List<string> nomesAlvos)
    {
        painelLeilao.SetActive(false);
        painelMercadoClandestino.SetActive(true);

        textoTituloMercado.text =
            "MERCADO CLANDESTINO";

        textoDescricaoMercado.text =
            nomeJogador +
            ", escolha um jogador, o tipo de troca e a quantidade.";

        textoErroMercado.text =
            "";

        dropdownAlvo.ClearOptions();

        if (
            nomesAlvos != null &&
            nomesAlvos.Count > 0
        )
        {
            dropdownAlvo.AddOptions(
                nomesAlvos
            );
        }

        dropdownTipoTroca.value =
            0;

        dropdownQuantidade.value =
            0;

        botaoDado.interactable =
            false;
    }

    public void ConfirmarTrocaMercadoClandestino()
    {
        if (
            gameManager == null ||
            dropdownAlvo.options.Count == 0
        )
        {
            return;
        }

        int quantidade =
            dropdownQuantidade.value +
            1;

        gameManager.ConfirmarMercadoClandestino(
            dropdownAlvo.value,
            dropdownTipoTroca.value,
            quantidade
        );
    }

    public void MostrarErroMercadoClandestino(
        string mensagem)
    {
        textoErroMercado.text =
            mensagem;
    }

    public void FecharTodos()
    {
        painelLeilao.SetActive(false);
        painelMercadoClandestino.SetActive(false);

        botaoDado.interactable =
            true;
    }
}