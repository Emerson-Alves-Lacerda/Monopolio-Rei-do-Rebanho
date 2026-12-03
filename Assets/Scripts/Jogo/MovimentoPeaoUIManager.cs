using System.Collections;
using UnityEngine;

public class MovimentoPeaoUIManager : MonoBehaviour
{
    [Header("Peões dos jogadores")]
    [Tooltip("Element 0 = Jogador 1, Element 1 = Jogador 2, etc.")]
    public Transform[] peoesJogadores;

    [Header("Casas do tabuleiro")]
    [Tooltip("Pode deixar vazio. O script procura automaticamente objetos que começam com Casa_00, Casa_01 ... Casa_39.")]
    public Transform[] casas;

    [Tooltip("Procura automaticamente as 40 casas ao iniciar.")]
    public bool localizarCasasAutomaticamente = true;

    [Header("Velocidade")]
    [Tooltip("Tempo que o peão leva para ir de uma casa para a próxima.")]
    public float duracaoPorCasa = 0.18f;

    [Tooltip("Pequena pausa ao chegar em cada casa.")]
    public float pausaEntreCasas = 0.03f;

    [Header("Efeito visual")]
    public bool usarPequenoSalto = true;
    public float alturaSalto = 10f;

    [Header("Offsets dos jogadores")]
    [Tooltip("Evita que os quatro peões fiquem exatamente um em cima do outro.")]
    public Vector2[] offsetsJogadores = new Vector2[4]
    {
        new Vector2(-12f, 12f),
        new Vector2(12f, 12f),
        new Vector2(-12f, -12f),
        new Vector2(12f, -12f)
    };

    void Awake()
    {
        if (localizarCasasAutomaticamente)
        {
            LocalizarCasas();
        }
    }

    public void LocalizarCasas()
    {
        casas = new Transform[40];

        Casa[] componentesCasa =
            FindObjectsOfType<Casa>();

        for (int indice = 0;
             indice < 40;
             indice++)
        {
            string prefixo =
                "Casa_" +
                indice.ToString("00");

            for (int j = 0;
                 j < componentesCasa.Length;
                 j++)
            {
                if (componentesCasa[j] == null)
                {
                    continue;
                }

                string nomeObjeto =
                    componentesCasa[j].gameObject.name;

                if (nomeObjeto.StartsWith(prefixo))
                {
                    casas[indice] =
                        componentesCasa[j].transform;

                    break;
                }
            }

            if (casas[indice] == null)
            {
                Debug.LogWarning(
                    "MovimentoPeaoUIManager: não encontrei nenhuma casa começando com " +
                    prefixo +
                    "."
                );
            }
        }
    }

    public IEnumerator AnimarMovimento(
        int jogadorIndex,
        Casa casaInicial,
        int quantidade)
    {
        if (quantidade <= 0)
        {
            yield break;
        }

        if (peoesJogadores == null ||
            jogadorIndex < 0 ||
            jogadorIndex >= peoesJogadores.Length ||
            peoesJogadores[jogadorIndex] == null)
        {
            Debug.LogWarning(
                "MovimentoPeaoUIManager: peão do jogador " +
                jogadorIndex +
                " não foi configurado."
            );

            yield break;
        }

        if (casas == null ||
            casas.Length < 40)
        {
            LocalizarCasas();
        }

        int indiceInicial =
            EncontrarIndiceCasa(
                casaInicial
            );

        if (indiceInicial < 0)
        {
            Debug.LogWarning(
                "MovimentoPeaoUIManager: não foi possível encontrar a casa inicial do jogador."
            );

            yield break;
        }

        Transform peao =
            peoesJogadores[jogadorIndex];

        Vector2 offset =
            GetOffsetJogador(
                jogadorIndex
            );

        peao.position =
            GetPosicaoCasa(
                indiceInicial,
                offset,
                peao.position.z
            );

        for (int passo = 1;
             passo <= quantidade;
             passo++)
        {
            int indiceDestino =
                (indiceInicial + passo) %
                40;

            if (casas[indiceDestino] == null)
            {
                Debug.LogWarning(
                    "MovimentoPeaoUIManager: Casa_" +
                    indiceDestino.ToString("00") +
                    " não está configurada."
                );

                continue;
            }

            Vector3 origem =
                peao.position;

            Vector3 destino =
                GetPosicaoCasa(
                    indiceDestino,
                    offset,
                    peao.position.z
                );

            float tempo =
                0f;

            float duracao =
                Mathf.Max(
                    0.01f,
                    duracaoPorCasa
                );

            while (tempo < duracao)
            {
                tempo +=
                    Time.deltaTime;

                float t =
                    Mathf.Clamp01(
                        tempo / duracao
                    );

                float suave =
                    t * t *
                    (3f - 2f * t);

                Vector3 posicao =
                    Vector3.Lerp(
                        origem,
                        destino,
                        suave
                    );

                if (usarPequenoSalto)
                {
                    posicao.y +=
                        Mathf.Sin(
                            t * Mathf.PI
                        ) *
                        alturaSalto;
                }

                peao.position =
                    posicao;

                yield return null;
            }

            peao.position =
                destino;

            if (pausaEntreCasas > 0f)
            {
                yield return
                    new WaitForSeconds(
                        pausaEntreCasas
                    );
            }
        }
    }

    int EncontrarIndiceCasa(
        Casa casa)
    {
        if (casa == null ||
            casas == null)
        {
            return -1;
        }

        for (int i = 0;
             i < casas.Length;
             i++)
        {
            if (casas[i] == null)
            {
                continue;
            }

            if (casas[i].gameObject ==
                casa.gameObject)
            {
                return i;
            }

            Casa componente =
                casas[i].GetComponent<Casa>();

            if (componente == casa)
            {
                return i;
            }
        }

        return -1;
    }

    Vector2 GetOffsetJogador(
        int jogadorIndex)
    {
        if (offsetsJogadores != null &&
            jogadorIndex >= 0 &&
            jogadorIndex < offsetsJogadores.Length)
        {
            return
                offsetsJogadores[jogadorIndex];
        }

        return Vector2.zero;
    }

    Vector3 GetPosicaoCasa(
        int indiceCasa,
        Vector2 offset,
        float zAtual)
    {
        Vector3 posicao =
            casas[indiceCasa].position;

        posicao.x +=
            offset.x;

        posicao.y +=
            offset.y;

        posicao.z =
            zAtual;

        return posicao;
    }
}
