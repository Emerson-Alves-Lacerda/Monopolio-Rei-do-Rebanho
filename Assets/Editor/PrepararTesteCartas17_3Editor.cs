#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Só altera o baralho e a referência ao catálogo na CENA DE TESTE aberta.
// NÃO modifica o catálogo nem qualquer asset de CartaEvento.
public static class PrepararTesteCartas17_3Editor
{
    private const string CaminhoCatalogo =
        "Assets/CartasOficiais/Catalogo_22_Cartas.asset";

    [MenuItem("Ferramentas/Cartas Oficiais/4 - Preparar cena de TESTE da Etapa 17.3")]
    public static void PrepararCenaDeTeste()
    {
        var cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(cena.name) ||
            cena.name.IndexOf("Teste", StringComparison.OrdinalIgnoreCase) < 0)
        {
            EditorUtility.DisplayDialog("Proteção do jogo original",
                "Abra uma CÓPIA da cena Jogo com 'Teste' no nome, " +
                "por exemplo Jogo_TesteCartas17_3. A cena Jogo não será alterada.", "OK");
            return;
        }

        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);
        BaralhoManager baralho = UnityEngine.Object.FindObjectOfType<BaralhoManager>();
        GameManagerJogo gerente = UnityEngine.Object.FindObjectOfType<GameManagerJogo>();

        if (catalogo == null || baralho == null || gerente == null)
        {
            EditorUtility.DisplayDialog("Referências ausentes",
                "É necessário ter Catalogo_22_Cartas.asset, BaralhoManager " +
                "e GameManagerJogo nesta cena de teste.", "OK");
            return;
        }

        // 6 cartas já validadas (17.2) + 6 cartas temporárias (17.3).
        IdCartaOficial[] ids = new IdCartaOficial[]
        {
            IdCartaOficial.SubsidioGovernamental,
            IdCartaOficial.OscilacaoDeMercado,
            IdCartaOficial.ManutencaoCara,
            IdCartaOficial.SurtoMycobacteriumBovis,
            IdCartaOficial.ImpostoSobreRiqueza,
            IdCartaOficial.ApostaDeSorte,
            IdCartaOficial.BlackCowday,
            IdCartaOficial.Estiagem,
            IdCartaOficial.ExpansaoAgressiva,
            IdCartaOficial.MetaDeExportacao,
            IdCartaOficial.Dobradinha,
            IdCartaOficial.GeneticaPremium
        };

        List<CartaEvento> cartas = new List<CartaEvento>();
        foreach (IdCartaOficial id in ids)
        {
            CartaEvento encontrada = null;
            foreach (RegistroCartaOficial registro in catalogo.registros)
            {
                if (registro != null && registro.id == id)
                {
                    encontrada = registro.carta;
                    break;
                }
            }

            if (encontrada == null || encontrada.grupo != GrupoCartaEvento.Efeito)
            {
                EditorUtility.DisplayDialog("Carta inválida ou ausente",
                    "Confira o asset do catálogo para: " + id, "OK");
                return;
            }
            cartas.Add(encontrada);
        }

        Undo.RecordObject(gerente, "Associar catálogo de cartas oficiais");
        Undo.RecordObject(baralho, "Baralho de teste 17.3 - 12 efeitos");
        gerente.catalogoCartasOficiais = catalogo;
        baralho.cartasEventos = cartas.ToArray();
        EditorUtility.SetDirty(gerente);
        EditorUtility.SetDirty(baralho);
        EditorSceneManager.MarkSceneDirty(cena);

        EditorUtility.DisplayDialog("Etapa 17.3 — Teste preparado",
            "A cena TESTE está com 12 cartas de EFEITO: " +
            "seis da 17.2 e seis da 17.3. Nenhuma carta de Ação " +
            "foi ativada e a cena Jogo não foi alterada. " +
            "Salve com Ctrl+S e execute a cena de teste.", "OK");
    }
}
#endif
