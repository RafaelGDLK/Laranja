using UnityEngine;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public GameObject painelPause;
    private bool jogoEstaPausado;

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)   // QUANDO
        {
            AlternarPause();
        }
    }

    public void AlternarPause()                               // O QUE
    {
        if (jogoEstaPausado)
        {
            jogoEstaPausado = false;
            Time.timeScale = 1;
        }
        else
        {
            jogoEstaPausado = true;
            Time.timeScale = 0;
        }
        painelPause.SetActive(jogoEstaPausado);
    }
}