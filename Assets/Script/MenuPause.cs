
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPause : MonoBehaviour
{
    public GameObject painelPause;

    private bool pausado = false;

    void Start()
    {
        pausado = false;
        Time.timeScale = 1f;
        painelPause.SetActive(false);
    }

   void Update()
{
    if (Keyboard.current != null &&
        Keyboard.current.escapeKey.wasPressedThisFrame)
    {
        Debug.Log("ESC DETECTADO NA FASE!");

        if (pausado)
        {
            Continuar();
        }
        else
        {
            Pausar();
        }
    }
}

    public void Pausar()
    {
        pausado = true;
        painelPause.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continuar()
    {
        pausado = false;
        painelPause.SetActive(false);
        Time.timeScale = 1f;
    }
}
