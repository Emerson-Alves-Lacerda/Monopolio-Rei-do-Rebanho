#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PrepararTesteCartas17_5Editor
{
    const string CaminhoCatalogo =
        "Assets/CartasOficiais/Catalogo_22_Cartas.asset";

    [MenuItem("Ferramentas/Cartas Oficiais/6 - Preparar cena de TESTE da Etapa 17.5")]
    public static void PrepararCena()
    {
        var cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (cena.name.IndexOf("Teste", StringComparison.OrdinalIgnoreCase) < 0)
        {
            EditorUtility.DisplayDialog("Proteção", "Abra primeiro uma CÓPIA " +
                "da cena Jogo com 'Teste' no nome.", "OK");
            return;
        }

        var catalogo = AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(
            CaminhoCatalogo);
        var game = UnityEngine.Object.FindObjectOfType<GameManagerJogo>();
        var baralho = UnityEngine.Object.FindObjectOfType<BaralhoManager>();
        var mao = UnityEngine.Object.FindObjectOfType<MaoCartasUIManager>();
        if (catalogo == null || game == null || baralho == null || mao == null)
        {
            EditorUtility.DisplayDialog("Referências", "Confira o Catálogo, " +
                "GameManagerJogo, BaralhoManager e MaoCartasUIManager.", "OK");
            return;
        }
        if (game.cartasOficiaisInterativasUIManager == null ||
            game.cartasOficiaisInterativasUIManager.dropdownCartaOculta == null ||
            game.cartasOficiaisInterativasUIManager.painelInteracao == null)
        {
            EditorUtility.DisplayDialog("Leilão Obrigatório", "Mantenha o " +
                "painel da Etapa 17.4 conectado; ele será usado no Leilão.", "OK");
            return;
        }
        if (mao.dropdownAlvo == null || mao.dropdownCartas == null ||
            mao.botaoUsarCarta == null)
        {
            EditorUtility.DisplayDialog("Mão de Cartas", "Conecte os " +
                "Dropdowns de Carta/Alvo e o botão Usar.", "OK");
            return;
        }

        IdCartaOficial[] efeitos = new IdCartaOficial[] {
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
        IdCartaOficial[] acoes = new IdCartaOficial[] {
            IdCartaOficial.EmbargoComercial,
            IdCartaOficial.HabeasCorpusRural,
            IdCartaOficial.RebanhoAssustado,
            IdCartaOficial.VigilanciaPecuaria,
            IdCartaOficial.LeilaoObrigatorio,
            IdCartaOficial.NemQueAVacaTussa,
            IdCartaOficial.QuandoAsVacasCriaremAsas
        };

        List<CartaEvento> cartas = new List<CartaEvento>();
        foreach (IdCartaOficial id in efeitos)
        {
            CartaEvento c = Encontrar(catalogo, id);
            if (c == null || c.grupo != GrupoCartaEvento.Efeito)
            {
                EditorUtility.DisplayDialog("Carta inválida", "A carta " +
                    id + " não está registrada como Efeito.", "OK");
                return;
            }
            cartas.Add(c);
        }
        foreach (IdCartaOficial id in acoes)
        {
            CartaEvento c = Encontrar(catalogo, id);
            if (c == null || c.grupo != GrupoCartaEvento.Acao)
            {
                EditorUtility.DisplayDialog("Carta inválida", "A carta " +
                    id + " não está registrada como Ação.", "OK");
                return;
            }
            cartas.Add(c);
        }
        Undo.RecordObject(game, "Etapa 17.5: catálogo de ações");
        Undo.RecordObject(baralho, "Etapa 17.5: baralho de 22 cartas");
        game.catalogoCartasOficiais = catalogo;
        baralho.cartasEventos = cartas.ToArray();
        EditorUtility.SetDirty(game);
        EditorUtility.SetDirty(baralho);
        EditorSceneManager.MarkSceneDirty(cena);
        EditorUtility.DisplayDialog("Etapa 17.5", "Cena de teste preparada " +
            "com 22 tipos: 15 Efeitos e 7 Ações. " +
            "Salve com Ctrl+S e inicie a cena de teste.", "OK");
    }

    static CartaEvento Encontrar(CatalogoCartasOficiais catalogo,
        IdCartaOficial id)
    {
        if (catalogo == null || catalogo.registros == null) return null;
        foreach (RegistroCartaOficial r in catalogo.registros)
            if (r != null && r.id == id) return r.carta;
        return null;
    }
}
#endif
