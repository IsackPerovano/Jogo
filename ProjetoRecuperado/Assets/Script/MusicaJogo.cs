using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class MusicaJogo : MonoBehaviour
{
    public static MusicaJogo Instancia;

    [Header("Músicas das fases")]
    public AudioClip musicaFase1;
    public AudioClip musicaFase2;
    public AudioClip musicaFase3;

    private AudioSource musica;
    private Coroutine efeitoAtual;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        musica = GetComponent<AudioSource>();
        musica.loop = true;
        musica.pitch = 1f;

        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void Start()
    {
        TrocarMusica(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instancia == this)
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
            Instancia = null;
        }
    }

    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        TrocarMusica(cena.name);
    }

    private void TrocarMusica(string nomeCena)
    {
        AudioClip novaMusica = null;

        switch (nomeCena)
        {
            case "Fase1":
                novaMusica = musicaFase1;
                break;

            case "Fase2":
                novaMusica = musicaFase2;
                break;

            case "Fase3":
                novaMusica = musicaFase3;
                break;

            default:
                PararMusica();
                return;
        }

        if (novaMusica == null)
        {
            Debug.LogWarning("Música não configurada para " + nomeCena);
            PararMusica();
            return;
        }

        if (efeitoAtual != null)
        {
            StopCoroutine(efeitoAtual);
            efeitoAtual = null;
        }

        musica.pitch = 1f;

        if (musica.clip != novaMusica)
        {
            musica.Stop();
            musica.clip = novaMusica;
        }

        IniciarMusica();
    }

    public void IniciarMusica()
    {
        if (efeitoAtual != null)
        {
            StopCoroutine(efeitoAtual);
            efeitoAtual = null;
        }

        musica.pitch = 1f;

        if (!musica.isPlaying && musica.clip != null)
        {
            musica.Play();
        }
    }

    public void PararMusica()
    {
        if (efeitoAtual != null)
        {
            StopCoroutine(efeitoAtual);
            efeitoAtual = null;
        }

        musica.Stop();
        musica.pitch = 1f;
    }

    public void AcelerarMusica()
    {
        AlterarVelocidadeMusica(1.5f);
    }

    public void DesacelerarMusica()
    {
        AlterarVelocidadeMusica(0.5f);
    }

    private void AlterarVelocidadeMusica(float multiplicador)
    {
        if (efeitoAtual != null)
        {
            StopCoroutine(efeitoAtual);
        }

        efeitoAtual = StartCoroutine(
            EfeitoVelocidade(multiplicador)
        );
    }

    private IEnumerator EfeitoVelocidade(float multiplicador)
    {
        musica.pitch = multiplicador;

        yield return new WaitForSeconds(5f);

        musica.pitch = 1f;
        efeitoAtual = null;
    }
}