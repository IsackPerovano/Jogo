
using UnityEngine;
using TMPro;

public class Cronometro : MonoBehaviour
{
    public float tempoInicial = 60f;
    public TMP_Text textoTempo;
    public VidaJogador vidaJogador;

    private float tempoRestante;
    private bool terminou = false;

    void Start()
    {
        tempoRestante = tempoInicial;
        AtualizarTexto();
    }

    void Update()
    {
        if (terminou)
            return;

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0)
        {
            tempoRestante = 0;
            terminou = true;

            if (vidaJogador != null)
                vidaJogador.GameOver();
        }

        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        if (textoTempo != null)
            textoTempo.text = "Tempo: " +
                Mathf.CeilToInt(tempoRestante);
    }

    public void PararCronometro()
    {
        terminou = true;
    }

    

    public void AdicionarTempo(float segundos)
    {
        if (terminou || segundos <= 0f)
            return;

        tempoRestante += segundos;
        AtualizarTexto();
    }


}
