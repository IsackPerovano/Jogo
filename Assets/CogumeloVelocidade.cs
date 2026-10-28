
using UnityEngine;

public class CogumeloVelocidade : MonoBehaviour
{
    private void OnTriggerEnter(Collider outro)
    {
        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador != null)
        {
            jogador.AumentarVelocidade();

            Debug.Log("Cogumelo coletado!");

            Destroy(gameObject);
        }
    }
}
