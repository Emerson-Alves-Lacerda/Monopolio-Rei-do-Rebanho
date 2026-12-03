using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalUI : MonoBehaviour
{
    [Header("Cenas")]
    public string nomeCenaConfiguracao =
        "ConfiguracaoPartida";

    public void Iniciar()
    {
        TransicaoCenas.CarregarCena(
            nomeCenaConfiguracao
        );
    }

    public void Sair()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying =
            false;
#endif
    }
}