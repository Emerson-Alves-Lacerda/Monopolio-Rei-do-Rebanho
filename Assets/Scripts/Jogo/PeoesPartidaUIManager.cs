using UnityEngine;

public class PeoesPartidaUIManager : MonoBehaviour
{
    [Header("Peões na ordem dos jogadores")]
    public GameObject[] peoesJogadores;

    void Start()
    {
        AtualizarPeoes();
    }

    public void AtualizarPeoes()
    {
        if (peoesJogadores == null)
        {
            return;
        }

        int quantidade =
            Mathf.Clamp(
                ConfiguracaoPartidaGlobal
                    .quantidadeJogadores,
                2,
                4
            );

        for (int i = 0;
             i < peoesJogadores.Length;
             i++)
        {
            if (peoesJogadores[i] == null)
            {
                continue;
            }

            peoesJogadores[i].SetActive(
                i < quantidade
            );
        }
    }
}