
using UnityEngine;

public class CogumeloVelocidade : MonoBehaviour
{
    private void OnTriggerEnter(Collider outro)
    {
        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador == null)
            return;

        // Acelera o jogador
        jogador.AumentarVelocidade();

        // Acelera a música
        if (MusicaJogo.Instancia != null)
        {
            MusicaJogo.Instancia.AcelerarMusica();
        }

        // Remove o cogumelo coletado
        Destroy(gameObject);
    }
}
