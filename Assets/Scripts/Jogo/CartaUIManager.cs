using UnityEngine;
using UnityEngine.UI;

public class CartaUIManager : MonoBehaviour
{
    [Header("Evento")]
    public GameObject painelEvento;
    public Text tituloEvento;
    public Text descricaoEvento;
    public Text textoTipoEvento;
    public Image imagemEvento;

    [Header("Animal")]
    public GameObject painelAnimal;
    public Text nomeAnimal;
    public Text textoAptidao;
    public Text textoProducao;
    public Text textoCaracteristica;
    public Text textoHabilidade;
    public Text textoPreco;
    public Image imagemAnimal;

    [Header("Controle")]
    public Button botaoDado;

    void Start()
    {
        painelEvento.SetActive(false);
        painelAnimal.SetActive(false);
    }

    public void MostrarEvento(CartaEvento carta)
    {
        painelEvento.SetActive(true);

        tituloEvento.text = carta.titulo;
        descricaoEvento.text = carta.descricao;

        imagemEvento.sprite = carta.imagem;
        imagemEvento.enabled = carta.imagem != null;

        botaoDado.interactable = false;

        textoTipoEvento.text =
            GetNomeGrupoEvento(carta.grupo) +
            " — " +
            GetNomeTipoEvento(carta.tipo);
    }

    public void MostrarAnimal(CartaAnimal carta)
    {
        painelAnimal.SetActive(true);

        nomeAnimal.text = carta.nomeAnimal;

        textoAptidao.text =
            "Aptidão: " + GetNomeAptidao(carta.aptidao);

        string producao = "Produção:";

        if (carta.producaoLeite > 0)
        {
            producao +=
                "\nLeite: " +
                carta.producaoLeite;
        }

        if (carta.producaoCarne > 0)
        {
            producao +=
                "\nCarne: " +
                carta.producaoCarne;
        }

        if (carta.linhagemPura)
        {
            producao +=
                "\n★ Linhagem Pura: produção dobrada";
        }

        textoProducao.text = producao;

        textoCaracteristica.text =
            carta.caracteristicaPrincipal;

        textoHabilidade.text =
            "Habilidade: " +
            GetNomeHabilidade(carta.habilidade) +
            "\n" +
            carta.descricaoHabilidade;

        textoPreco.text =
            "Preço: $" + carta.preco;

        imagemAnimal.sprite = carta.imagem;
        imagemAnimal.enabled = carta.imagem != null;

        botaoDado.interactable = false;
    }

    string GetNomeAptidao(AptidaoAnimal aptidao)
    {
        switch (aptidao)
        {
            case AptidaoAnimal.Leite:
                return "Leite";

            case AptidaoAnimal.Carne:
                return "Carne";

            case AptidaoAnimal.Mista:
                return "Mista";
        }

        return "";
    }

    string GetNomeHabilidade(HabilidadeAnimal habilidade)
    {
        switch (habilidade)
        {
            case HabilidadeAnimal.CascaGrossa:
                return "Casca Grossa";

            case HabilidadeAnimal.MarmoreioSuperior:
                return "Marmoreio Superior";

            case HabilidadeAnimal.InstintoProtetor:
                return "Instinto Protetor";

            case HabilidadeAnimal.MetabolismoSensivel:
                return "Metabolismo Sensível";

            case HabilidadeAnimal.PastejoLeve:
                return "Pastejo Leve";

            case HabilidadeAnimal.ResilienciaTropical:
                return "Resiliência Tropical";

            case HabilidadeAnimal.ForcaIndomavel:
                return "Força Indomável";

            case HabilidadeAnimal.LeitePremium:
                return "Leite Premium";
        }

        return "";
    }

    string GetNomeGrupoEvento(GrupoCartaEvento grupo)
    {
        switch (grupo)
        {
            case GrupoCartaEvento.Acao:
                return "AÇÃO";

            case GrupoCartaEvento.Efeito:
                return "EFEITO";
        }

        return "";
    }

    string GetNomeTipoEvento(TipoCartaEvento tipo)
    {
        switch (tipo)
        {
            case TipoCartaEvento.Ofensiva:
                return "OFENSIVA";

            case TipoCartaEvento.Defensiva:
                return "DEFENSIVA";

            case TipoCartaEvento.Positiva:
                return "POSITIVA";

            case TipoCartaEvento.Negativa:
                return "NEGATIVA";

            case TipoCartaEvento.Desafio:
                return "DESAFIO";

            case TipoCartaEvento.Neutra:
                return "NEUTRA";
        }

        return "";
    }

    public void FecharEvento()
    {
        painelEvento.SetActive(false);
        botaoDado.interactable = true;
    }

    public void FecharAnimal()
    {
        painelAnimal.SetActive(false);
        botaoDado.interactable = true;
    }

    public void FecharCarta()
    {
        painelEvento.SetActive(false);
        painelAnimal.SetActive(false);

        botaoDado.interactable = true;
    }
}