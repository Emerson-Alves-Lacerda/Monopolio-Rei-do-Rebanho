using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public RectTransform casasContainer;
    public RectTransform[] jogadores;

    private RectTransform[] casas;
    private Casa[] infoCasas;
    private int[] posicoesJogadores;

    private Vector2[] offsets =
    {
        new Vector2(-10, 10),
        new Vector2(10, 10),
        new Vector2(-10, -10),
        new Vector2(10, -10)
    };

    void Start()
    {
        casas = new RectTransform[casasContainer.childCount];
        infoCasas = new Casa[casasContainer.childCount];

        for (int i = 0; i < casasContainer.childCount; i++)
        {
            casas[i] = casasContainer.GetChild(i).GetComponent<RectTransform>();
            infoCasas[i] = casasContainer.GetChild(i).GetComponent<Casa>();
        }

        posicoesJogadores = new int[jogadores.Length];

        for (int i = 0; i < jogadores.Length; i++)
        {
            posicoesJogadores[i] = 0;
            PosicionarJogador(i);
        }
    }

    public bool MoverJogador(int jogadorIndex, int quantidade)
    {
        int posicaoAntes =
            posicoesJogadores[jogadorIndex];

        int posicaoCalculada =
            posicaoAntes + quantidade;

        bool passouPelaSede =
            posicaoCalculada >= casas.Length;

        posicoesJogadores[jogadorIndex] =
            posicaoCalculada % casas.Length;

        PosicionarJogador(jogadorIndex);

        return passouPelaSede;
    }

    void PosicionarJogador(int jogadorIndex)
    {
        int posicao = posicoesJogadores[jogadorIndex];

        jogadores[jogadorIndex].position =
            casas[posicao].position + (Vector3)offsets[jogadorIndex];
    }

    public int GetPosicaoJogador(int jogadorIndex)
    {
        return posicoesJogadores[jogadorIndex];
    }

    public Casa GetCasaAtual(int jogadorIndex)
    {
        int posicao = posicoesJogadores[jogadorIndex];
        return infoCasas[posicao];
    }
}