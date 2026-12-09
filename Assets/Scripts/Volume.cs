using UnityEngine;

public class Volume : MonoBehaviour
{
    public void MudarVolume(float valor)
    {
        AudioListener.volume = valor;
        Debug.Log("Volume: " + valor);
    }
}
