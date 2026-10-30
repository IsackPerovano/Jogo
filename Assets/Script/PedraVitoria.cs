
using UnityEngine;

public class PedraVitoria : MonoBehaviour
{
    public int cristaisNecessarios = 3;
    public GameObject painelVitoria;
    public Cronometro cronometro;

    private bool venceu = false;

    private void OnTriggerEnter(Collider outro)
    {
        if (venceu) return;

        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador == null) return;

        GerenciadorCristais gerenciador =
            FindFirstObjectByType<GerenciadorCristais>();

        if (gerenciador == null) return;

        if (gerenciador.ObterQuantidadeCristais() < cristaisNecessarios)
        {
            Debug.Log("Colete os 3 cristais para vencer!");
            return;
        }

        venceu = true;

        if (cronometro != null)
            cronometro.PararCronometro();

        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Jogo concluido! Vitoria!");
    }
}
