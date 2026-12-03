using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    [Header("Referências")]
    public GameManagerJogo gameManager;
    public Text textoTurno;

    [Header("Partida")]
    [Range(2, 4)]
    public int quantidadeJogadores = 4;

    [SerializeField]
    private int jogadorAtual = 0;

    [SerializeField]
    private int ciclosCompletos = 0;

    [SerializeField]
    private int oportunidadesConcluidas = 0;

    private bool[] perderProximoTurno;

    void Awake()
    {
        ConfigurarQuantidadeJogadores(ConfiguracaoPartidaGlobal.quantidadeJogadores);
    }

    void Start()
    {
        AtualizarInterface();
    }

    public void ConfigurarQuantidadeJogadores(int quantidade)
    {
        quantidadeJogadores = Mathf.Clamp(quantidade, 2, 4);
        bool[] antigo = perderProximoTurno;
        perderProximoTurno = new bool[quantidadeJogadores];
        if (antigo != null)
        {
            for (int i = 0; i < Mathf.Min(antigo.Length, perderProximoTurno.Length); i++)
                perderProximoTurno[i] = antigo[i];
        }
        if (jogadorAtual < 0 || jogadorAtual >= quantidadeJogadores)
            jogadorAtual = 0;
        AtualizarInterface();
    }

    public int GetJogadorAtual() { return jogadorAtual; }
    public int GetCiclosCompletos() { return ciclosCompletos; }
    public int GetCicloEmAndamento() { return ciclosCompletos + 1; }

    public void BloquearProximoTurno(int jogadorIndex)
    {
        if (perderProximoTurno == null || jogadorIndex < 0 ||
            jogadorIndex >= perderProximoTurno.Length) return;
        perderProximoTurno[jogadorIndex] = true;
    }

    bool RegistrarOportunidadeConcluida()
    {
        oportunidadesConcluidas++;
        if (oportunidadesConcluidas < quantidadeJogadores) return false;
        oportunidadesConcluidas = 0;
        ciclosCompletos++;

        if (gameManager != null)
        {
            gameManager.AoConcluirCiclo(ciclosCompletos);
            if (gameManager.JogoEstaEncerrado())
            {
                AtualizarInterface();
                return true;
            }
        }
        return false;
    }

    public void FinalizarTurno()
    {
        if (quantidadeJogadores < 2) return;
        if (gameManager != null && gameManager.JogoEstaEncerrado()) return;

        if (RegistrarOportunidadeConcluida()) return;

        for (int tentativas = 0; tentativas < quantidadeJogadores; tentativas++)
        {
            jogadorAtual = (jogadorAtual + 1) % quantidadeJogadores;

            if (perderProximoTurno != null && perderProximoTurno[jogadorAtual])
            {
                perderProximoTurno[jogadorAtual] = false;
                if (gameManager != null)
                {
                    gameManager.DefinirMensagemEvento(
                        gameManager.GetNomeJogador(jogadorAtual) +
                        " perdeu este turno."
                    );
                }
                if (RegistrarOportunidadeConcluida()) return;
                continue;
            }

            if (gameManager != null && !gameManager.JogoEstaEncerrado())
            {
                gameManager.IniciarNovoTurno(jogadorAtual);
                gameManager.MostrarStatusJogador(jogadorAtual);
            }
            AtualizarInterface();
            return;
        }
    }
    void AtualizarInterface()
    {
        if (textoTurno == null) return;
        int cicloVisivel = ciclosCompletos + 1;
        if (gameManager != null && gameManager.JogoEstaEncerrado())
            cicloVisivel = ciclosCompletos;

        textoTurno.text = "Turno: Jogador " + (jogadorAtual + 1) +
            " | Ciclo: " + cicloVisivel;
        if (ConfiguracaoPartidaGlobal.corridaTempoAtiva)
            textoTurno.text += "/" + ConfiguracaoPartidaGlobal.ciclosLimite;
    }
}