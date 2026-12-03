#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Etapa 19: cria dois assets .mat persistentes e conecta-os ao Dado3DVisual.
/// O Unity inclui os shaders como dependencia da cena no build.
/// Execute fora do Play, com a cena Jogo aberta.
/// </summary>
public static class CorrigirMateriaisDado3D19Editor
{
    private const string Pasta = "Assets/Materials/Dado3D19";
    private const string CaminhoCorpo = Pasta + "/Material_Dado_Madeira.mat";
    private const string CaminhoPontos = Pasta + "/Material_Dado_Pontos.mat";

    [MenuItem("Ferramentas/Dado 3D/4 - Corrigir materiais para build (Etapa 19)")]
    public static void Corrigir()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("Saia do Play Mode antes de corrigir os materiais do dado 3D.");
            return;
        }

        DadoController controller = Object.FindObjectOfType<DadoController>();
        if (controller == null || controller.imagemDado == null)
        {
            Debug.LogError("DadoController/Imagem Dado nao encontrado. " +
                           "Abra a cena Jogo e confira o Inspector.");
            return;
        }

        Dado3DVisual visual = controller.imagemDado.GetComponent<Dado3DVisual>();
        if (visual == null)
        {
            Debug.LogError("Dado3DVisual ausente em '" + controller.imagemDado.name +
                           "'. Execute antes Ferramentas > Dado 3D > 1 - Instalar na cena aberta.");
            return;
        }

        // A procura por shader aqui ocorre dentro do Editor (nao no build).
        Shader shaderCorpo = Shader.Find("Standard");
        if (shaderCorpo == null) shaderCorpo = Shader.Find("Unlit/Texture");
        Shader shaderPontos = Shader.Find("Standard");
        if (shaderPontos == null) shaderPontos = Shader.Find("Unlit/Color");
        if (shaderCorpo == null || shaderPontos == null)
        {
            Debug.LogError("Nao consegui encontrar shaders no Editor. " +
                           "Verifique o Render Pipeline do projeto antes de continuar.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(Pasta))
            AssetDatabase.CreateFolder("Assets/Materials", "Dado3D19");

        Material corpo = CriarOuAtualizarMaterial(CaminhoCorpo, shaderCorpo, Color.white);
        Material pontos = CriarOuAtualizarMaterial(CaminhoPontos, shaderPontos,
            new Color(0.13f, 0.072f, 0.033f, 1f));

        if (corpo == null || pontos == null)
        {
            Debug.LogError("Falha ao criar os dois materiais do dado.");
            return;
        }

        Undo.RecordObject(visual, "Ligar materiais do dado 3D ao build");
        visual.imagem2D = controller.imagemDado;
        visual.materialBaseCorpo = corpo;
        visual.materialBasePontos = pontos;
        visual.enabled = true;
        EditorUtility.SetDirty(visual);

        Undo.RecordObject(controller, "Conectar visual 3D do dado");
        controller.dado3DVisual = visual;
        EditorUtility.SetDirty(controller);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);

        Debug.Log("[DADO3D] Materiais salvos e conectados ao Dado3DVisual. " +
                  "Corpo=" + corpo.shader.name + "; Pontos=" + pontos.shader.name +
                  ". Pressione Ctrl+S e gere um NOVO Build And Run.");
        Selection.activeGameObject = controller.imagemDado.gameObject;
    }

    [MenuItem("Ferramentas/Dado 3D/5 - Verificar materiais do build (Etapa 19)")]
    public static void Verificar()
    {
        DadoController controller = Object.FindObjectOfType<DadoController>();
        if (controller == null || controller.dado3DVisual == null)
        {
            Debug.LogError("[DADO3D] DadoController ou referencia Dado3DVisual ausente.");
            return;
        }
        Dado3DVisual visual = controller.dado3DVisual;
        if (visual.materialBaseCorpo == null || visual.materialBasePontos == null)
        {
            Debug.LogError("[DADO3D] Materiais base nao configurados. Execute a opcao 4.");
            return;
        }
        string caminhoC = AssetDatabase.GetAssetPath(visual.materialBaseCorpo);
        string caminhoP = AssetDatabase.GetAssetPath(visual.materialBasePontos);
        if (string.IsNullOrEmpty(caminhoC) || string.IsNullOrEmpty(caminhoP) ||
            visual.materialBaseCorpo.shader == null || visual.materialBasePontos.shader == null)
        {
            Debug.LogError("[DADO3D] Referencias a materiais de projeto/shaders invalidas.");
            return;
        }
        Debug.Log("[DADO3D] OK: materiais persistentes referenciados na cena. " +
                  "Corpo=" + caminhoC + " (" + visual.materialBaseCorpo.shader.name + ")" +
                  "; Pontos=" + caminhoP + " (" + visual.materialBasePontos.shader.name + ")" +
                  ". Salve a cena antes do build.");
    }

    private static Material CriarOuAtualizarMaterial(string caminho, Shader shader, Color cor)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(caminho);
        if (material == null)
        {
            material = new Material(shader);
            material.name = System.IO.Path.GetFileNameWithoutExtension(caminho);
            AssetDatabase.CreateAsset(material, caminho);
        }
        else
        {
            material.shader = shader;
        }
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", cor);
        else if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", cor);
        EditorUtility.SetDirty(material);
        return material;
    }
}
#endif
