
using UnityEngine;

public class CameraSeguirJogador : MonoBehaviour
{
    public Transform jogador;

    [Header("Posicao")]
    public Vector3 deslocamento = new Vector3(0f, 9f, -7f);

    [Header("Suavizacao")]
    public float suavidade = 0.15f;

    private Vector3 velocidade;

    void LateUpdate()
    {
        if (jogador == null)
            return;

        Vector3 destino = jogador.position + deslocamento;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            destino,
            ref velocidade,
            suavidade
        );

        // Angulo fixo, sem controle pelo mouse
        transform.rotation = Quaternion.Euler(50f, 0f, 0f);
    }
}
