
using UnityEngine;

public class ArmadilhaEspinhos : MonoBehaviour
{
    public AudioClip somEfeito;
    public float cooldownSom = 0.5f;

    private static float proximoSomPermitido = 0f;

    // Reinicia o cooldown ao iniciar uma nova execucao
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarCooldown()
    {
        proximoSomPermitido = 0f;
    }

    private void OnTriggerEnter(Collider outro)
    {
        VidaJogador jogador =
            outro.GetComponentInParent<VidaJogador>();

        if (jogador == null)
            return;

        jogador.ReceberDano(1);

        if (somEfeito == null)
        {
            Debug.LogWarning("Som dos espinhos nao configurado!");
            return;
        }

        if (Time.time < proximoSomPermitido)
        {
            Debug.Log("Som bloqueado pelo cooldown!");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogWarning("Camera principal nao encontrada!");
            return;
        }

        AudioSource.PlayClipAtPoint(
            somEfeito,
            Camera.main.transform.position,
            1f
        );

        Debug.Log("Som dos espinhos reproduzido!");

        proximoSomPermitido = Time.time + cooldownSom;
    }
}
