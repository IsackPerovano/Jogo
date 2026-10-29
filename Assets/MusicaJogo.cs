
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

    public void AcelerarMusica()
    {
        if (efeitoAtual != null)
            StopCoroutine(efeitoAtual);

        efeitoAtual = StartCoroutine(EfeitoVelocidade());
    }

    private IEnumerator EfeitoVelocidade()
    {
        musica.pitch = 1.5f;

        yield return new WaitForSeconds(5f);

        musica.pitch = 1f;
        efeitoAtual = null;
    }
}
