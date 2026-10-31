
using UnityEngine;

public class AnimacaoPernas : MonoBehaviour
{
    public Transform pivoPernaDireita;
    public Transform pivoPernaEsquerda;

    public float velocidadeAnimacao = 10f;
    public float anguloMaximo = 25f;

    private Quaternion rotacaoDireitaInicial;
    private Quaternion rotacaoEsquerdaInicial;

    private Vector3 posicaoAnterior;
    private float tempoAnimacao;

    void Start()
    {
        rotacaoDireitaInicial = pivoPernaDireita.localRotation;
        rotacaoEsquerdaInicial = pivoPernaEsquerda.localRotation;

        posicaoAnterior = transform.position;
    }

    void Update()
    {
        Vector3 movimento = transform.position - posicaoAnterior;
        movimento.y = 0f;

        bool andando = movimento.sqrMagnitude > 0.000001f;

        if (andando)
        {
            tempoAnimacao += Time.deltaTime * velocidadeAnimacao;

            float angulo = Mathf.Sin(tempoAnimacao) * anguloMaximo;

            pivoPernaDireita.localRotation =
                rotacaoDireitaInicial *
                Quaternion.Euler(angulo, 0f, 0f);

            pivoPernaEsquerda.localRotation =
                rotacaoEsquerdaInicial *
                Quaternion.Euler(-angulo, 0f, 0f);
        }
        else
        {
            pivoPernaDireita.localRotation = Quaternion.Slerp(
                pivoPernaDireita.localRotation,
                rotacaoDireitaInicial,
                Time.deltaTime * 10f
            );

            pivoPernaEsquerda.localRotation = Quaternion.Slerp(
                pivoPernaEsquerda.localRotation,
                rotacaoEsquerdaInicial,
                Time.deltaTime * 10f
            );
        }

        posicaoAnterior = transform.position;
    }
}
