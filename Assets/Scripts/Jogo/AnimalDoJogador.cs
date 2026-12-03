using System;

[Serializable]
public class AnimalDoJogador
{
    public CartaAnimal carta;

    public bool marcaMistica = false;

    public bool geneticaDePonta = false;

    public bool protecaoUsadaNesteTurno = false;

    public AnimalDoJogador(
        CartaAnimal carta)
    {
        this.carta = carta;
    }

    public int GetProducaoLeite()
    {
        if (carta == null)
        {
            return 0;
        }

        int producao =
            carta.producaoLeite;

        if (
            carta.linhagemPura ||
            geneticaDePonta
        )
        {
            producao *= 2;
        }

        if (marcaMistica)
        {
            producao *= 2;
        }

        return producao;
    }

    public int GetProducaoCarne()
    {
        if (carta == null)
        {
            return 0;
        }

        int producao =
            carta.producaoCarne;

        if (
            carta.linhagemPura ||
            geneticaDePonta
        )
        {
            producao *= 2;
        }

        if (marcaMistica)
        {
            producao *= 2;
        }

        return producao;
    }
}