
using UnityEngine;

public class CoracaoColetavel : MonoBehaviour
{
    public AudioClip somColeta;

    private void OnTriggerEnter(Collider outro)
    {
        VidaJogador jogador =
            outro.GetComponentInParent<VidaJogador>();

        if (jogador != null)
        {
            jogador.RecuperarVida(1);

            Destroy(gameObject);
        }

        if (somColeta != null)
        {
            AudioSource.PlayClipAtPoint(
            somColeta,
            transform.position,
            1f
        );
}
    }
}
