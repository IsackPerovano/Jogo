
using UnityEngine;
using TMPro;

public class GerenciadorCristais : MonoBehaviour
{
    public TMP_Text textoCristais;

    private int quantidadeCristais = 0;

    void Start()
    {
        AtualizarTexto();
    }

    public void AdicionarCristal()
    {
        quantidadeCristais++;
        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        if (textoCristais != null)
        {
            textoCristais.text =
                "Cristais: " + quantidadeCristais;
        }
    }

    public int ObterQuantidadeCristais()
    {
        return quantidadeCristais;
    }
}
