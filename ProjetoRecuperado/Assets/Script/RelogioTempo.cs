
using UnityEngine;

public class RelogioTempo : MonoBehaviour
{
    public float segundosExtras = 3f;
    public AudioClip somColeta;

    private bool coletado = false;

    private void OnTriggerEnter(Collider outro)
    {
        if (coletado)
            return;

        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador == null)
            return;

        Cronometro cronometro =
            FindFirstObjectByType<Cronometro>();

        if (cronometro == null)
        {
            Debug.LogWarning("Cronometro nao encontrado!");
            return;
        }

        coletado = true;

        cronometro.AdicionarTempo(segundosExtras);

        if (somColeta != null)
            AudioSource.PlayClipAtPoint(
                somColeta,
                transform.position
            );

        Destroy(gameObject);
    }
}
