using System.Text;
using UnityEngine;
public class TesteRapidoFimDeJogo : MonoBehaviour
{
    [Header("Arraste o objeto com FimDeJogoUIManager")]
    public FimDeJogoUIManager fimDeJogo;

    private void Awake()
    {
        if (fimDeJogo == null)
            fimDeJogo = FindObjectOfType<FimDeJogoUIManager>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9))
            TestarVitoriaPorObjetivos();

        if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
            TestarCorridaContraTempo();
    }

    [ContextMenu("TESTAR - Vitoria por objetivos")]
    public void TestarVitoriaPorObjetivos()
    {
        if (!ConferirPainel()) return;

        GameManagerJogo jogo = FindObjectOfType<GameManagerJogo>();
        string nome = "Jogador 1";
        string resumo = "Monopolio Financeiro: $5.000 / $5.000\n" +
                        "Rei da Genetica: 4 / 4\n" +
                        "(Valores ilustrativos para testar o painel)";

        if (jogo != null && jogo.GetQuantidadeJogadores() > 0)
        {
            nome = jogo.GetNomeJogador(0);
            resumo = jogo.GetProgressoCondicoesJogador(0);
        }

        fimDeJogo.MostrarResultadoPartida(
            nome,
            "Vitoria por objetivos (TESTE VISUAL)",
            resumo
        );

        Debug.Log("[TESTE FIM DE JOGO] Painel de objetivos exibido. Nenhuma vitoria real foi registrada.");
    }

    [ContextMenu("TESTAR - Corrida contra o tempo")]
    public void TestarCorridaContraTempo()
    {
        if (!ConferirPainel()) return;

        GameManagerJogo jogo = FindObjectOfType<GameManagerJogo>();
        int total = jogo != null ? jogo.GetQuantidadeJogadores() : 4;
        if (total < 2) total = 2;
        if (total > 4) total = 4;

        StringBuilder classificacao = new StringBuilder();
        classificacao.AppendLine("CLASSIFICACAO SIMULADA - 15 CICLOS");
        classificacao.AppendLine("Somente para testar o visual:");
        classificacao.AppendLine();

        string vencedor = "Jogador 1";
        for (int i = 0; i < total; i++)
        {
            string nome = jogo != null ? jogo.GetNomeJogador(i) : "Jogador " + (i + 1);
            if (i == 0) vencedor = nome;
            classificacao.AppendLine((i + 1) + "º - " + nome +
                " | Pontos: " + (6500 - i * 850));
        }

        fimDeJogo.MostrarResultadoPartida(
            vencedor,
            "Corrida contra o Tempo (TESTE VISUAL)",
            classificacao.ToString()
        );

        Debug.Log("[TESTE FIM DE JOGO] Classificacao FICTICIA exibida. A partida nao foi encerrada de verdade.");
    }

    private bool ConferirPainel()
    {
        if (fimDeJogo == null)
            fimDeJogo = FindObjectOfType<FimDeJogoUIManager>();

        if (fimDeJogo != null) return true;

        Debug.LogError("[TESTE FIM DE JOGO] Nao achei FimDeJogoUIManager na cena. Arraste o GameObject correto no Inspector.");
        return false;
    }
}