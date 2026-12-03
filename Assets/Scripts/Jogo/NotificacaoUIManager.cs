using UnityEngine;
using UnityEngine.UI;

public class NotificacaoUIManager : MonoBehaviour
{
    [Header("Painel de Notificação")]
    public GameObject painelNotificacao;
    public Text textoTitulo;
    public Text textoMensagem;

    [Header("Fonte dos acontecimentos")]
    [Tooltip("Arraste aqui o Text antigo que o GameManager usa como textoEvento.")]
    public Text textoEventoObservado;

    [Header("Painel Carta Animal")]
    [Tooltip("Arraste aqui o PainelCartaAnimal.")]
    public GameObject painelCartaAnimalObservado;

    [Tooltip("Text que mostra o nome do animal no PainelCartaAnimal.")]
    public Text textoNomeAnimal;

    [Tooltip("Text que mostra a aptidão do animal.")]
    public Text textoAptidaoAnimal;

    [Tooltip("Text que mostra a produção do animal.")]
    public Text textoProducaoAnimal;

    [Tooltip("Text que mostra a habilidade/característica do animal.")]
    public Text textoHabilidadeAnimal;

    [Tooltip("Opcional: outro Text de característica/descrição, se existir.")]
    public Text textoCaracteristicaAnimal;

    [Tooltip("Text que mostra o preço do animal.")]
    public Text textoPrecoAnimal;

    [Header("Comportamento")]
    [Tooltip("Mantém a caixa de notificação sempre visível.")]
    public bool manterPainelVisivel = true;

    private string ultimoTextoEvento = "";
    private bool mostrandoAnimal = false;

    void Start()
    {
        if (painelNotificacao != null)
        {
            painelNotificacao.SetActive(
                manterPainelVisivel
            );
        }

        if (textoEventoObservado != null)
        {
            ultimoTextoEvento =
                textoEventoObservado.text;
        }

        AtualizarNotificacaoInicial();
    }

    void Update()
    {
        if (
            painelCartaAnimalObservado != null &&
            painelCartaAnimalObservado.activeInHierarchy
        )
        {
            mostrandoAnimal = true;

            MostrarInformacoesDoAnimal();

            return;
        }

        if (mostrandoAnimal)
        {
            mostrandoAnimal = false;

            SincronizarEventoAtual();

            return;
        }

        ObservarEvento();
    }

    void AtualizarNotificacaoInicial()
    {
        if (
            textoEventoObservado != null &&
            !string.IsNullOrEmpty(
                textoEventoObservado.text
            )
        )
        {
            MostrarTexto(
                "ACONTECIMENTO",
                textoEventoObservado.text
            );
        }
        else
        {
            MostrarTexto(
                "JOGO",
                "Aguardando o início da partida."
            );
        }
    }

    void ObservarEvento()
    {
        if (textoEventoObservado == null)
        {
            return;
        }

        string atual =
            textoEventoObservado.text;

        if (
            atual == ultimoTextoEvento ||
            string.IsNullOrEmpty(atual)
        )
        {
            return;
        }

        ultimoTextoEvento =
            atual;

        MostrarTexto(
            "ACONTECIMENTO",
            atual
        );
    }

    void SincronizarEventoAtual()
    {
        if (
            textoEventoObservado == null ||
            string.IsNullOrEmpty(
                textoEventoObservado.text
            )
        )
        {
            return;
        }

        ultimoTextoEvento =
            textoEventoObservado.text;

        MostrarTexto(
            "ACONTECIMENTO",
            ultimoTextoEvento
        );
    }

    void MostrarInformacoesDoAnimal()
    {
        string mensagem = "";

        AdicionarTexto(
            ref mensagem,
            textoNomeAnimal
        );

        AdicionarTexto(
            ref mensagem,
            textoAptidaoAnimal
        );

        AdicionarTexto(
            ref mensagem,
            textoProducaoAnimal
        );

        AdicionarTexto(
            ref mensagem,
            textoHabilidadeAnimal
        );

        AdicionarTexto(
            ref mensagem,
            textoCaracteristicaAnimal
        );

        AdicionarTexto(
            ref mensagem,
            textoPrecoAnimal
        );

        if (string.IsNullOrEmpty(mensagem))
        {
            mensagem =
                "Informações do animal indisponíveis.";
        }

        MostrarTexto(
            "ANIMAL",
            mensagem
        );
    }

    void AdicionarTexto(
        ref string destino,
        Text origem)
    {
        if (
            origem == null ||
            string.IsNullOrEmpty(
                origem.text
            )
        )
        {
            return;
        }

        if (!string.IsNullOrEmpty(destino))
        {
            destino +=
                "\n";
        }

        destino +=
            origem.text;
    }

    public void MostrarNotificacao(
        string titulo,
        string mensagem)
    {
        if (string.IsNullOrEmpty(mensagem))
        {
            return;
        }

        MostrarTexto(
            titulo,
            mensagem
        );
    }

    public void MostrarCasa(
        Casa casa)
    {
        if (casa == null)
        {
            return;
        }

        string nomeCasa =
            string.IsNullOrEmpty(
                casa.nomeCasa
            )
            ? casa.gameObject.name
            : casa.nomeCasa;

        string mensagem =
            nomeCasa +
            "\nTipo: " +
            GetNomeTipoCasa(
                casa.tipo
            );

        MostrarTexto(
            "CASA",
            mensagem
        );
    }

    void MostrarTexto(
        string titulo,
        string mensagem)
    {
        if (painelNotificacao != null)
        {
            painelNotificacao.SetActive(
                true
            );
        }

        if (textoTitulo != null)
        {
            textoTitulo.text =
                titulo;
        }

        if (textoMensagem != null)
        {
            textoMensagem.text =
                mensagem;
        }
    }

    string GetNomeTipoCasa(
        TipoCasa tipo)
    {
        switch (tipo)
        {
            case TipoCasa.Pasto:
                return "Pasto";

            case TipoCasa.CompraAnimal:
                return "Compra de Animal";

            case TipoCasa.VendaInsumos:
                return "Venda de Insumos";

            case TipoCasa.Acao:
                return "Ação";

            case TipoCasa.VantagemPenalidade:
                return "Vantagem / Penalidade";

            case TipoCasa.Especial:
                return "Especial";

            case TipoCasa.Alimentacao:
                return "Alimentação";

            case TipoCasa.Mercado:
                return "Mercado";

            case TipoCasa.Compra:
                return "Compra";

            case TipoCasa.Manejo:
                return "Manejo";

            case TipoCasa.Evento:
                return "Evento";

            case TipoCasa.Desafio:
                return "Desafio";

            default:
                return tipo.ToString();
        }
    }
}
