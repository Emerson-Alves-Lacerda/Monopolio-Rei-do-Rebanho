using UnityEngine;

public enum TipoEventoFixo
{
    BoaSafra,
    TransporteFrigorifico,
    QuebraMaquinario,
    PenalidadePropriedadeMaisValiosa,
    MultaPorAnimal,
    AnimalGratis,
    VoltarQuarentenaSemPunicao,
    BonusPorInsumo
}

public class EventoFixo : MonoBehaviour
{
    [Header("Evento")]
    public TipoEventoFixo tipoEvento;

    [Header("Descrição")]
    [TextArea(2, 5)]
    public string descricao;
}