using UnityEngine;
using UnityEngine.UI;

public enum TipoBaralhoVisual
{
    Animal,
    Acao,
    Efeito
}

public class BaralhoVisualUIManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;

    [Header("Painel")]
    public GameObject painelBaralhoVisual;
    public Text textoTitulo;
    public Text textoInstrucao;

    [Header("Carta clicável")]
    public Button botaoVersoCarta;
    public Image imagemVersoCarta;

    [Header("Sprites dos versos")]
    public Sprite versoAnimal;
    public Sprite versoAcao;
    public Sprite versoEfeito;

    private bool aguardandoClique = false;

    void Start()
    {
        if (painelBaralhoVisual != null)
        {
            painelBaralhoVisual.SetActive(false);
        }
    }

    public void MostrarBaralho(
        TipoBaralhoVisual tipo,
        string nomeJogador)
    {
        if (painelBaralhoVisual != null)
        {
            painelBaralhoVisual.SetActive(true);
        }

        if (botaoVersoCarta != null)
        {
            botaoVersoCarta.interactable = true;
        }

        aguardandoClique = true;

        if (textoInstrucao != null)
        {
            textoInstrucao.text =
                nomeJogador +
                ", clique no verso da carta para comprar.";
        }

        switch (tipo)
        {
            case TipoBaralhoVisual.Animal:
                if (textoTitulo != null)
                {
                    textoTitulo.text =
                        "CARTA DE ANIMAL";
                }

                if (imagemVersoCarta != null)
                {
                    imagemVersoCarta.sprite =
                        versoAnimal;
                }

                break;

            case TipoBaralhoVisual.Acao:
                if (textoTitulo != null)
                {
                    textoTitulo.text =
                        "CARTA DE AÇÃO";
                }

                if (imagemVersoCarta != null)
                {
                    imagemVersoCarta.sprite =
                        versoAcao;
                }

                break;

            case TipoBaralhoVisual.Efeito:
                if (textoTitulo != null)
                {
                    textoTitulo.text =
                        "CARTA DE EFEITO";
                }

                if (imagemVersoCarta != null)
                {
                    imagemVersoCarta.sprite =
                        versoEfeito;
                }

                break;
        }
    }

    public void ClicarNoVerso()
    {
        if (!aguardandoClique)
        {
            return;
        }

        aguardandoClique = false;

        if (botaoVersoCarta != null)
        {
            botaoVersoCarta.interactable = false;
        }

        if (gameManager != null)
        {
            gameManager.ComprarCartaVisualPendente();
        }
        else
        {
            Debug.LogError(
                "BaralhoVisualUIManager: GameManager não foi conectado."
            );
        }
    }

    public void FecharBaralho()
    {
        aguardandoClique = false;

        if (painelBaralhoVisual != null)
        {
            painelBaralhoVisual.SetActive(false);
        }
    }
}
