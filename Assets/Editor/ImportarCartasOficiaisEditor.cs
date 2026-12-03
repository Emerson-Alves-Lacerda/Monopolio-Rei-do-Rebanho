#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ImportarCartasOficiaisEditor
{
    const string Pasta = "Assets/CartasOficiais";
    const string PastaImagens = Pasta + "/Imagens";
    const string PastaCartas = Pasta + "/Cartas";
    const string CaminhoCatalogo = Pasta + "/Catalogo_22_Cartas.asset";

    class Definicao
    {
        public IdCartaOficial id;
        public string titulo;
        public string grupo;
        public string tipo;
        public string imagem;
        public string descricao;
        public Definicao(IdCartaOficial id, string titulo, string grupo,
            string tipo, string imagem, string descricao)
        {
            this.id = id; this.titulo = titulo; this.grupo = grupo;
            this.tipo = tipo; this.imagem = imagem; this.descricao = descricao;
        }
    }

    static readonly Definicao[] Dados = {
            new Definicao(IdCartaOficial.ImpostoSobreRiqueza, "Imposto sobre Riqueza", "Efeito", "Negativa", "01_imposto_sobre_riqueza.png", "O jogador com mais propriedades paga $150 ao jogador com menos propriedades (em caso de empate, o valor é dividido entre os que vão receber e/ou pagar)."),
            new Definicao(IdCartaOficial.ApostaDeSorte, "Aposta de Sorte", "Efeito", "Desafio", "02_aposta_de_sorte.png", "Jogue o dado 3 vezes. Para cada resultado 5 ou 6, receba $100. Para cada resultado 1 ou 2, pague $50."),
            new Definicao(IdCartaOficial.BarganhaForcada, "Barganha Forçada", "Efeito", "Desafio", "03_barganha_forcada.png", "Cada outro jogador escolhe dois números diferentes no dado (em 4 jogadores) ou três números diferentes (em 3 jogadores). Role o dado e troque todo seu rebanho com o jogador cujo número saiu. Em 2 jogadores, troque diretamente os rebanhos."),
            new Definicao(IdCartaOficial.BlackCowday, "Black Cowday", "Efeito", "Positiva", "04_black_cowday.png", "O banco vai pagar metade do valor do próximo animal que você comprar, seja do maço ou do Mercado Central."),
            new Definicao(IdCartaOficial.EmbargoComercial, "Embargo Comercial", "Acao", "Ofensiva", "05_embargo_comercial.png", "Escolha um jogador. Você recebe metade da produção de insumos dele por dois turnos."),
            new Definicao(IdCartaOficial.Estiagem, "Estiagem", "Efeito", "Negativa", "06_estiagem.png", "A temperatura subiu drasticamente. Neste turno, sua produção será cortada pela metade."),
            new Definicao(IdCartaOficial.ExpansaoAgressiva, "Expansão Agressiva", "Efeito", "Desafio", "07_expansao_agressiva.png", "Compre uma propriedade até cruzar a Sede novamente e receba $150 de cashback. Se falhar, pague $100 de multa."),
            new Definicao(IdCartaOficial.MetaDeExportacao, "Meta de Exportação", "Efeito", "Desafio", "08_meta_de_exportacao.png", "Se conseguir vender $150 em insumos nas próximas duas rodadas, receba um bônus de $300 do banco."),
            new Definicao(IdCartaOficial.HabeasCorpusRural, "Habeas Corpus Rural", "Acao", "Defensiva", "09_habeas_corpus_rural.png", "Evita a perda de turno e a multa de 10% da Quarentena Veterinária."),
            new Definicao(IdCartaOficial.Dobradinha, "Dobradinha", "Efeito", "Positiva", "10_dobradinha.png", "Na próxima rodada, role 2 dados em vez de apenas um e ande a soma dos dois valores."),
            new Definicao(IdCartaOficial.GeneticaPremium, "Genética Premium", "Efeito", "Positiva", "11_genetica_premium.png", "A próxima venda de insumos rende o triplo do valor e não acumula com o bônus do Frigorífico/Laticínios."),
            new Definicao(IdCartaOficial.RebanhoAssustado, "Rebanho Assustado", "Acao", "Ofensiva", "12_rebanho_assustado.png", "Escolha um jogador. Os animais dele não geram produção no fim do ciclo atual."),
            new Definicao(IdCartaOficial.RoletaHolandesa, "Roleta Holandesa", "Efeito", "Desafio", "13_roleta_holandesa.png", "Escolha um jogador. Ambos embaralham as cartas de animais em sua posse com a face virada para baixo, escolhem uma carta do oponente e trocam as duas cartas selecionadas."),
            new Definicao(IdCartaOficial.SecaSevera, "Seca Severa", "Efeito", "Negativa", "14_seca_severa.png", "Você não pode se mover no próximo turno."),
            new Definicao(IdCartaOficial.SubsidioGovernamental, "Subsídio Governamental", "Efeito", "Positiva", "15_subsidio_governamental.png", "O banco lhe paga $150."),
            new Definicao(IdCartaOficial.SurtoMycobacteriumBovis, "Surto de Mycobacterium bovis", "Efeito", "Negativa", "16_surto_mycobacterium_bovis.png", "Pague $25 por cada animal em seu rebanho."),
            new Definicao(IdCartaOficial.VigilanciaPecuaria, "Vigilância Pecuária", "Acao", "Defensiva", "17_vigilancia_pecuaria.png", "Bloqueia imediatamente uma Ação Ofensiva ou Efeito Negativo direcionado ao jogador."),
            new Definicao(IdCartaOficial.LeilaoObrigatorio, "Leilão Obrigatório", "Acao", "Ofensiva", "18_leilao_obrigatorio.png", "Obrigue um jogador a colocar um animal no Mercado Central pelo preço de $150."),
            new Definicao(IdCartaOficial.ManutencaoCara, "Manutenção Cara", "Efeito", "Negativa", "19_manutencao_cara.png", "Pague $100 para cada Instalação ou Celeiro que você possuir."),
            new Definicao(IdCartaOficial.NemQueAVacaTussa, "Nem que a Vaca Tussa!", "Acao", "Defensiva", "20_nem_que_a_vaca_tussa.png", "Deixa o jogador imune a tudo por 1 turno (exceto efeitos de cartas de seu próprio rebanho)."),
            new Definicao(IdCartaOficial.OscilacaoDeMercado, "Oscilação de Mercado", "Efeito", "Neutra", "21_oscilacao_de_mercado.png", "Se possuir 3 ou mais animais, perca $100. Se possuir 2 ou menos, ganhe $100."),
            new Definicao(IdCartaOficial.QuandoAsVacasCriaremAsas, "Quando as Vacas Criarem Asas...", "Acao", "Defensiva", "22_quando_as_vacas_criarem_asas.png", "Anula todos os efeitos negativos das habilidades de seus animais por 1 turno.")
    };

    [MenuItem("Ferramentas/Cartas Oficiais/1 - Criar ou atualizar 22 cartas")]
    public static void CriarCartas()
    {
        GarantirPasta("Assets", "CartasOficiais");
        GarantirPasta(Pasta, "Imagens");
        GarantirPasta(Pasta, "Cartas");

        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);
        if (catalogo == null)
        {
            catalogo = ScriptableObject.CreateInstance<CatalogoCartasOficiais>();
            AssetDatabase.CreateAsset(catalogo, CaminhoCatalogo);
        }

        List<RegistroCartaOficial> novos = new List<RegistroCartaOficial>();
        List<string> erros = new List<string>();
        foreach (Definicao definicao in Dados)
        {
            string caminhoImagem = PastaImagens + "/" + definicao.imagem;
            if (!File.Exists(caminhoImagem))
            {
                erros.Add("Imagem ausente: " + caminhoImagem);
                continue;
            }
            TextureImporter importador = AssetImporter.GetAtPath(caminhoImagem) as TextureImporter;
            if (importador != null)
            {
                bool alterou = importador.textureType != TextureImporterType.Sprite ||
                    importador.spriteImportMode != SpriteImportMode.Single;
                if (alterou)
                {
                    importador.textureType = TextureImporterType.Sprite;
                    importador.spriteImportMode = SpriteImportMode.Single;
                    importador.mipmapEnabled = false;
                    importador.SaveAndReimport();
                }
            }
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(caminhoImagem);
            if (sprite == null)
            {
                erros.Add("Não foi possível importar Sprite: " + caminhoImagem);
                continue;
            }

            string caminhoCarta = PastaCartas + "/Carta_" + definicao.id + ".asset";
            CartaEvento carta = AssetDatabase.LoadAssetAtPath<CartaEvento>(caminhoCarta);
            if (carta == null)
            {
                carta = ScriptableObject.CreateInstance<CartaEvento>();
                AssetDatabase.CreateAsset(carta, caminhoCarta);
            }
            SerializedObject so = new SerializedObject(carta);
            DefinirString(so, "titulo", definicao.titulo);
            DefinirString(so, "descricao", definicao.descricao);
            DefinirString(so, "nome", definicao.titulo); // opcional em versões antigas
            DefinirEnum(so, "grupo", definicao.grupo, erros);
            DefinirEnum(so, "tipo", definicao.tipo, erros);
            DefinirEnum(so, "efeito", "Nenhum", erros);
            // Nomes alternativos compatíveis com versões anteriores da UI.
            DefinirImagem(so, "imagem", sprite);
            DefinirImagem(so, "imagemCarta", sprite);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(carta);

            int copias = 1;
            foreach (RegistroCartaOficial antigo in catalogo.registros)
            {
                if (antigo != null && antigo.id == definicao.id)
                {
                    copias = Mathf.Max(1, antigo.copias);
                    break;
                }
            }
            novos.Add(new RegistroCartaOficial {
                id = definicao.id, carta = carta, copias = copias
            });
        }

        catalogo.registros = novos;
        EditorUtility.SetDirty(catalogo);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (erros.Count == 0 && novos.Count == 22)
        {
            EditorUtility.DisplayDialog("Cartas oficiais",
                "22 cartas criadas com imagens, textos e catálogo. " +
                "As cartas antigas ainda não foram substituídas no BaralhoManager. " +
                "Aguarde a implementação das regras oficiais antes de ativar.", "OK");
        }
        else
        {
            Debug.LogError("IMPORTAÇÃO INCOMPLETA: " + string.Join("\n", erros.ToArray()));
            EditorUtility.DisplayDialog("Cartas oficiais — atenção",
                "Foram criadas " + novos.Count + "/22 cartas. Veja o Console.", "OK");
        }
        Selection.activeObject = catalogo;
    }

    // Só ativar depois de implementar os efeitos da nova coleção.
    [MenuItem("Ferramentas/Cartas Oficiais/2 - Substituir baralho da cena (depois das regras)")]
    public static void SubstituirBaralho()
    {
        CatalogoCartasOficiais catalogo =
            AssetDatabase.LoadAssetAtPath<CatalogoCartasOficiais>(CaminhoCatalogo);
        if (catalogo == null || catalogo.QuantidadeDeTiposValidos() != 22)
        {
            EditorUtility.DisplayDialog("Falta o catálogo",
                "Execute primeiro o item 1 e confirme as 22 cartas.", "OK");
            return;
        }
        BaralhoManager baralho = UnityEngine.Object.FindObjectOfType<BaralhoManager>();
        if (baralho == null)
        {
            EditorUtility.DisplayDialog("BaralhoManager não encontrado",
                "Abra a cena Jogo e verifique o BaralhoManager na Hierarchy.", "OK");
            return;
        }
        bool confirmou = EditorUtility.DisplayDialog("Atenção: trocar cartas",
            "Isto substituirá o array Cartas Eventos da cena Jogo. " +
            "As regras oficiais precisam estar implementadas antes de jogar. " +
            "Você já salvou uma cópia da cena?", "Substituir", "Cancelar");
        if (!confirmou) return;

        Undo.RecordObject(baralho, "Trocar baralho para cartas oficiais");
        baralho.cartasEventos = catalogo.GerarArrayDoBaralho();
        EditorUtility.SetDirty(baralho);
        EditorSceneManager.MarkSceneDirty(baralho.gameObject.scene);
        Debug.Log("Novo baralho configurado com " +
            baralho.cartasEventos.Length + " cópias e 22 tipos oficiais.");
    }

    static void GarantirPasta(string pai, string nome)
    {
        string caminho = pai + "/" + nome;
        if (!AssetDatabase.IsValidFolder(caminho))
            AssetDatabase.CreateFolder(pai, nome);
    }
    static void DefinirString(SerializedObject so, string nome, string valor)
    {
        SerializedProperty p = so.FindProperty(nome);
        if (p != null && p.propertyType == SerializedPropertyType.String)
            p.stringValue = valor;
    }
    static void DefinirImagem(SerializedObject so, string nome, Sprite sprite)
    {
        SerializedProperty p = so.FindProperty(nome);
        if (p != null && p.propertyType == SerializedPropertyType.ObjectReference)
            p.objectReferenceValue = sprite;
    }
    static void DefinirEnum(SerializedObject so, string nome, string valor,
        List<string> erros)
    {
        SerializedProperty p = so.FindProperty(nome);
        if (p == null || p.propertyType != SerializedPropertyType.Enum)
        {
            erros.Add("Campo enum não localizado: " + nome + " em " + so.targetObject.name);
            return;
        }
        for (int i = 0; i < p.enumNames.Length; i++)
        {
            if (string.Equals(p.enumNames[i], valor,
                StringComparison.OrdinalIgnoreCase))
            {
                p.enumValueIndex = i;
                return;
            }
        }
        erros.Add("Valor de enum ausente: " + nome + "=" + valor +
            " em " + so.targetObject.name);
    }
}
#endif
