
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReiniciarNivel : MonoBehaviour
{
    public void Reiniciar()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
