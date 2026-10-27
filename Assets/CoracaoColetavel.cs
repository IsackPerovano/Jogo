
using UnityEngine;

public class CoracaoColetavel : MonoBehaviour
{
    private void OnTriggerEnter(Collider outro)
    {
        VidaJogador jogador =
            outro.GetComponentInParent<VidaJogador>();

        if (jogador != null)
        {
            jogador.RecuperarVida(1);

            Destroy(gameObject);
        }
    }
}
