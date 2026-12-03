using System;

[Serializable]
public class OfertaAnimalMercado
{
    public int vendedorIndex;
    public AnimalDoJogador animal;
    public int preco;

    public OfertaAnimalMercado(
        int vendedorIndex,
        AnimalDoJogador animal,
        int preco)
    {
        this.vendedorIndex = vendedorIndex;
        this.animal = animal;
        this.preco = preco;
    }
}