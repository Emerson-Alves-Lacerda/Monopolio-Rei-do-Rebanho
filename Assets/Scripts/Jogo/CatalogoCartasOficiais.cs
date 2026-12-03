using System;
using System.Collections.Generic;
using UnityEngine;

public enum IdCartaOficial
{
    ImpostoSobreRiqueza,
    ApostaDeSorte,
    BarganhaForcada,
    BlackCowday,
    EmbargoComercial,
    Estiagem,
    ExpansaoAgressiva,
    MetaDeExportacao,
    HabeasCorpusRural,
    Dobradinha,
    GeneticaPremium,
    RebanhoAssustado,
    RoletaHolandesa,
    SecaSevera,
    SubsidioGovernamental,
    SurtoMycobacteriumBovis,
    VigilanciaPecuaria,
    LeilaoObrigatorio,
    ManutencaoCara,
    NemQueAVacaTussa,
    OscilacaoDeMercado,
    QuandoAsVacasCriaremAsas
}

[Serializable]
public class RegistroCartaOficial
{
    public IdCartaOficial id;
    public CartaEvento carta;
    [Min(1)] public int copias = 1;
}

[CreateAssetMenu(fileName = "Catalogo_22_Cartas", menuName = "Jogo/Cartas/Catalogo Oficial")]
public class CatalogoCartasOficiais : ScriptableObject
{
    public List<RegistroCartaOficial> registros =
        new List<RegistroCartaOficial>();

    public bool TentarIdentificar(CartaEvento carta, out IdCartaOficial id)
    {
        id = default(IdCartaOficial);
        if (carta == null || registros == null) return false;
        for (int i = 0; i < registros.Count; i++)
        {
            RegistroCartaOficial registro = registros[i];
            if (registro != null && registro.carta == carta)
            {
                id = registro.id;
                return true;
            }
        }
        return false;
    }

    public CartaEvento[] GerarArrayDoBaralho()
    {
        List<CartaEvento> lista = new List<CartaEvento>();
        if (registros == null) return lista.ToArray();
        foreach (RegistroCartaOficial registro in registros)
        {
            if (registro == null || registro.carta == null) continue;
            for (int i = 0; i < Mathf.Max(1, registro.copias); i++)
                lista.Add(registro.carta);
        }
        return lista.ToArray();
    }

    public int QuantidadeDeTiposValidos()
    {
        int total = 0;
        if (registros == null) return 0;
        foreach (RegistroCartaOficial registro in registros)
            if (registro != null && registro.carta != null) total++;
        return total;
    }
}
