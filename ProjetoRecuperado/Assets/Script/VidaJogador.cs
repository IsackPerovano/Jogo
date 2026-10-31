
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class VidaJogador : MonoBehaviour
{
    public int vidaMaxima = 3;
    public float tempoInvulnerabilidade = 1.5f;
    public GameObject hudJogo;

    [Header("Interface")]
    public TMP_Text textoVida;
    public GameObject painelGameOver;

    [Header("Coracoes da HUD")]
    public Image[] coracoes;

    [Header("Audio")]
    public AudioClip somGameOver;

    private int vidaAtual;
    private float proximoDanoPermitido;
    private bool morreu = false;

    void Start()
    {
        Time.timeScale = 1f;

        vidaAtual = vidaMaxima;
        AtualizarInterface();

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

        AtualizarInterface();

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

        AtualizarInterface();
    }

    void AtualizarInterface()
    {
    
        // Mostra apenas os coracoes correspondentes a vida
        if (coracoes != null)
        {
            for (int i = 0; i < coracoes.Length; i++)
            {
                if (coracoes[i] != null)
                    coracoes[i].enabled = i < vidaAtual;
            }
        }
    }

    public void GameOver()
    {
        if (hudJogo != null)
        hudJogo.SetActive(false);

        if (morreu)
            return;

        morreu = true;

        // Para a musica de fundo
        if (MusicaJogo.Instancia != null)
        {
            AudioSource musica =
                MusicaJogo.Instancia.GetComponent<AudioSource>();

            if (musica != null)
                musica.Stop();
        }

        // Reproduz o som de Game Over
        if (somGameOver != null)
        {
            GameObject objetoSom =
                new GameObject("SomGameOver");

            AudioSource audio =
                objetoSom.AddComponent<AudioSource>();

            audio.clip = somGameOver;
            audio.spatialBlend = 0f;
            audio.ignoreListenerPause = true;
            audio.Play();
        }

        if (painelGameOver != null)
            painelGameOver.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;

        if (MusicaJogo.Instancia != null)
        {
            AudioSource musica =
                MusicaJogo.Instancia.GetComponent<AudioSource>();

            if (musica != null)
            {
                musica.pitch = 1f;
                musica.Play();
            }
        }

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
