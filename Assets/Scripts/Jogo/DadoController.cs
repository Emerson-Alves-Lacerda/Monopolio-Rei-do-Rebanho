using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DadoController : MonoBehaviour
{
    [Header("Referências principais")]
    public BoardManager boardManager;
    public TurnManager turnManager;
    public GameManagerJogo gameManager;

    [Header("Movimento visual")]
    public MovimentoPeaoUIManager movimentoPeao;

    [Header("Interface do dado")]
    public Text textoDado;
    public Button botaoDado;
    public Image imagemDado;

    [Header("Dado 3D (opcional - Etapa 19)")]
    public Dado3DVisual dado3DVisual;

    [Header("Faces do dado")]
    [Tooltip("Element 0 = face 1, Element 1 = face 2 ... Element 5 = face 6")]
    public Sprite[] facesDado;

    [Header("Animação do dado")]
    public float duracaoAnimacao = 1f;
    public float intervaloTroca = 0.08f;

    [Header("Painéis que bloqueiam o dado")]
    [Tooltip("Arraste aqui TODOS os painéis que exigem interação. NÃO coloque PainelNotificacao.")]
    public GameObject[] paineisQueBloqueiamDado;

    private bool rolandoOuMovendo = false;

    void Update()
    {
        if (botaoDado != null &&
            ((gameManager != null && gameManager.JogoEstaEncerrado()) ||
             ExistePainelBloqueando()))
        {
            botaoDado.interactable = false;
        }
    }

    public void JogarDado()
    {
        if (gameManager == null || turnManager == null || boardManager == null)
        {
            Debug.LogError("DadoController: conecte GameManagerJogo, " +
                "TurnManager e BoardManager no Inspector.");
            if (botaoDado != null) botaoDado.interactable = false;
            return;
        }
        if (gameManager.JogoEstaEncerrado()) return;
        if (rolandoOuMovendo)
        {
            return;
        }

        if (ExistePainelBloqueando())
        {
            if (botaoDado != null)
            {
                botaoDado.interactable =
                    false;
            }

            return;
        }

        if (turnManager != null && gameManager != null &&
            gameManager.ConsumirSecaSeveraAoTentarRolar(
                turnManager.GetJogadorAtual()))
        {
            int jogadorSeca = turnManager.GetJogadorAtual();
            if (botaoDado != null)
                botaoDado.interactable = false;
            if (textoDado != null)
                textoDado.text = "Seca Severa: sem movimento";
            gameManager.DefinirMensagemEvento(
                gameManager.GetNomeJogador(jogadorSeca) +
                " não pode se mover neste turno (Seca Severa). " +
                "O efeito foi consumido.");
            turnManager.FinalizarTurno();
            if (!gameManager.JogoEstaEncerrado())
                gameManager.MostrarStatusJogador(turnManager.GetJogadorAtual());
            TentarLiberarDado();
            return;
        }

        StartCoroutine(
            AnimarEJogarDado()
        );
    }

    private IEnumerator AnimarEJogarDado()
    {
        rolandoOuMovendo =
            true;

        if (botaoDado != null)
        {
            botaoDado.interactable =
                false;
        }

        if (gameManager != null)
        {
            gameManager.LimparMensagemEvento();
        }

        int jogadorAtual = turnManager.GetJogadorAtual();
        int primeiroDado = Random.Range(1, 7);
        bool dobradinha = gameManager != null &&
            gameManager.ConsumirDobradinhaAoRolar(jogadorAtual);
        int segundoDado = dobradinha ? Random.Range(1, 7) : 0;
        int resultado = primeiroDado + segundoDado;

        if (dado3DVisual != null && dado3DVisual.EstaPronto())
        {
            yield return StartCoroutine(
                dado3DVisual.AnimarRolagem(
                    primeiroDado, segundoDado, duracaoAnimacao));
        }
        else
        {
            float tempo = 0f;
            float tempoTotal = dobradinha
                ? duracaoAnimacao * 1.6f : duracaoAnimacao;

            while (tempo < tempoTotal)
            {
                if (imagemDado != null && facesDado != null &&
                    facesDado.Length >= 6)
                {
                    imagemDado.sprite = facesDado[Random.Range(0, 6)];
                }

                yield return new WaitForSeconds(intervaloTroca);
                tempo += intervaloTroca;
            }
        }

        if (imagemDado != null && facesDado != null &&
            facesDado.Length >= 6)
        {
            imagemDado.sprite = facesDado[
                (dobradinha ? segundoDado : primeiroDado) - 1];
        }

        if (textoDado != null)
        {
            textoDado.text = dobradinha
                ? "Dobradinha: " + primeiroDado + " + " +
                  segundoDado + " = " + resultado
                : "Dado: " + resultado;
        }

        Casa casaInicial =
            boardManager.GetCasaAtual(
                jogadorAtual
            );

        bool passouPelaSede =
            boardManager.MoverJogador(
                jogadorAtual,
                resultado
            );

        if (movimentoPeao != null &&
            casaInicial != null)
        {
            yield return StartCoroutine(
                movimentoPeao.AnimarMovimento(
                    jogadorAtual,
                    casaInicial,
                    resultado
                )
            );
        }

        Casa casaAtual =
            boardManager.GetCasaAtual(
                jogadorAtual
            );

        bool parouNaSede =
            EhSede(
                casaAtual
            );

        if (
            parouNaSede &&
            !EhSede(casaInicial)
        )
        {
            passouPelaSede =
                true;
        }

        string mensagemSede =
            "";

        if (passouPelaSede)
        {
            mensagemSede =
                gameManager.ProcessarPassagemPelaSede(
                    jogadorAtual,
                    parouNaSede
                );
        }

        if (gameManager.JogoEstaEncerrado())
        {
            rolandoOuMovendo = false;
            yield break;
        }

        bool aguardandoDecisao =
            false;

        if (casaAtual != null)
        {
            aguardandoDecisao =
                gameManager.ResolverCasa(
                    jogadorAtual,
                    casaAtual
                );
        }

        if (!string.IsNullOrEmpty(mensagemSede))
        {
            if (parouNaSede)
            {
                gameManager.DefinirMensagemEvento(
                    mensagemSede
                );
            }
            else
            {
                gameManager.AcrescentarMensagemEvento(
                    mensagemSede
                );
            }
        }

        rolandoOuMovendo =
            false;

        if (gameManager.JogoEstaEncerrado())
            yield break;

        if (aguardandoDecisao)
        {
            if (botaoDado != null)
            {
                botaoDado.interactable =
                    false;
            }

            yield break;
        }

        turnManager.FinalizarTurno();

        gameManager.MostrarStatusJogador(
            turnManager.GetJogadorAtual()
        );

        if (botaoDado != null)
        {
            botaoDado.interactable =
                !ExistePainelBloqueando();
        }
    }

    private bool EhSede(
        Casa casa)
    {
        if (
            casa == null ||
            casa.tipo != TipoCasa.Especial
        )
        {
            return false;
        }

        CasaEspecial especial =
            casa.GetComponent<CasaEspecial>();

        return
            especial != null &&
            especial.tipoEspecial ==
                TipoCasaEspecial.Sede;
    }

    private bool ExistePainelBloqueando()
    {
        if (paineisQueBloqueiamDado ==
            null)
        {
            return false;
        }

        for (int i = 0;
             i <
             paineisQueBloqueiamDado.Length;
             i++)
        {
            GameObject painel =
                paineisQueBloqueiamDado[i];

            if (painel != null &&
                painel.activeInHierarchy)
            {
                return true;
            }
        }

        return false;
    }

    public bool EstaOcupado()
    {
        return
            rolandoOuMovendo;
    }

    public void TentarLiberarDado()
    {
        if (gameManager != null && gameManager.JogoEstaEncerrado())
        {
            if (botaoDado != null) botaoDado.interactable = false;
            return;
        }
        if (botaoDado == null)
        {
            return;
        }

        if (rolandoOuMovendo ||
            ExistePainelBloqueando())
        {
            botaoDado.interactable =
                false;

            return;
        }

        botaoDado.interactable =
            true;
    }
}
