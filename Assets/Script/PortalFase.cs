
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalFase : MonoBehaviour
{
    public int cristaisNecessarios = 5;
    public string nomeProximaFase = "Fase2";

    [Header("Audio")]
    public AudioClip somPassagem;

    public float tempoEspera = 1f;

    private bool passandoDeFase = false;

    private void OnTriggerEnter(Collider outro)
    {
        if (passandoDeFase)
            return;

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
            if (Application.CanStreamedLevelBeLoaded(nomeProximaFase))
            {
                passandoDeFase = true;

                Debug.Log("Fase concluida!");

                StartCoroutine(PassarDeFase());
            }
            else
            {
                Debug.LogWarning(
                    "Proxima fase nao encontrada!"
                );
            }
        }
        else
        {
            Debug.Log("Colete mais cristais!");
        }
    }

    private IEnumerator PassarDeFase()
    {
        // Reproduz o som de passagem
        if (somPassagem != null)
        {
            GameObject objetoSom =
                new GameObject("SomPassagem");

            AudioSource audio =
                objetoSom.AddComponent<AudioSource>();

            audio.clip = somPassagem;
            audio.spatialBlend = 0f;
            audio.Play();

            Destroy(objetoSom, somPassagem.length + 1f);
        }

        // Aguarda antes de trocar de fase
        yield return new WaitForSeconds(tempoEspera);

        Time.timeScale = 1f;

        SceneManager.LoadScene(nomeProximaFase);
    }
}
