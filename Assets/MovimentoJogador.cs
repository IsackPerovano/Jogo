
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimentoJogador : MonoBehaviour
{
    public float velocidade = 4f;
    private float velocidadeNormal;
    private Coroutine efeitoVelocidade;
    public float velocidadeRotacao = 10f;
    public float alturaPulo = 1.5f;
    public float gravidade = -9.81f;

    private CharacterController controller;
    private float velocidadeVertical;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        velocidadeNormal = velocidade;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.wKey.isPressed)
            vertical += 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical -= 1f;

        if (Keyboard.current.aKey.isPressed)
            horizontal -= 1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal += 1f;

        // Movimento relativo a camera
        Camera cameraAtual = Camera.main;

        if (cameraAtual == null)
            return;

        Vector3 frente = cameraAtual.transform.forward;
        Vector3 direita = cameraAtual.transform.right;

        frente.y = 0f;
        direita.y = 0f;

        frente.Normalize();
        direita.Normalize();

        Vector3 direcao =
            (frente * vertical + direita * horizontal)
            .normalized;

        // Girar o aventureiro
         if (direcao.sqrMagnitude > 0.01f)
             {
            Quaternion rotacaoDesejada =
                Quaternion.LookRotation(direcao);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacaoDesejada,
                velocidadeRotacao * Time.deltaTime
        );
}

        // Verificar se esta no chao
        if (controller.isGrounded)
        {
            if (velocidadeVertical < 0f)
                velocidadeVertical = -2f;

            // Pular com Espaco
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                velocidadeVertical = Mathf.Sqrt(
                    alturaPulo * -2f * gravidade
                );
            }
        }

        // Gravidade
        velocidadeVertical +=
            gravidade * Time.deltaTime;

        Vector3 movimento =
            direcao * velocidade;

        movimento.y = velocidadeVertical;

        controller.Move(
            movimento * Time.deltaTime
        );
    }

    
    public void AumentarVelocidade()
    {
        if (efeitoVelocidade != null)
            StopCoroutine(efeitoVelocidade);

        efeitoVelocidade = StartCoroutine(
            VelocidadeTemporaria()
        );
    }

    private System.Collections.IEnumerator VelocidadeTemporaria()
    {
        velocidade = velocidadeNormal * 1.5f;

        Debug.Log("Velocidade aumentada!");

        yield return new WaitForSeconds(5f);

        velocidade = velocidadeNormal;

        Debug.Log("Velocidade voltou ao normal!");

        efeitoVelocidade = null;
    }

}
