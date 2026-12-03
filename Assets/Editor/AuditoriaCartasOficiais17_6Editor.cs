#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Etapa 17.6: somente AUDITA a cena aberta. NÃO altera assets, scripts
// nem baralhos. Compatível com Unity 2019 / uGUI (sem TMPro).
public static class AuditoriaCartasOficiais17_6Editor
{
    const string CaminhoCatalogo =
        "Assets/CartasOficiais/Catalogo_22_Cartas.asset";

    static readonly HashSet<IdCartaOficial> IdsDeAcao =
        new HashSet<IdCartaOficial> {
            IdCartaOficial.EmbargoComercial,
            IdCartaOficial.HabeasCorpusRural,
            IdCartaOficial.RebanhoAssustado,
            IdCartaOficial.VigilanciaPecuaria,
            IdCartaOficial.LeilaoObrigatorio,
            IdCartaOficial.NemQueAVacaTussa,
            IdCartaOficial.QuandoAsVacasCriaremAsas
        };

    static readonly List<string> Erros = new List<string>();
    static readonly List<string> Avisos = new List<string>();
    static readonly List<string> Informacoes = new List<string>();

    [MenuItem("Ferramentas/Cartas Oficiais/7 - Auditar baralho e cena (Etapa 17.6)")]
    public static void Auditar()
    {
        Erros.Clear();
        Avisos.Clear();
        Informacoes.Clear();

        string cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Informacoes.Add("Cena aberta: " + cena);
        if (cena.IndexOf("Teste", StringComparison.OrdinalIgnoreCase) < 0)
            Avisos.Add("Auditoria feita fora da cena de teste. NÃO substitua o baralho principal ainda.");

        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);
        GameManagerJogo game = UnityEngine.Object.FindObjectOfType<GameManagerJogo>();
        BaralhoManager baralho = UnityEngine.Object.FindObjectOfType<BaralhoManager>();
        DadoController dado = UnityEngine.Object.FindObjectOfType<DadoController>();
        TurnManager turnos = UnityEngine.Object.FindObjectOfType<TurnManager>();
        MaoCartasUIManager mao = UnityEngine.Object.FindObjectOfType<MaoCartasUIManager>();
        CartasOficiaisInterativasUIManager interacoes =
            UnityEngine.Object.FindObjectOfType<CartasOficiaisInterativasUIManager>();
        ControlePaineisLateraisUIManager paineis =
            UnityEngine.Object.FindObjectOfType<ControlePaineisLateraisUIManager>();

        ChecarCatalogo(catalogo);
        ChecarBaralho(catalogo, baralho);
        ChecarReferencias(game, baralho, dado, turnos, mao, interacoes, paineis, catalogo);
        MostrarRelatorio();
    }

    static void ChecarCatalogo(CatalogoCartasOficiais catalogo)
    {
        if (catalogo == null)
        {
            Erros.Add("Catálogo não encontrado em " + CaminhoCatalogo);
            return;
        }
        if (catalogo.registros == null)
        {
            Erros.Add("Catálogo sem lista de registros.");
            return;
        }
        HashSet<IdCartaOficial> ids = new HashSet<IdCartaOficial>();
        HashSet<CartaEvento> cartas = new HashSet<CartaEvento>();
        int acoes = 0;
        int efeitos = 0;
        int semImagem = 0;
        for (int i = 0; i < catalogo.registros.Count; i++)
        {
            RegistroCartaOficial r = catalogo.registros[i];
            if (r == null || r.carta == null)
            {
                Erros.Add("Catálogo: registro " + i + " sem CartaEvento.");
                continue;
            }
            if (!ids.Add(r.id)) Erros.Add("ID repetido: " + r.id);
            if (!cartas.Add(r.carta)) Erros.Add("Asset repetido para mais de um ID: " + r.carta.name);

            bool deveriaAcao = IdsDeAcao.Contains(r.id);
            GrupoCartaEvento grupoCorreto = deveriaAcao
                ? GrupoCartaEvento.Acao : GrupoCartaEvento.Efeito;
            if (r.carta.grupo != grupoCorreto)
                Erros.Add(r.id + ": grupo incorreto: " + r.carta.grupo +
                    " (esperado: " + grupoCorreto + ").");
            if (deveriaAcao) acoes++; else efeitos++;
            if (string.IsNullOrEmpty(r.carta.titulo))
                Avisos.Add(r.id + ": título vazio.");
            if (r.copias < 1) Avisos.Add(r.id + ": copias deve ser >= 1.");

            // O importador 17.1 usa os campos Sprite "imagem" e/ou "imagemCarta".
            // Usa SerializedObject porque versões antigas de CartaEvento variam.
            SerializedObject so = new SerializedObject(r.carta);
            SerializedProperty p = so.FindProperty("imagem");
            if (p == null) p = so.FindProperty("imagemCarta");
            if (p != null && p.propertyType == SerializedPropertyType.ObjectReference)
            {
                if (p.objectReferenceValue == null)
                {
                    semImagem++;
                    Avisos.Add(r.id + ": imagem não atribuída ao asset.");
                }
            }
            else Avisos.Add(r.id + ": campo de imagem não encontrado (confira CartaUIManager).");
        }
        foreach (IdCartaOficial id in Enum.GetValues(typeof(IdCartaOficial)))
            if (!ids.Contains(id)) Erros.Add("ID oficial ausente: " + id);
        if (ids.Count != 22) Erros.Add("IDs distintos: " + ids.Count + " (esperado: 22).");
        if (acoes != 7 || efeitos != 15)
            Erros.Add("Grupos: " + acoes + " Ações e " + efeitos +
                " Efeitos (esperado: 7 e 15).");
        Informacoes.Add("Catálogo: " + ids.Count + " tipos; " + acoes +
            " Ações; " + efeitos + " Efeitos; sem imagem: " + semImagem + ".");
    }

    static void ChecarBaralho(CatalogoCartasOficiais catalogo, BaralhoManager baralho)
    {
        if (baralho == null)
        {
            Erros.Add("BaralhoManager não encontrado na cena.");
            return;
        }
        if (baralho.cartasEventos == null || baralho.cartasEventos.Length == 0)
        {
            Erros.Add("BaralhoManager.cartasEventos está vazio.");
            return;
        }
        if (catalogo == null) return;
        HashSet<IdCartaOficial> ids = new HashSet<IdCartaOficial>();
        int acoes = 0;
        int efeitos = 0;
        for (int i = 0; i < baralho.cartasEventos.Length; i++)
        {
            CartaEvento carta = baralho.cartasEventos[i];
            if (carta == null)
            {
                Erros.Add("BaralhoManager.cartasEventos[" + i + "] está vazio.");
                continue;
            }
            IdCartaOficial id;
            if (!catalogo.TentarIdentificar(carta, out id))
            {
                Erros.Add("Carta ANTIGA ou ausente do catálogo no baralho: " + carta.name);
                continue;
            }
            ids.Add(id);
            if (carta.grupo == GrupoCartaEvento.Acao) acoes++;
            else if (carta.grupo == GrupoCartaEvento.Efeito) efeitos++;
        }
        if (ids.Count != 22)
            Erros.Add("Baralho em cena possui " + ids.Count +
                " tipos oficiais distintos (esperado: 22).");
        Informacoes.Add("Baralho em cena: " + baralho.cartasEventos.Length +
            " cópias; " + ids.Count + " tipos; " + acoes +
            " Ações e " + efeitos + " Efeitos.");
        if (baralho.cartasAnimais == null || baralho.cartasAnimais.Length == 0)
            Avisos.Add("Baralho de animais vazio: verifique cartasAnimais.");
    }

    static void ChecarReferencias(GameManagerJogo game, BaralhoManager baralho,
        DadoController dado, TurnManager turnos, MaoCartasUIManager mao,
        CartasOficiaisInterativasUIManager interacoes,
        ControlePaineisLateraisUIManager paineis,
        CatalogoCartasOficiais catalogo)
    {
        if (game == null) { Erros.Add("GameManagerJogo não encontrado."); return; }
        if (game.catalogoCartasOficiais != catalogo)
            Erros.Add("GameManagerJogo.catalogoCartasOficiais não aponta para Catalogo_22_Cartas.");
        if (game.baralhoManager != baralho)
            Erros.Add("GameManagerJogo.baralhoManager não aponta para o BaralhoManager da cena.");
        if (game.boardManager == null) Erros.Add("GameManagerJogo.boardManager não conectado.");
        if (game.turnManager != turnos) Erros.Add("GameManagerJogo.turnManager não conectado corretamente.");
        if (game.dadoController != dado) Erros.Add("GameManagerJogo.dadoController não conectado corretamente.");
        if (game.maoCartasUIManager != mao)
            Erros.Add("GameManagerJogo.maoCartasUIManager não conectado corretamente.");
        if (game.cartasOficiaisInterativasUIManager != interacoes)
            Erros.Add("GameManagerJogo.cartasOficiaisInterativasUIManager não conectado corretamente.");

        if (turnos == null) Erros.Add("TurnManager não encontrado.");
        else if (turnos.gameManager != game)
            Erros.Add("TurnManager.gameManager não conectado corretamente.");

        if (dado == null) Erros.Add("DadoController não encontrado.");
        else
        {
            if (dado.gameManager != game) Erros.Add("DadoController.gameManager não conectado corretamente.");
            if (dado.turnManager != turnos) Erros.Add("DadoController.turnManager não conectado corretamente.");
            if (dado.boardManager != game.boardManager || dado.boardManager == null)
                Erros.Add("DadoController.boardManager ausente ou diferente do GameManager.");
            if (dado.botaoDado == null) Erros.Add("DadoController.botaoDado não conectado.");
        }

        if (mao == null) Erros.Add("MaoCartasUIManager não encontrado.");
        else
        {
            if (mao.gameManager != game) Erros.Add("MaoCartasUIManager.gameManager não conectado.");
            if (mao.dadoController != dado) Avisos.Add("MaoCartasUIManager.dadoController diferente/ausente (script possui fallback).");
            if (mao.painelMaoCartas == null || mao.dropdownCartas == null ||
                mao.dropdownAlvo == null || mao.botaoUsarCarta == null)
                Erros.Add("Mão de Cartas: painel, dropdowns ou botão Usar não conectados.");
            if (dado != null)
            {
                ExigirPainelDado(dado, mao.painelMaoCartas, "PainelMaoCartas");
                ExigirPainelDado(dado, mao.painelDefesa, "PainelDefesa");
                ExigirPainelDado(dado, mao.painelInterceptacao, "PainelInterceptacao");
            }
        }

        if (interacoes == null) Erros.Add("CartasOficiaisInterativasUIManager não encontrado.");
        else
        {
            if (interacoes.gameManager != game) Erros.Add("Painel interativo: GameManager não conectado.");
            if (interacoes.painelInteracao == null || interacoes.dropdownAlvo == null ||
                interacoes.dropdownCartaOculta == null || interacoes.botaoConfirmar == null ||
                interacoes.textoTitulo == null || interacoes.textoInstrucao == null)
                Erros.Add("Painel interativo: faltam referências essenciais.");
            if (interacoes.togglesNumeros == null || interacoes.togglesNumeros.Length != 6)
                Erros.Add("Painel interativo: togglesNumeros precisa ter 6 posições.");
            else
                for (int i = 0; i < 6; i++)
                    if (interacoes.togglesNumeros[i] == null)
                        Erros.Add("Painel interativo: ToggleNumero" + (i + 1) + " não conectado.");
            if (dado != null) ExigirPainelDado(dado, interacoes.painelInteracao,
                "PainelCartasOficiaisInterativas");
            if (paineis != null && interacoes.painelInteracao != null &&
                !Contem(paineis.paineisObrigatorios, interacoes.painelInteracao))
                Erros.Add("PainelCartasOficiaisInterativas não está em Painéis Obrigatórios do controle lateral.");
        }
        if (paineis == null)
            Avisos.Add("ControlePaineisLateraisUIManager ausente; confirme os bloqueios dos menus laterais.");
    }

    static void ExigirPainelDado(DadoController dado, GameObject painel, string nome)
    {
        if (painel == null) return;
        if (!Contem(dado.paineisQueBloqueiamDado, painel))
            Erros.Add(nome + " não está em DadoController.paineisQueBloqueiamDado.");
    }

    static bool Contem(GameObject[] lista, GameObject objeto)
    {
        if (lista == null || objeto == null) return false;
        for (int i = 0; i < lista.Length; i++)
            if (lista[i] == objeto) return true;
        return false;
    }

    static void MostrarRelatorio()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("ETAPA 17.6 - AUDITORIA DO BARALHO OFICIAL");
        sb.AppendLine("Erros: " + Erros.Count + " | Avisos: " + Avisos.Count);
        foreach (string info in Informacoes) sb.AppendLine("INFO: " + info);
        foreach (string erro in Erros) sb.AppendLine("ERRO: " + erro);
        foreach (string aviso in Avisos) sb.AppendLine("AVISO: " + aviso);
        sb.AppendLine("Esta verificação não substitui testes em Play nem compilação.");

        if (Erros.Count > 0) Debug.LogError(sb.ToString());
        else if (Avisos.Count > 0) Debug.LogWarning(sb.ToString());
        else Debug.Log(sb.ToString());

        EditorUtility.DisplayDialog("Etapa 17.6 - Auditoria",
            Erros.Count == 0
              ? "Auditoria estrutural sem erros. Avisos: " + Avisos.Count +
                ". Veja os detalhes no Console (Window > General > Console)."
              : "Foram encontrados " + Erros.Count + " erro(s) e " +
                Avisos.Count + " aviso(s). Veja o Console para corrigir.", "OK");
    }
}
#endif
