
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class VidaJogador : MonoBehaviour
{
    public int vidaMaxima = 3;
    public float tempoInvulnerabilidade = 1.5f;

    [Header("Interface")]
    public TMP_Text textoVida;
    public GameObject painelGameOver;

    private int vidaAtual;
    private float proximoDanoPermitido;
    private bool morreu = false;

    void Start()
    {
        Time.timeScale = 1f;
        vidaAtual = vidaMaxima;
        AtualizarTexto();

        if (painelGameOver != null)
            painelGameOver.SetActive(false);
    }

    public void ReceberDano(int quantidade)
    {
        if (morreu || Time.time < proximoDanoPermitido)
            return;

        vidaAtual = Mathf.Max(0, vidaAtual - quantidade);

        proximoDanoPermitido =
            Time.time + tempoInvulnerabilidade;

        AtualizarTexto();

        if (vidaAtual <= 0)
            GameOver();
    }

    public void RecuperarVida(int quantidade)
    {
        if (morreu || vidaAtual >= vidaMaxima)
            return;

        vidaAtual = Mathf.Min(
            vidaMaxima,
            vidaAtual + quantidade
        );

        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        if (textoVida != null)
            textoVida.text = "Vida: " + vidaAtual + "/" + vidaMaxima;
    }

    public void GameOver()
    {
        morreu = true;

        if (painelGameOver != null)
            painelGameOver.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
