
using UnityEngine;

public class PedraVitoria : MonoBehaviour
{
    public int cristaisNecessarios = 3;
    public GameObject painelVitoria;
    public Cronometro cronometro;

    [Header("Audio")]
    public AudioClip somVitoria;

    private bool venceu = false;

    private void OnTriggerEnter(Collider outro)
    {
        if (venceu)
            return;

        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador == null)
            return;

        GerenciadorCristais gerenciador =
            FindFirstObjectByType<GerenciadorCristais>();

        if (gerenciador == null)
            return;

        if (gerenciador.ObterQuantidadeCristais() < cristaisNecessarios)
        {
            Debug.Log("Colete os 3 cristais para vencer!");
            return;
        }

        venceu = true;

        // Para o cronometro
        if (cronometro != null)
            cronometro.PararCronometro();

        // Para a musica de fundo
        if (MusicaJogo.Instancia != null)
        {
            AudioSource musica =
                MusicaJogo.Instancia.GetComponent<AudioSource>();

            if (musica != null)
                musica.Stop();
        }

        // Reproduz o som de vitoria
        if (somVitoria != null)
        {
            GameObject objetoSom =
                new GameObject("SomVitoria");

            AudioSource audio =
                objetoSom.AddComponent<AudioSource>();

            audio.clip = somVitoria;
            audio.spatialBlend = 0f;
            audio.ignoreListenerPause = true;
            audio.Play();

            Destroy(objetoSom, somVitoria.length + 1f);
        }

        // Mostra o painel de vitoria
        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        // Pausa o jogo
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Jogo concluido! Vitoria!");
    }
}
