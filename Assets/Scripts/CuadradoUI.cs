using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CuadradoUI : MonoBehaviour
{

    public TMP_InputField Input_num1;
    public TextMeshProUGUI Txt_resultado;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ShowNumSquare() 
    {
        int num1 = int.Parse(Input_num1.text);
        Txt_resultado.text = (num1 * num1).ToString();
    }
}
