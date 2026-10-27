
using UnityEngine;

public class ArmadilhaEspinhos : MonoBehaviour
{
    private void OnTriggerEnter(Collider outro)
    {
        VidaJogador jogador =
            outro.GetComponentInParent<VidaJogador>();

        if (jogador != null)
        {
            jogador.ReceberDano(1);
        }
    }
}
