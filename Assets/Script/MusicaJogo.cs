
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class MusicaJogo : MonoBehaviour
{
    public static MusicaJogo Instancia;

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
        musica.pitch = 1f;
    }

    public void IniciarMusica()
    {
        if (efeitoAtual != null)
        {
            StopCoroutine(efeitoAtual);
            efeitoAtual = null;
        }

        musica.pitch = 1f;

        if (!musica.isPlaying)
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
