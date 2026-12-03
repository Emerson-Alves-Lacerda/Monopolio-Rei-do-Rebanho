#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>ETAPA 19: configura somente a parte visual do dado na cena aberta.</summary>
public static class ConfigurarDado3D19Editor
{
    [MenuItem("Ferramentas/Dado 3D/1 - Instalar na cena aberta (Etapa 19)")]
    public static void Instalar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Saia do Play Mode antes de instalar o dado 3D.");
            return;
        }

        DadoController controlador = Object.FindObjectOfType<DadoController>();
        if (controlador == null)
        {
            Debug.LogError("ETAPA 19: DadoController nao encontrado na cena aberta. Abra a cena Jogo.");
            return;
        }
        Image imagemAntiga = controlador.imagemDado;
        if (imagemAntiga == null)
        {
            Debug.LogError("ETAPA 19: o campo Imagem Dado do DadoController esta vazio. " +
                "Conecte a imagem original do dado antes de usar a ferramenta.");
            return;
        }
        Dado3DVisual visual = imagemAntiga.GetComponent<Dado3DVisual>();
        if (visual == null)
        {
            visual = Undo.AddComponent<Dado3DVisual>(imagemAntiga.gameObject);
        }
        Undo.RecordObject(visual, "Configurar imagem do dado 3D");
        visual.imagem2D = imagemAntiga;
        visual.tamanhoNaTela = 100f;
        visual.resolucao = 256;
        visual.ocultarImagemAntiga = true;
        EditorUtility.SetDirty(visual);

        Undo.RecordObject(controlador, "Ligar dado 3D ao DadoController");
        controlador.dado3DVisual = visual;
        EditorUtility.SetDirty(controlador);
        EditorSceneManager.MarkSceneDirty(controlador.gameObject.scene);
        Selection.activeGameObject = imagemAntiga.gameObject;
        Debug.Log("ETAPA 19: dado 3D instalado no objeto '" + imagemAntiga.name +
                  "'. Salve a cena com Ctrl+S e clique em Play.");
    }

    [MenuItem("Ferramentas/Dado 3D/2 - Verificar instalacao (Etapa 19)")]
    public static void Verificar()
    {
        DadoController controlador = Object.FindObjectOfType<DadoController>();
        if (controlador == null)
        {
            Debug.LogError("ETAPA 19: DadoController nao encontrado na cena.");
            return;
        }
        if (controlador.dado3DVisual == null || controlador.imagemDado == null)
        {
            Debug.LogError("ETAPA 19: falta conectar Dado 3D Visual ou Imagem Dado no DadoController.");
            return;
        }
        if (controlador.dado3DVisual.imagem2D != controlador.imagemDado)
        {
            Debug.LogError("ETAPA 19: Dado 3D Visual usa uma imagem diferente da Imagem Dado do controller.");
            return;
        }
        Debug.Log("ETAPA 19: referencias do dado 3D corretas. " +
                  "O modelo sera criado automaticamente somente ao entrar em Play.");
    }

    [MenuItem("Ferramentas/Dado 3D/3 - Voltar ao dado 2D (Etapa 19)")]
    public static void VoltarAo2D()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Saia do Play Mode antes de restaurar o dado 2D.");
            return;
        }
        DadoController controlador = Object.FindObjectOfType<DadoController>();
        if (controlador == null) return;
        Dado3DVisual visual = controlador.dado3DVisual;
        Undo.RecordObject(controlador, "Desconectar dado 3D");
        controlador.dado3DVisual = null;
        EditorUtility.SetDirty(controlador);
        if (visual != null)
            Undo.DestroyObjectImmediate(visual);
        EditorSceneManager.MarkSceneDirty(controlador.gameObject.scene);
        Debug.Log("ETAPA 19: visual 3D desconectado; o dado 2D antigo continua funcional.");
    }
}
#endif
