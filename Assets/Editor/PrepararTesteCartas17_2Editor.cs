#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Ferramenta opcional e SEGURA de teste:
// aceita somente cenas cujo nome contenha "Teste".
public static class PrepararTesteCartas17_2Editor
{
    const string CaminhoCatalogo =
        "Assets/CartasOficiais/Catalogo_22_Cartas.asset";

    [MenuItem("Ferramentas/Cartas Oficiais/3 - Preparar cena de TESTE da Etapa 17.2")]
    public static void PrepararCenaDeTeste()
    {
        var cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(cena.name) ||
            cena.name.IndexOf("Teste", StringComparison.OrdinalIgnoreCase) < 0)
        {
            EditorUtility.DisplayDialog("Proteção da cena original",
                "Duplique a cena Jogo e abra a cópia com um nome contendo " +
                "'Teste', por exemplo Jogo_TesteCartas. " +
                "Esta ferramenta não altera a cena principal.", "OK");
            return;
        }

        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);
        BaralhoManager baralho = UnityEngine.Object.FindObjectOfType<BaralhoManager>();
        GameManagerJogo gameManager = UnityEngine.Object.FindObjectOfType<GameManagerJogo>();

        if (catalogo == null || baralho == null || gameManager == null)
        {
            EditorUtility.DisplayDialog("Faltam referências",
                "Verifique Catalogo_22_Cartas, BaralhoManager e GameManagerJogo " +
                "na cena de teste.", "OK");
            return;
        }

        IdCartaOficial[] ids = new IdCartaOficial[]
        {
            IdCartaOficial.SubsidioGovernamental,
            IdCartaOficial.OscilacaoDeMercado,
            IdCartaOficial.ManutencaoCara,
            IdCartaOficial.SurtoMycobacteriumBovis,
            IdCartaOficial.ImpostoSobreRiqueza,
            IdCartaOficial.ApostaDeSorte
        };

        List<CartaEvento> cartas = new List<CartaEvento>();
        foreach (IdCartaOficial id in ids)
        {
            CartaEvento carta = null;
            foreach (RegistroCartaOficial registro in catalogo.registros)
            {
                if (registro != null && registro.id == id)
                {
                    carta = registro.carta;
                    break;
                }
            }

            if (carta == null || carta.grupo != GrupoCartaEvento.Efeito)
            {
                EditorUtility.DisplayDialog("Carta não encontrada",
                    "Falta uma Carta de Efeito válida para: " + id, "OK");
                return;
            }
            cartas.Add(carta);
        }

        Undo.RecordObject(gameManager, "Associar catálogo oficial");
        Undo.RecordObject(baralho, "Baralho de teste com 6 cartas oficiais");
        gameManager.catalogoCartasOficiais = catalogo;
        baralho.cartasEventos = cartas.ToArray();
        EditorUtility.SetDirty(gameManager);
        EditorUtility.SetDirty(baralho);
        EditorSceneManager.MarkSceneDirty(cena);

        EditorUtility.DisplayDialog("Teste pronto",
            "As 6 cartas imediatas foram vinculadas SOMENTE à cena de teste. " +
            "Use Ctrl+S e Play. A cena principal não foi modificada.", "OK");
    }
}
#endif
