using UnityEngine;
using UnityEngine.SceneManagement;

public class TESTEDEFASES : MonoBehaviour
{
    void Awake()
    {
        if (!SceneManager.GetSceneByName("Base").isLoaded)
        {
            SceneManager.LoadScene("Base", LoadSceneMode.Additive);
        }
    }
}