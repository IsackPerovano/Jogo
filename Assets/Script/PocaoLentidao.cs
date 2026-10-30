
using UnityEngine;

public class PocaoLentidao : MonoBehaviour
{
    public AudioClip somColeta;

    private void OnTriggerEnter(Collider outro)
    {
        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador == null)
            return;

        // Diminui a velocidade do personagem
        jogador.DiminuirVelocidade();

        // Diminui a velocidade da musica
        if (MusicaJogo.Instancia != null)
        {
            MusicaJogo.Instancia.DesacelerarMusica();
        }

        // Reproduz o som da pocao
        if (somColeta != null)
        {
            AudioSource.PlayClipAtPoint(
                somColeta,
                transform.position,
                1f
            );
        }

        Destroy(gameObject);
    }
}
