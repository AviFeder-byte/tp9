using UnityEngine;
using TMPro;

public class CalculadoraUI : MonoBehaviour
{
    public TMP_InputField n1;
    public TMP_InputField n2;
    public TMP_Text resultado;

    public void Calcular()
    {
        int a = int.Parse(n1.text);
        int b = int.Parse(n2.text);

        int r = a - b;

        if (r < 0)
            resultado.text = "error";
        else
            resultado.text = r.ToString();
    }
}