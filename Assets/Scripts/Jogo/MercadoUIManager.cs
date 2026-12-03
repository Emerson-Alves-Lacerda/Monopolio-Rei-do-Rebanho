using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MercadoUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;

    [Header("Painel - Casa de Venda")]
    public GameObject painelMercado;
    public Text textoTituloMercado;
    public Text textoEstoque;
    public Text textoValorEstoque;
    public Text textoStatusVenda;

    [Header("Venda de insumos")]
    public Button botaoVenderInsumos;

    [Header("Colocar animal no Mercado Central")]
    public Dropdown dropdownAnimalVenda;
    public InputField inputPrecoAnimal;
    public Button botaoColocarAnimalVenda;

    [Header("Venda de propriedade ao banco")]
    public Dropdown dropdownPropriedadeVenda;
    public Button botaoVenderPropriedade;

    [Header("Finalizar Casa de Venda")]
    public Button botaoFecharMercado;

    [Header("Painel - Compra de Animal")]
    public GameObject painelCompraAnimal;
    public Text textoTituloCompraAnimal;
    public Text textoInstrucaoCompraAnimal;
    public Text textoPrecoMaco;
    public Button botaoComprarDoMaco;

    [Header("Mercado Central")]
    public Dropdown dropdownOfertasMercado;
    public Text textoDetalhesOferta;
    public Button botaoComprarOferta;
    public Text textoStatusCompra;

    [Header("Finalizar Compra")]
    public Button botaoFecharCompraAnimal;

    private int jogadorVendaAtual = -1;
    private int jogadorCompraAtual = -1;

    private List<AnimalDoJogador> animaisVenda =
        new List<AnimalDoJogador>();

    private List<Propriedade> propriedadesVenda =
        new List<Propriedade>();

    private List<OfertaAnimalMercado> ofertasVisiveis =
        new List<OfertaAnimalMercado>();

    void Start()
    {
        if (painelMercado != null)
        {
            painelMercado.SetActive(false);
        }

        if (painelCompraAnimal != null)
        {
            painelCompraAnimal.SetActive(false);
        }
    }

    public void MostrarMercadoVenda(
        int jogadorIndex)
    {
        jogadorVendaAtual =
            jogadorIndex;

        if (painelMercado != null)
        {
            painelMercado.SetActive(true);
        }

        if (textoStatusVenda != null)
        {
            textoStatusVenda.text =
                "Você pode usar mais de uma opção antes de fechar esta tela.";
        }

        AtualizarMercadoVenda();
    }

    public void MostrarMercado(
        DadosJogador jogador,
        int precoLeite,
        int precoCarne,
        int multiplicadorPremium,
        int valorVenda)
    {
        if (gameManager == null)
        {
            return;
        }

        MostrarMercadoVenda(
            gameManager.GetJogadorAtualIndex()
        );
    }

    public void AtualizarMercadoVenda()
    {
        if (
            gameManager == null ||
            jogadorVendaAtual < 0
        )
        {
            return;
        }

        if (textoTituloMercado != null)
        {
            textoTituloMercado.text =
                "VENDA - " +
                gameManager.GetNomeJogador(
                    jogadorVendaAtual
                );
        }

        if (textoEstoque != null)
        {
            textoEstoque.text =
                gameManager.GetResumoEstoqueMercado(
                    jogadorVendaAtual
                );
        }

        int valorEstoque =
            gameManager.GetValorEstoqueProximaVenda(
                jogadorVendaAtual
            );

        if (textoValorEstoque != null)
        {
            textoValorEstoque.text =
                "Valor de venda dos insumos: $" + valorEstoque +
                (gameManager.TemGeneticaPremium(jogadorVendaAtual) && valorEstoque > 0
                    ? " (Genética Premium ×3)" : "");
        }

        if (botaoVenderInsumos != null)
        {
            botaoVenderInsumos.interactable =
                valorEstoque > 0;
        }

        AtualizarAnimaisVenda();
        AtualizarPropriedadesVenda();
    }

    void AtualizarAnimaisVenda()
    {
        animaisVenda =
            gameManager.GetAnimaisJogadorParaMercado(
                jogadorVendaAtual
            );

        if (dropdownAnimalVenda != null)
        {
            dropdownAnimalVenda.ClearOptions();

            List<string> opcoes =
                new List<string>();

            for (int i = 0;
                 i < animaisVenda.Count;
                 i++)
            {
                AnimalDoJogador animal =
                    animaisVenda[i];

                if (
                    animal == null ||
                    animal.carta == null
                )
                {
                    opcoes.Add("Animal inválido");
                    continue;
                }

                string nome =
                    animal.carta.nomeAnimal;

                if (animal.carta.linhagemPura)
                {
                    nome += " [Linhagem Pura]";
                }

                if (animal.geneticaDePonta)
                {
                    nome += " [Genética de Ponta]";
                }

                if (animal.marcaMistica)
                {
                    nome += " [Marca Mística]";
                }

                opcoes.Add(nome);
            }

            if (opcoes.Count == 0)
            {
                opcoes.Add("Nenhum animal disponível");
            }

            dropdownAnimalVenda.AddOptions(
                opcoes
            );

            dropdownAnimalVenda.value = 0;
            dropdownAnimalVenda.RefreshShownValue();
        }

        bool podeAnunciar =
            animaisVenda.Count > 0 &&
            !gameManager.JaColocouAnimalMercadoNestaVisita();

        if (botaoColocarAnimalVenda != null)
        {
            botaoColocarAnimalVenda.interactable =
                podeAnunciar;
        }

        if (inputPrecoAnimal != null)
        {
            inputPrecoAnimal.interactable =
                podeAnunciar;
        }
    }

    void AtualizarPropriedadesVenda()
    {
        propriedadesVenda =
            gameManager.GetPropriedadesJogadorParaVenda(
                jogadorVendaAtual
            );

        if (dropdownPropriedadeVenda != null)
        {
            dropdownPropriedadeVenda.ClearOptions();

            List<string> opcoes =
                new List<string>();

            for (int i = 0;
                 i < propriedadesVenda.Count;
                 i++)
            {
                Propriedade propriedade =
                    propriedadesVenda[i];

                if (propriedade == null)
                {
                    opcoes.Add("Propriedade inválida");
                    continue;
                }

                opcoes.Add(
                    propriedade.nomePropriedade +
                    " - Banco paga $" +
                    propriedade.precoCompra
                );
            }

            if (opcoes.Count == 0)
            {
                opcoes.Add("Nenhuma propriedade disponível");
            }

            dropdownPropriedadeVenda.AddOptions(
                opcoes
            );

            dropdownPropriedadeVenda.value = 0;
            dropdownPropriedadeVenda.RefreshShownValue();
        }

        if (botaoVenderPropriedade != null)
        {
            botaoVenderPropriedade.interactable =
                propriedadesVenda.Count > 0;
        }
    }

    public void AcaoVenderInsumos()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.VenderEstoquePendente();

        if (textoStatusVenda != null)
        {
            textoStatusVenda.text =
                "Insumos vendidos. Você ainda pode negociar animal ou propriedade antes de fechar.";
        }
    }

    public void AcaoColocarAnimalMercado()
    {
        if (
            gameManager == null ||
            animaisVenda.Count == 0 ||
            dropdownAnimalVenda == null
        )
        {
            return;
        }

        int preco;

        if (
            inputPrecoAnimal == null ||
            !int.TryParse(
                inputPrecoAnimal.text,
                out preco
            ) ||
            preco <= 0
        )
        {
            if (textoStatusVenda != null)
            {
                textoStatusVenda.text =
                    "Digite um preço válido para o animal.";
            }

            return;
        }

        int indice =
            dropdownAnimalVenda.value;

        bool sucesso =
            gameManager.ColocarAnimalNoMercadoCentral(
                indice,
                preco
            );

        if (textoStatusVenda != null)
        {
            textoStatusVenda.text =
                sucesso
                ? "Animal anunciado no Mercado Central. Só é permitido anunciar um animal por visita."
                : "Não foi possível anunciar o animal.";
        }

        if (sucesso && inputPrecoAnimal != null)
        {
            inputPrecoAnimal.text = "";
        }
    }

    public void AcaoVenderPropriedade()
    {
        if (
            gameManager == null ||
            propriedadesVenda.Count == 0 ||
            dropdownPropriedadeVenda == null
        )
        {
            return;
        }

        bool sucesso =
            gameManager.VenderPropriedadeAoBanco(
                dropdownPropriedadeVenda.value
            );

        if (textoStatusVenda != null)
        {
            textoStatusVenda.text =
                sucesso
                ? "Propriedade vendida ao banco pelo valor de compra."
                : "Não foi possível vender a propriedade.";
        }
    }

    public void FecharMercado()
    {
        if (gameManager != null)
        {
            gameManager.FecharMercadoSemVender();
        }
    }

    public void OcultarMercadoVenda()
    {
        if (painelMercado != null)
        {
            painelMercado.SetActive(false);
        }

        jogadorVendaAtual = -1;
    }

    public void MostrarCompraAnimal(
        int jogadorIndex,
        int precoMaco)
    {
        jogadorCompraAtual =
            jogadorIndex;

        if (painelCompraAnimal != null)
        {
            painelCompraAnimal.SetActive(true);
        }

        if (textoTituloCompraAnimal != null)
        {
            textoTituloCompraAnimal.text =
                "COMPRA DE ANIMAL - " +
                gameManager.GetNomeJogador(
                    jogadorIndex
                );
        }

        if (textoInstrucaoCompraAnimal != null)
        {
            textoInstrucaoCompraAnimal.text =
                "Escolha comprar um animal aleatório do maço ou um animal anunciado por outro jogador.";
        }

        if (textoPrecoMaco != null)
        {
            textoPrecoMaco.text =
                "Animal do maço: $" +
                gameManager.GetPrecoAnimalMacoParaJogador(jogadorIndex) +
                (gameManager.TemBlackCowday(jogadorIndex)
                    ? " (Black Cowday: banco paga a outra metade)"
                    : " (preço fixo)");
        }

        if (textoStatusCompra != null)
        {
            textoStatusCompra.text = "";
        }

        AtualizarOfertasMercadoCentral();
    }

    public void AtualizarOfertasMercadoCentral()
    {
        if (
            gameManager == null ||
            jogadorCompraAtual < 0
        )
        {
            return;
        }

        ofertasVisiveis =
            gameManager.GetOfertasMercadoCentral(
                jogadorCompraAtual
            );

        if (dropdownOfertasMercado != null)
        {
            dropdownOfertasMercado.ClearOptions();

            List<string> opcoes =
                new List<string>();

            for (int i = 0;
                 i < ofertasVisiveis.Count;
                 i++)
            {
                OfertaAnimalMercado oferta =
                    ofertasVisiveis[i];

                opcoes.Add(
                    oferta.animal.carta.nomeAnimal +
                    " - $" +
                    oferta.preco +
                    " - " +
                    gameManager.GetNomeJogador(
                        oferta.vendedorIndex
                    )
                );
            }

            if (opcoes.Count == 0)
            {
                opcoes.Add(
                    "Nenhum animal anunciado"
                );
            }

            dropdownOfertasMercado.AddOptions(
                opcoes
            );

            dropdownOfertasMercado.value = 0;
            dropdownOfertasMercado.RefreshShownValue();
        }

        bool possuiOferta =
            ofertasVisiveis.Count > 0;

        if (botaoComprarOferta != null)
        {
            botaoComprarOferta.interactable =
                possuiOferta;
        }

        if (dropdownOfertasMercado != null)
        {
            dropdownOfertasMercado.interactable =
                possuiOferta;
        }

        AtualizarDetalhesOferta(0);
    }

    public void AtualizarDetalhesOferta(
        int indice)
    {
        if (textoDetalhesOferta == null)
        {
            return;
        }

        if (
            indice < 0 ||
            indice >= ofertasVisiveis.Count
        )
        {
            textoDetalhesOferta.text =
                "Não há animais de outros jogadores no Mercado Central.";

            return;
        }

        OfertaAnimalMercado oferta =
            ofertasVisiveis[indice];

        AnimalDoJogador animal =
            oferta.animal;

        string linhagem =
            animal.carta.linhagemPura
            ? "Linhagem Pura"
            : "Comum";

        textoDetalhesOferta.text =
            animal.carta.nomeAnimal +
            "\nVendedor: " +
            gameManager.GetNomeJogador(
                oferta.vendedorIndex
            ) +
            "\nPreço anunciado: $" + oferta.preco +
            "\nVocê paga: $" +
            gameManager.GetPrecoOfertaAnimalParaJogador(jogadorCompraAtual, oferta.preco) +
            (gameManager.TemBlackCowday(jogadorCompraAtual)
                ? " (Black Cowday: banco cobre o restante)" : "") +
            "\nLinhagem: " +
            linhagem +
            "\nProdução: " +
            animal.GetProducaoLeite() +
            " Leite | " +
            animal.GetProducaoCarne() +
            " Carne";

        if (animal.geneticaDePonta)
        {
            textoDetalhesOferta.text +=
                "\nBônus: Genética de Ponta";
        }

        if (animal.marcaMistica)
        {
            textoDetalhesOferta.text +=
                "\nBônus: Marca Mística";
        }
    }

    public void ComprarDoMaco()
    {
        if (gameManager != null)
        {
            gameManager.EscolherCompraAnimalDoMaco();
        }
    }

    public void ComprarOfertaSelecionada()
    {
        if (
            gameManager == null ||
            dropdownOfertasMercado == null ||
            ofertasVisiveis.Count == 0
        )
        {
            return;
        }

        int indice =
            dropdownOfertasMercado.value;

        if (
            indice < 0 ||
            indice >= ofertasVisiveis.Count
        )
        {
            return;
        }

        bool sucesso =
            gameManager.ComprarOfertaMercadoCentral(
                ofertasVisiveis[indice]
            );

        if (!sucesso)
        {
            if (textoStatusCompra != null)
            {
                textoStatusCompra.text =
                    "Não foi possível comprar esta oferta. Verifique seu dinheiro disponível.";
            }

            AtualizarOfertasMercadoCentral();
        }
    }

    public void FecharCompraAnimal()
    {
        if (gameManager != null)
        {
            gameManager.RecusarCasaCompraAnimal();
        }
    }

    public void OcultarCompraAnimal()
    {
        if (painelCompraAnimal != null)
        {
            painelCompraAnimal.SetActive(false);
        }

        jogadorCompraAtual = -1;
    }
}