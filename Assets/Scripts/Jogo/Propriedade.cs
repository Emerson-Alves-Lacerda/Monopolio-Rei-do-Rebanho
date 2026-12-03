using UnityEngine;

public enum TipoPropriedade
{
    Pasto,
    Horta,
    Curral,
    Baia,
    Celeiro,
    Instalacao
}

public class Propriedade : MonoBehaviour
{
    [Header("Identificação")]
    public string nomePropriedade;
    public TipoPropriedade tipo;

    [Header("Economia")]
    public int precoCompra = 200;

    [Tooltip("Valor cobrado POR ANIMAL do jogador que parar nesta propriedade. Jersey/Pastejo Leve não entra na cobrança.")]
    public int arrendamentoPorAnimal = 10;

    [Header("Dono")]
    [Tooltip("-1 significa que a propriedade ainda não possui dono.")]
    public int donoIndex = -1;

    public bool TemDono()
    {
        return donoIndex >= 0;
    }

    public string GetNomeTipo()
    {
        switch (tipo)
        {
            case TipoPropriedade.Pasto:
                return "Pasto";

            case TipoPropriedade.Horta:
                return "Horta";

            case TipoPropriedade.Curral:
                return "Curral";

            case TipoPropriedade.Baia:
                return "Baia";

            case TipoPropriedade.Celeiro:
                return "Celeiro";

            case TipoPropriedade.Instalacao:
                return "Instalação";

            default:
                return tipo.ToString();
        }
    }

    [ContextMenu("Aplicar valores padrão do tipo")]
    public void AplicarValoresPadrao()
    {
        switch (tipo)
        {
            case TipoPropriedade.Pasto:
                precoCompra = 200;
                arrendamentoPorAnimal = 10;
                break;

            case TipoPropriedade.Horta:
                precoCompra = 250;
                arrendamentoPorAnimal = 15;
                break;

            case TipoPropriedade.Curral:
                precoCompra = 300;
                arrendamentoPorAnimal = 20;
                break;

            case TipoPropriedade.Baia:
                precoCompra = 400;
                arrendamentoPorAnimal = 30;
                break;

            case TipoPropriedade.Celeiro:
                precoCompra = 500;
                arrendamentoPorAnimal = 40;
                break;

            case TipoPropriedade.Instalacao:
                precoCompra = 600;
                arrendamentoPorAnimal = 50;
                break;
        }
    }
}