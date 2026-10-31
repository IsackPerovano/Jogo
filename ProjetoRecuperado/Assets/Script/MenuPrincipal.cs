
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject painelMenu;
    public GameObject painelInstrucoes;

    void Start()
    {
        Time.timeScale = 1f;

        painelMenu.SetActive(true);
        painelInstrucoes.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void IniciarJogo()
    {
         Time.timeScale = 1f;

    if (MusicaJogo.Instancia != null)
    {
        MusicaJogo.Instancia.IniciarMusica();
    }

    SceneManager.LoadScene("Fase1");
    }

    public void AbrirInstrucoes()
    {
        painelMenu.SetActive(false);
        painelInstrucoes.SetActive(true);
    }

    public void VoltarMenu()
    {
        painelInstrucoes.SetActive(false);
        painelMenu.SetActive(true);
    }

    public void SairJogo()
    {
        Debug.Log("Saindo do jogo");
        Application.Quit();
    }
}
