#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// ETAPA 17.7 — Unity 2019.4.41f2 / uGUI.
// Promove uma cena de TESTE validada à cena Jogo.
// Mantém o caminho e o .meta (GUID) da cena Jogo original.
// Sempre cria um backup ANTES de substituir o arquivo .unity.
// NÃO modifica scripts de gameplay, prefabs, imagens ou ScriptableObjects.
public static class IntegrarCartasOficiais17_7Editor
{
    const string NomeFonte = "Jogo_TesteCartas17_6";
    const string NomeDestino = "Jogo";
    const string CaminhoCatalogo = "Assets/CartasOficiais/Catalogo_22_Cartas.asset";
    const string PastaBackup = "Assets/BackupCenas/Etapa17_7";

    static readonly HashSet<IdCartaOficial> IdsAcoes =
        new HashSet<IdCartaOficial> {
            IdCartaOficial.EmbargoComercial,
            IdCartaOficial.HabeasCorpusRural,
            IdCartaOficial.RebanhoAssustado,
            IdCartaOficial.VigilanciaPecuaria,
            IdCartaOficial.LeilaoObrigatorio,
            IdCartaOficial.NemQueAVacaTussa,
            IdCartaOficial.QuandoAsVacasCriaremAsas
        };

    [MenuItem("Ferramentas/Cartas Oficiais/8 - Conferir antes da integracao (17.7)")]
    public static void Conferir()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Etapa 17.7", "Saia do modo Play para conferir a cena.", "OK");
            return;
        }

        Scene cena = SceneManager.GetActiveScene();
        var erros = new List<string>();
        if (cena.name != NomeFonte)
            erros.Add("Abra a cena " + NomeFonte + " antes de integrar.");
        ValidarCena(cena, erros);

        string fonte = LocalizarCena(NomeFonte, erros);
        string destino = LocalizarCena(NomeDestino, erros);
        ValidarBuildSettings(destino, erros);

        string mensagem = Relatorio(cena.name, fonte, destino, erros);
        if (erros.Count > 0) Debug.LogError(mensagem);
        else Debug.Log(mensagem);
        EditorUtility.DisplayDialog("Etapa 17.7 — Conferência",
            erros.Count == 0
                ? "Nenhum erro detectado. Confira também os testes em Play antes da publicação."
                : "Encontrados " + erros.Count + " problemas. Confira o Console.", "OK");
    }

    [MenuItem("Ferramentas/Cartas Oficiais/9 - Publicar cena Jogo COM BACKUP (17.7)")]
    public static void Publicar()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Etapa 17.7", "Saia do modo Play antes de publicar.", "OK");
            return;
        }
        if (SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().name != NomeFonte)
        {
            EditorUtility.DisplayDialog("Etapa 17.7 — Proteção",
                "Abra somente a cena " + NomeFonte + " (sem outras cenas carregadas).", "OK");
            return;
        }
        var erros = new List<string>();
        Scene cenaFonte = SceneManager.GetActiveScene();
        ValidarCena(cenaFonte, erros);
        string fonte = LocalizarCena(NomeFonte, erros);
        string destino = LocalizarCena(NomeDestino, erros);
        ValidarBuildSettings(destino, erros);
        if (erros.Count > 0)
        {
            Debug.LogError(Relatorio(cenaFonte.name, fonte, destino, erros));
            EditorUtility.DisplayDialog("Etapa 17.7 — Bloqueado",
                "A integração foi cancelada. Corrija " + erros.Count +
                " erro(s) identificados no Console.", "OK");
            return;
        }

        bool confirmou = EditorUtility.DisplayDialog(
            "ATENÇÃO — Substituir a cena Jogo",
            "A cena " + NomeFonte + " substituirá TODO o conteúdo da cena " +
            NomeDestino + " (objetos, posições e referências).\n\n" +
            "Um backup da Jogo atual será criado em " + PastaBackup + ".\n\n" +
            "Prossiga somente se testou as cartas em Play e não fez alterações " +
            "exclusivas na cena Jogo que precise preservar.",
            "Criar backup e publicar", "Cancelar");
        if (!confirmou) return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.LogWarning("Etapa 17.7: cancelado antes do backup.");
            return;
        }
        // Revalida depois de salvar, garantindo que publicamos a fonte correta.
        if (SceneManager.GetActiveScene().name != NomeFonte)
        {
            EditorUtility.DisplayDialog("Etapa 17.7", "A cena ativa mudou; operação cancelada.", "OK");
            return;
        }

        GarantirPasta("Assets", "BackupCenas");
        GarantirPasta("Assets/BackupCenas", "Etapa17_7");
        string nomeBackup = "Jogo_antes_17_7_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".unity";
        string backup = AssetDatabase.GenerateUniqueAssetPath(PastaBackup + "/" + nomeBackup);
        if (!AssetDatabase.CopyAsset(destino, backup))
        {
            EditorUtility.DisplayDialog("Etapa 17.7 — Cancelado",
                "Não foi possível criar o backup. A cena Jogo NÃO foi alterada.", "OK");
            return;
        }
        AssetDatabase.SaveAssets();
        string arquivoFonte = Absoluto(fonte);
        string arquivoDestino = Absoluto(destino);
        string arquivoBackup = Absoluto(backup);
        bool arquivoSubstituido = false;
        try
        {
            if (!File.Exists(arquivoFonte) || !File.Exists(arquivoDestino) ||
                !File.Exists(arquivoBackup))
                throw new IOException("Não foi possível localizar os arquivos de cena ou backup.");

            // Copia APENAS o .unity. NÃO copia o .meta: o GUID de Jogo é preservado.
            File.Copy(arquivoFonte, arquivoDestino, true);
            arquivoSubstituido = true;
            AssetDatabase.ImportAsset(destino, ImportAssetOptions.ForceUpdate);
            Scene cenaNova = EditorSceneManager.OpenScene(destino, OpenSceneMode.Single);
            var errosDepois = new List<string>();
            ValidarCena(cenaNova, errosDepois);
            ValidarBuildSettings(destino, errosDepois);
            if (errosDepois.Count > 0)
                throw new InvalidOperationException(
                    "Falha na validação após publicar:\n- " + string.Join("\n- ", errosDepois.ToArray()));

            Debug.Log("ETAPA 17.7 — CENA JOGO PUBLICADA COM SUCESSO\n" +
                "Origem: " + fonte + "\nDestino: " + destino +
                "\nBackup: " + backup +
                "\n22 tipos oficiais (15 Efeitos / 7 Ações) e referências essenciais conferidos.\n" +
                "A publicação não substitui testes em Play a partir do MenuPrincipal.");
            EditorUtility.DisplayDialog("Etapa 17.7 — Concluída",
                "A cena Jogo foi atualizada e validada.\n\n" +
                "Backup: " + backup + "\n\n" +
                "Agora teste MenuPrincipal → ConfiguracaoPartida → Jogo em Play.", "OK");
        }
        catch (Exception ex)
        {
            Debug.LogError("Etapa 17.7 — Falha: " + ex.Message);
            if (arquivoSubstituido && File.Exists(arquivoBackup))
            {
                try
                {
                    File.Copy(arquivoBackup, arquivoDestino, true);
                    AssetDatabase.ImportAsset(destino, ImportAssetOptions.ForceUpdate);
                    EditorSceneManager.OpenScene(destino, OpenSceneMode.Single);
                    Debug.LogWarning("Etapa 17.7: a cena Jogo original foi restaurada do backup: " + backup);
                }
                catch (Exception restauracao)
                {
                    Debug.LogError("RESTORE MANUAL NECESSÁRIO. Backup: " + backup +
                        "\nErro ao restaurar: " + restauracao.Message);
                }
            }
            EditorUtility.DisplayDialog("Etapa 17.7 — Falha",
                "A publicação falhou. Veja o Console e o backup em:\n" + backup,
                "OK");
        }
    }

    [MenuItem("Ferramentas/Cartas Oficiais/10 - Conferir Jogo publicado (17.7)")]
    public static void ConferirJogo()
    {
        Scene cena = SceneManager.GetActiveScene();
        var erros = new List<string>();
        if (cena.name != NomeDestino)
            erros.Add("Abra a cena Jogo publicada.");
        ValidarCena(cena, erros);
        string destino = LocalizarCena(NomeDestino, erros);
        ValidarBuildSettings(destino, erros);
        string relatorio = Relatorio(cena.name, "-", destino, erros);
        if (erros.Count == 0) Debug.Log(relatorio);
        else Debug.LogError(relatorio);
        EditorUtility.DisplayDialog("Etapa 17.7 — Jogo publicado",
            erros.Count == 0
                ? "Erros: 0. Cena Jogo configurada com as 22 cartas. Teste em Play pelo MenuPrincipal."
                : "Erros: " + erros.Count + ". Consulte o Console.", "OK");
    }

    static void ValidarCena(Scene cena, List<string> erros)
    {
        if (!cena.IsValid() || !cena.isLoaded)
        {
            erros.Add("A cena atual não está carregada corretamente.");
            return;
        }
        GameManagerJogo game = Encontrar<GameManagerJogo>(cena);
        BoardManager board = Encontrar<BoardManager>(cena);
        DadoController dado = Encontrar<DadoController>(cena);
        TurnManager turnos = Encontrar<TurnManager>(cena);
        BaralhoManager baralho = Encontrar<BaralhoManager>(cena);
        MaoCartasUIManager mao = Encontrar<MaoCartasUIManager>(cena);
        CartasOficiaisInterativasUIManager interacoes =
            Encontrar<CartasOficiaisInterativasUIManager>(cena);
        ControlePaineisLateraisUIManager laterais =
            Encontrar<ControlePaineisLateraisUIManager>(cena);
        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);

        if (game == null) erros.Add("GameManagerJogo não encontrado.");
        if (board == null) erros.Add("BoardManager não encontrado.");
        if (dado == null) erros.Add("DadoController não encontrado.");
        if (turnos == null) erros.Add("TurnManager não encontrado.");
        if (baralho == null) erros.Add("BaralhoManager não encontrado.");
        if (mao == null) erros.Add("MaoCartasUIManager não encontrado.");
        if (interacoes == null) erros.Add("CartasOficiaisInterativasUIManager não encontrado.");
        if (laterais == null) erros.Add("ControlePaineisLateraisUIManager não encontrado.");
        if (catalogo == null) erros.Add("Catalogo_22_Cartas.asset não encontrado.");
        if (erros.Count > 0) return;

        var mapa = new Dictionary<CartaEvento, IdCartaOficial>();
        var idsCatalogo = new HashSet<IdCartaOficial>();
        int acoesCatalogo = 0, efeitosCatalogo = 0;
        if (catalogo.registros == null) erros.Add("Catálogo sem lista de registros.");
        else foreach (RegistroCartaOficial r in catalogo.registros)
        {
            if (r == null || r.carta == null)
            {
                erros.Add("Há um registro de carta vazio no catálogo.");
                continue;
            }
            if (!idsCatalogo.Add(r.id)) erros.Add("ID duplicado: " + r.id);
            if (mapa.ContainsKey(r.carta)) erros.Add("Asset duplicado: " + r.carta.name);
            else mapa.Add(r.carta, r.id);
            bool acao = IdsAcoes.Contains(r.id);
            if (r.carta.grupo != (acao ? GrupoCartaEvento.Acao : GrupoCartaEvento.Efeito))
                erros.Add("Grupo incorreto da carta " + r.id);
            if (acao) acoesCatalogo++; else efeitosCatalogo++;
        }
        if (idsCatalogo.Count != 22 || acoesCatalogo != 7 || efeitosCatalogo != 15)
            erros.Add("Catálogo precisa ter 22 tipos: 7 Ações e 15 Efeitos.");
        foreach (IdCartaOficial id in Enum.GetValues(typeof(IdCartaOficial)))
            if (!idsCatalogo.Contains(id)) erros.Add("ID ausente do catálogo: " + id);

        if (baralho.cartasEventos == null) erros.Add("Cartas Eventos está vazio.");
        else
        {
            var idsBaralho = new HashSet<IdCartaOficial>();
            for (int i = 0; i < baralho.cartasEventos.Length; i++)
            {
                CartaEvento carta = baralho.cartasEventos[i];
                if (carta == null || !mapa.ContainsKey(carta))
                    erros.Add("Carta antiga/nula no BaralhoManager, posição " + i);
                else idsBaralho.Add(mapa[carta]);
            }
            if (idsBaralho.Count != 22)
                erros.Add("Baralho precisa conter os 22 tipos oficiais (atual: " + idsBaralho.Count + ").");
        }
        if (baralho.cartasAnimais == null || baralho.cartasAnimais.Length == 0)
            erros.Add("Baralho de animais vazio.");

        if (game.catalogoCartasOficiais != catalogo)
            erros.Add("GameManagerJogo.catalogoCartasOficiais diferente do catálogo oficial.");
        if (game.boardManager != board || dado.boardManager != board)
            erros.Add("BoardManager não é a mesma referência no GameManagerJogo e DadoController.");
        if (game.baralhoManager != baralho)
            erros.Add("GameManagerJogo.baralhoManager diferente do baralho da cena.");
        if (game.turnManager != turnos || turnos.gameManager != game ||
            dado.turnManager != turnos || dado.gameManager != game)
            erros.Add("Referências de turnos, GameManager ou DadoController incompatíveis.");
        if (game.dadoController != dado || dado.botaoDado == null)
            erros.Add("GameManagerJogo.dadoController ou botão do dado não conectado.");
        if (game.maoCartasUIManager != mao || mao.gameManager != game)
            erros.Add("MaoCartasUIManager não conectado corretamente.");
        if (game.cartasOficiaisInterativasUIManager != interacoes ||
            interacoes.gameManager != game)
            erros.Add("Painel interativo não conectado ao GameManagerJogo.");

        if (mao.painelMaoCartas == null || mao.dropdownCartas == null ||
            mao.dropdownAlvo == null || mao.botaoUsarCarta == null)
            erros.Add("Mão de cartas tem campos obrigatórios vazios.");
        if (interacoes.painelInteracao == null || interacoes.dropdownAlvo == null ||
            interacoes.dropdownCartaOculta == null || interacoes.botaoConfirmar == null)
            erros.Add("Painel de cartas interativas tem campos obrigatórios vazios.");
        if (interacoes.togglesNumeros == null || interacoes.togglesNumeros.Length != 6)
            erros.Add("Painel interativo precisa ter 6 toggles de dado.");
        else foreach (var toggle in interacoes.togglesNumeros)
            if (toggle == null) erros.Add("Um dos toggles do painel interativo não está conectado.");

        if (!Contem(dado.paineisQueBloqueiamDado, mao.painelMaoCartas) ||
            !Contem(dado.paineisQueBloqueiamDado, mao.painelDefesa) ||
            !Contem(dado.paineisQueBloqueiamDado, mao.painelInterceptacao) ||
            !Contem(dado.paineisQueBloqueiamDado, interacoes.painelInteracao))
            erros.Add("Algum painel obrigatório não está bloqueando o dado.");
        if (!Contem(laterais.paineisObrigatorios, interacoes.painelInteracao))
            erros.Add("Painel interativo ausente dos Painéis Obrigatórios laterais.");
    }

    static T Encontrar<T>(Scene cena) where T : Component
    {
        foreach (GameObject root in cena.GetRootGameObjects())
        {
            T[] achados = root.GetComponentsInChildren<T>(true);
            if (achados != null && achados.Length > 0) return achados[0];
        }
        return null;
    }

    static bool Contem(GameObject[] lista, GameObject painel)
    {
        if (lista == null || painel == null) return false;
        foreach (GameObject item in lista) if (item == painel) return true;
        return false;
    }

    static string LocalizarCena(string nome, List<string> erros)
    {
        string resultado = null;
        foreach (string guid in AssetDatabase.FindAssets("t:Scene"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!string.Equals(Path.GetFileNameWithoutExtension(path), nome,
                StringComparison.OrdinalIgnoreCase)) continue;
            if (resultado != null)
            {
                erros.Add("Há várias cenas chamadas " + nome + ". Renomeie as duplicatas antes de publicar.");
                return null;
            }
            resultado = path;
        }
        if (resultado == null) erros.Add("Cena " + nome + ".unity não encontrada em Assets.");
        return resultado;
    }

    static void ValidarBuildSettings(string destino, List<string> erros)
    {
        if (string.IsNullOrEmpty(destino)) return;
        EditorBuildSettingsScene[] cenas = EditorBuildSettings.scenes;
        if (cenas == null || cenas.Length < 3 || !cenas[2].enabled || cenas[2].path != destino)
            erros.Add("Build Settings: Jogo deve ser a cena habilitada no índice 2 " +
                "(MenuPrincipal=0, ConfiguracaoPartida=1, Jogo=2).");
    }

    static void GarantirPasta(string pai, string nome)
    {
        string caminho = pai + "/" + nome;
        if (!AssetDatabase.IsValidFolder(caminho)) AssetDatabase.CreateFolder(pai, nome);
    }

    static string Absoluto(string assetPath)
    {
        string raizProjeto = Path.GetDirectoryName(Application.dataPath);
        return Path.Combine(raizProjeto,
            assetPath.Replace('/', Path.DirectorySeparatorChar));
    }

    static string Relatorio(string nomeCena, string fonte, string destino, List<string> erros)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ETAPA 17.7 — INTEGRAÇÃO DO BARALHO OFICIAL");
        sb.AppendLine("Cena ativa: " + nomeCena);
        sb.AppendLine("Fonte: " + fonte);
        sb.AppendLine("Destino: " + destino);
        sb.AppendLine("Erros: " + erros.Count);
        foreach (string erro in erros) sb.AppendLine("ERRO: " + erro);
        if (erros.Count == 0)
            sb.AppendLine("22 cartas (7 Ações/15 Efeitos), managers e painéis: conferidos.");
        sb.AppendLine("A verificação não substitui testes em Play.");
        return sb.ToString();
    }
}
#endif
