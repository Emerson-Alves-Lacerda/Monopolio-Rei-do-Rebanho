using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NegociacaoUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;
    public Button botaoDado;

    [Header("Painel de Proposta")]
    public GameObject painelNegociacao;
    public Text textoTitulo;
    public Text textoRecursosOrigem;
    public Text textoRecursosAlvo;
    public Text textoErroProposta;

    [Header("Seleção de Jogador")]
    public Dropdown dropdownAlvo;

    [Header("O que você oferece")]
    public Dropdown dropdownAnimalOferecido;
    public InputField inputDinheiroOferecido;
    public InputField inputLeiteOferecido;
    public InputField inputCarneOferecida;

    [Header("O que você pede")]
    public Dropdown dropdownAnimalPedido;
    public InputField inputDinheiroPedido;
    public InputField inputLeitePedido;
    public InputField inputCarnePedida;

    [Header("Painel de Resposta")]
    public GameObject painelResposta;
    public Text textoResumoResposta;
    public Text textoErroResposta;

    void Start()
    {
        if (painelNegociacao != null)
        {
            painelNegociacao.SetActive(
                false
            );
        }

        if (painelResposta != null)
        {
            painelResposta.SetActive(
                false
            );
        }
    }

    public void AbrirNegociacao()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.AbrirNegociacaoAtual();
    }

    public void MostrarNegociacao(
        string nomeOrigem,
        int dinheiroOrigem,
        int leiteOrigem,
        int carneOrigem,
        List<string> nomesAlvos,
        List<string> animaisOrigem)
    {
        painelResposta.SetActive(
            false
        );

        painelNegociacao.SetActive(
            true
        );

        textoTitulo.text =
            "NEGOCIAÇÃO - " +
            nomeOrigem;

        textoRecursosOrigem.text =
            "Seus recursos\n" +
            "Dinheiro: $" +
            dinheiroOrigem +
            " | Leite: " +
            leiteOrigem +
            " | Carne: " +
            carneOrigem;

        textoErroProposta.text =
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

        dropdownAnimalOferecido.ClearOptions();

        if (
            animaisOrigem != null &&
            animaisOrigem.Count > 0
        )
        {
            dropdownAnimalOferecido.AddOptions(
                animaisOrigem
            );
        }

        LimparCamposNumericos();

        dropdownAlvo.value =
            0;

        dropdownAnimalOferecido.value =
            0;

        if (botaoDado != null)
        {
            botaoDado.interactable =
                false;
        }
    }
    public void AtualizarDadosAlvo(
        string nomeAlvo,
        int dinheiroAlvo,
        int leiteAlvo,
        int carneAlvo,
        List<string> animaisAlvo)
    {
        textoRecursosAlvo.text =
            nomeAlvo +
            "\nDinheiro: $" +
            dinheiroAlvo +
            " | Leite: " +
            leiteAlvo +
            " | Carne: " +
            carneAlvo;

        dropdownAnimalPedido.ClearOptions();

        if (
            animaisAlvo != null &&
            animaisAlvo.Count > 0
        )
        {
            dropdownAnimalPedido.AddOptions(
                animaisAlvo
            );
        }

        dropdownAnimalPedido.value =
            0;

        textoErroProposta.text =
            "";
    }

    public void AoMudarAlvo(
        int indiceOpcao)
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.AtualizarAlvoNegociacao(
            indiceOpcao
        );
    }

    public void EnviarProposta()
    {
        if (gameManager == null)
        {
            return;
        }

        int dinheiroOferecido;
        int leiteOferecido;
        int carneOferecida;

        int dinheiroPedido;
        int leitePedido;
        int carnePedida;

        if (
            !LerInteiroNaoNegativo(
                inputDinheiroOferecido,
                out dinheiroOferecido
            ) ||
            !LerInteiroNaoNegativo(
                inputLeiteOferecido,
                out leiteOferecido
            ) ||
            !LerInteiroNaoNegativo(
                inputCarneOferecida,
                out carneOferecida
            ) ||
            !LerInteiroNaoNegativo(
                inputDinheiroPedido,
                out dinheiroPedido
            ) ||
            !LerInteiroNaoNegativo(
                inputLeitePedido,
                out leitePedido
            ) ||
            !LerInteiroNaoNegativo(
                inputCarnePedida,
                out carnePedida
            )
        )
        {
            MostrarErroProposta(
                "Preencha os valores apenas com números inteiros iguais ou maiores que zero."
            );

            return;
        }

        gameManager.ProporNegociacao(
            dropdownAlvo.value,
            dropdownAnimalOferecido.value,
            dinheiroOferecido,
            leiteOferecido,
            carneOferecida,
            dropdownAnimalPedido.value,
            dinheiroPedido,
            leitePedido,
            carnePedida
        );
    }

    bool LerInteiroNaoNegativo(
        InputField campo,
        out int valor)
    {
        valor = 0;

        if (campo == null)
        {
            return true;
        }

        if (
            string.IsNullOrEmpty(
                campo.text
            )
        )
        {
            valor = 0;

            return true;
        }

        if (
            !int.TryParse(
                campo.text,
                out valor
            )
        )
        {
            return false;
        }

        return valor >= 0;
    }

    public void MostrarErroProposta(
        string mensagem)
    {
        textoErroProposta.text =
            mensagem;
    }

    public void MostrarRespostaNegociacao(
        string resumo)
    {
        painelNegociacao.SetActive(
            false
        );

        painelResposta.SetActive(
            true
        );

        textoResumoResposta.text =
            resumo;

        textoErroResposta.text =
            "";
    }

    public void AceitarProposta()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.AceitarNegociacao();
    }

    public void RecusarProposta()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.RecusarNegociacao();
    }

    public void MostrarErroResposta(
        string mensagem)
    {
        textoErroResposta.text =
            mensagem;
    }

    public void CancelarAntesDeEnviar()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.CancelarNegociacaoAtual();
    }

    public void FecharTodos()
    {
        painelNegociacao.SetActive(
            false
        );

        painelResposta.SetActive(
            false
        );

        if (botaoDado != null)
        {
            botaoDado.interactable =
                true;
        }
    }

    void LimparCamposNumericos()
    {
        inputDinheiroOferecido.text =
            "";

        inputLeiteOferecido.text =
            "";

        inputCarneOferecida.text =
            "";

        inputDinheiroPedido.text =
            "";

        inputLeitePedido.text =
            "";

        inputCarnePedida.text =
            "";
    }
}
