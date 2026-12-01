
using UnityEngine;

public class MusicaAmbiental : MonoBehaviour
{
    private static MusicaAmbiental instancia;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }
}
