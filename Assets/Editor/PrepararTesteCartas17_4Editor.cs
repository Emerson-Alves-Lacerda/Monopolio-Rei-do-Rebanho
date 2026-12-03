#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class PrepararTesteCartas17_4Editor
{
    const string CaminhoCatalogo =
        "Assets/CartasOficiais/Catalogo_22_Cartas.asset";

    [MenuItem("Ferramentas/Cartas Oficiais/5 - Preparar cena de TESTE da Etapa 17.4")]
    public static void PrepararCena()
    {
        var cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (cena.name.IndexOf("Teste", StringComparison.OrdinalIgnoreCase) < 0)
        {
            EditorUtility.DisplayDialog("Proteção de cena", "Abra uma CÓPIA " +
                "de sua cena Jogo com 'Teste' no nome. Não alteraremos a cena principal.", "OK");
            return;
        }

        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);
        GameManagerJogo game = UnityEngine.Object.FindObjectOfType<GameManagerJogo>();
        BaralhoManager baralho = UnityEngine.Object.FindObjectOfType<BaralhoManager>();

        if (catalogo == null || game == null || baralho == null)
        {
            EditorUtility.DisplayDialog("Referências ausentes", "Confira o " +
                "Catalogo_22_Cartas, GameManagerJogo e BaralhoManager.", "OK");
            return;
        }
        if (game.cartasOficiaisInterativasUIManager == null ||
            game.cartasOficiaisInterativasUIManager.painelInteracao == null)
        {
            EditorUtility.DisplayDialog("Painel interativo", "Configure antes " +
                "o CartasOficiaisInterativasUIManager e seu PainelInteracao " +
                "no GameManager. Esse painel é indispensável para Barganha e Roleta.", "OK");
            return;
        }
        var ui = game.cartasOficiaisInterativasUIManager;
        if (ui.dropdownAlvo == null || ui.dropdownCartaOculta == null ||
            ui.togglesNumeros == null || ui.togglesNumeros.Length != 6 ||
            ui.textoTitulo == null || ui.textoInstrucao == null)
        {
            EditorUtility.DisplayDialog("Ligações incompletas", "Configure os " +
                "Dropdowns, os seis Toggles em ordem e os textos no " +
                "CartasOficiaisInterativasUIManager antes de preparar a cena.", "OK");
            return;
        }
        foreach (Toggle numero in ui.togglesNumeros)
        {
            if (numero == null)
            {
                EditorUtility.DisplayDialog("Toggle ausente", "Preencha " +
                    "todos os seis Toggles de números no Inspector.", "OK");
                return;
            }
        }

        IdCartaOficial[] ids = new IdCartaOficial[] {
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
            IdCartaOficial.GeneticaPremium,
            IdCartaOficial.BarganhaForcada,
            IdCartaOficial.RoletaHolandesa,
            IdCartaOficial.SecaSevera
        };

        List<CartaEvento> selecionadas = new List<CartaEvento>();
        foreach (IdCartaOficial id in ids)
        {
            CartaEvento achada = null;
            foreach (RegistroCartaOficial r in catalogo.registros)
                if (r != null && r.id == id) { achada = r.carta; break; }

            if (achada == null || achada.grupo != GrupoCartaEvento.Efeito)
            {
                EditorUtility.DisplayDialog("Carta inválida", "Confira o asset " +
                    "CartaEvento do catálogo: " + id + " (deve ser Efeito).", "OK");
                return;
            }
            selecionadas.Add(achada);
        }

        Undo.RecordObject(game, "Preparar cartas 17.4");
        Undo.RecordObject(baralho, "Preparar 15 cartas Efeito");
        game.catalogoCartasOficiais = catalogo;
        baralho.cartasEventos = selecionadas.ToArray();
        EditorUtility.SetDirty(game);
        EditorUtility.SetDirty(baralho);
        EditorSceneManager.MarkSceneDirty(cena);
        EditorUtility.DisplayDialog("Etapa 17.4", "Cena de TESTE configurada " +
            "com as 15 Cartas de Efeito oficiais; as 7 Cartas de Ação " +
            "ainda NÃO foram ativadas. Salve com Ctrl+S.", "OK");
    }
}
#endif
