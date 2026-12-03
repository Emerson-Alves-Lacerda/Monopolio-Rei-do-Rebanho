using UnityEngine;

public enum TipoCasa
{
    Pasto = 0,
    CompraAnimal = 1,
    VendaInsumos = 2,
    Acao = 3,
    VantagemPenalidade = 4,
    Especial = 5,
    Alimentacao = 6,
    Mercado = 7,
    Compra = 8,
    Manejo = 9,
    Evento = 10,
    Desafio = 11,
    Propriedade = 12,
    EventoFixo = 13
}

public class Casa : MonoBehaviour
{
    [Header("Identificação")]
    public string nomeCasa;

    [Header("Tipo")]
    public TipoCasa tipo;
}
