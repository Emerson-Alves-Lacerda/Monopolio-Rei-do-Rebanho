using UnityEngine;

public class Pasto : MonoBehaviour
{
    [Header("Identificação")]
    public string nomePasto;

    [Header("Economia")]
    public int precoCompra = 200;

    [Tooltip(
        "Parte fixa do arrendamento. " +
        "O GameManager acrescenta uma cobrança por animal do visitante."
    )]
    public int taxaArrendamento = 50;

    [Header("Propriedade")]
    [Tooltip("-1 significa que o Pasto ainda não possui dono.")]
    public int donoIndex = -1;

    public bool TemDono()
    {
        return donoIndex >= 0;
    }
}
