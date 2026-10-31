
using UnityEngine;

public class CristalColetavel : MonoBehaviour
{
    public AudioClip somColeta;

    private bool coletado = false;

    private void OnTriggerEnter(Collider outro)
    {
        if (coletado)
            return;

        if (outro.GetComponentInParent<MovimentoJogador>() != null)
        {
            GerenciadorCristais gerenciador =
                FindFirstObjectByType<GerenciadorCristais>();

            if (gerenciador == null)
            {
                Debug.LogWarning(
                    "GerenciadorCristais nao encontrado!"
                );
                return;
            }

            if (somColeta != null)
            {
                AudioSource.PlayClipAtPoint(
                    somColeta,
                    transform.position,
                    1f
                );
            }

            coletado = true;
            gerenciador.AdicionarCristal();

            Debug.Log("Cristal coletado!");
            Destroy(gameObject);
        }
    }
}
