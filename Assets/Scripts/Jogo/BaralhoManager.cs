using System.Collections.Generic;
using UnityEngine;

public class BaralhoManager : MonoBehaviour
{
    [Header("Cartas disponíveis")]
    public CartaAnimal[] cartasAnimais;
    public CartaEvento[] cartasEventos;

    private List<CartaAnimal> baralhoAnimais;

    private List<CartaEvento> baralhoAcoes;
    private List<CartaEvento> baralhoEfeitos;

    void Awake()
    {
        PrepararBaralhoAnimais();
        PrepararBaralhoAcoes();
        PrepararBaralhoEfeitos();
    }

    void PrepararBaralhoAnimais()
    {
        baralhoAnimais =
            new List<CartaAnimal>();

        if (cartasAnimais != null)
        {
            foreach (
                CartaAnimal carta
                in cartasAnimais
            )
            {
                if (carta != null)
                {
                    baralhoAnimais.Add(
                        carta
                    );
                }
            }
        }

        Embaralhar(
            baralhoAnimais
        );
    }

    public CartaAnimal ComprarCartaAnimal()
    {
        if (
            baralhoAnimais == null ||
            baralhoAnimais.Count == 0
        )
        {
            PrepararBaralhoAnimais();
        }

        if (
            baralhoAnimais == null ||
            baralhoAnimais.Count == 0
        )
        {
            Debug.LogWarning(
                "Não há cartas de Animal cadastradas no BaralhoManager."
            );

            return null;
        }

        CartaAnimal carta =
            baralhoAnimais[0];

        baralhoAnimais.RemoveAt(
            0
        );

        return carta;
    }

    void PrepararBaralhoAcoes()
    {
        baralhoAcoes =
            new List<CartaEvento>();

        if (cartasEventos != null)
        {
            foreach (
                CartaEvento carta
                in cartasEventos
            )
            {
                if (
                    carta != null &&
                    carta.grupo ==
                    GrupoCartaEvento.Acao
                )
                {
                    baralhoAcoes.Add(
                        carta
                    );
                }
            }
        }

        Embaralhar(
            baralhoAcoes
        );
    }

    public CartaEvento ComprarCartaAcao()
    {
        if (
            baralhoAcoes == null ||
            baralhoAcoes.Count == 0
        )
        {
            PrepararBaralhoAcoes();
        }

        if (
            baralhoAcoes == null ||
            baralhoAcoes.Count == 0
        )
        {
            Debug.LogWarning(
                "Não há cartas do grupo Ação cadastradas no BaralhoManager."
            );

            return null;
        }

        CartaEvento carta =
            baralhoAcoes[0];

        baralhoAcoes.RemoveAt(
            0
        );

        return carta;
    }

    void PrepararBaralhoEfeitos()
    {
        baralhoEfeitos =
            new List<CartaEvento>();

        if (cartasEventos != null)
        {
            foreach (
                CartaEvento carta
                in cartasEventos
            )
            {
                if (
                    carta != null &&
                    carta.grupo ==
                    GrupoCartaEvento.Efeito
                )
                {
                    baralhoEfeitos.Add(
                        carta
                    );
                }
            }
        }

        Embaralhar(
            baralhoEfeitos
        );
    }

    public CartaEvento ComprarCartaEfeito()
    {
        if (
            baralhoEfeitos == null ||
            baralhoEfeitos.Count == 0
        )
        {
            PrepararBaralhoEfeitos();
        }

        if (
            baralhoEfeitos == null ||
            baralhoEfeitos.Count == 0
        )
        {
            Debug.LogWarning(
                "Não há cartas do grupo Efeito cadastradas no BaralhoManager."
            );

            return null;
        }

        CartaEvento carta =
            baralhoEfeitos[0];

        baralhoEfeitos.RemoveAt(
            0
        );

        return carta;
    }

    public CartaEvento ComprarCartaEvento()
    {
        return ComprarCartaEfeito();
    }

    void Embaralhar<T>(
        List<T> lista)
    {
        if (lista == null)
        {
            return;
        }

        for (
            int i = lista.Count - 1;
            i > 0;
            i--
        )
        {
            int indiceAleatorio =
                Random.Range(
                    0,
                    i + 1
                );

            T temporario =
                lista[i];

            lista[i] =
                lista[indiceAleatorio];

            lista[indiceAleatorio] =
                temporario;
        }
    }
}
