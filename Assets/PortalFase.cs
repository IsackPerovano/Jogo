
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalFase : MonoBehaviour
{
    public int cristaisNecessarios = 5;
    public string nomeProximaFase = "Fase2";

    private void OnTriggerEnter(Collider outro)
    {
        MovimentoJogador jogador =
            outro.GetComponentInParent<MovimentoJogador>();

        if (jogador == null)
            return;

        GerenciadorCristais cristais =
            FindFirstObjectByType<GerenciadorCristais>();

        if (cristais == null)
            return;

        if (cristais.ObterQuantidadeCristais()
            >= cristaisNecessarios)
        {
            Debug.Log("Fase concluida!");

            if (Application.CanStreamedLevelBeLoaded(nomeProximaFase))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(nomeProximaFase);
            }
            else
            {
                Debug.Log(
                    "Proxima fase ainda nao foi criada!"
                );
            }
        }
        else
        {
            Debug.Log("Colete mais cristais!");
        }
    }
}
