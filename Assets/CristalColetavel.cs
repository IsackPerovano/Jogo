
using UnityEngine;

public class CristalColetavel : MonoBehaviour
{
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

            coletado = true;
            gerenciador.AdicionarCristal();

            Debug.Log("Cristal coletado!");
            Destroy(gameObject);
        }
    }
}
