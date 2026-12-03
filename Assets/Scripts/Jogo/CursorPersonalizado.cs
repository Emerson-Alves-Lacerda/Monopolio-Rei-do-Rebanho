using UnityEngine;
using UnityEngine.SceneManagement;
public static class CursorPersonalizado
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Inicializar()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
        AplicarCursor();
    }

    private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        AplicarCursor();
    }

    private static void AplicarCursor()
    {
        Texture2D imagem = Resources.Load<Texture2D>("Cursor/CursorRural");

        if (imagem == null)
        {
            Debug.LogWarning("CursorPersonalizado: imagem nao encontrada em Assets/Resources/Cursor/CursorRural.png");
            return;
        }

        Cursor.SetCursor(imagem, new Vector2(3f, 2f), CursorMode.Auto);
    }
}
