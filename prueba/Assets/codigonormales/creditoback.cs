using UnityEngine;
using UnityEngine.SceneManagement;

public class creditoback : MonoBehaviour
{
    // Botón: regresar al menú principal
    public void ReturnToMenu()
    {
        SceneManager.LoadScene("Menu"); // asegúrate que tu escena se llame "Menu"
    }
}
