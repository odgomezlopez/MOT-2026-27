using TMPro;
using UnityEngine;

public class TimeRecordUI : MonoBehaviour
{


    [SerializeField] private TextMeshProUGUI recordText;

    private void OnEnable()
    {
        recordText = GetComponent<TextMeshProUGUI>();


        float recordTime = TimeManager.Instance.GetRecord();
        float currentTime = TimeManager.Instance.timeLeft;

        if(currentTime >= recordTime)
        {
            recordText.text = $"<b>¡Nuevo record!</b> Has acabado el juego en {currentTime:0.00} segundos.";
        }
        else
        {
            recordText.text = $"Has acabado el juego en {currentTime:0.00} segundos.\n" +
                $"El record es de {recordTime:0.00} segundos.";
        }
    }

    //Has acado el juego en X segundos. 
    //El record es de X segundos.
}
