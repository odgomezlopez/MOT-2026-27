using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSelectOnEnable : MonoBehaviour
{
    Button boton;

    [SerializeField, Range(0f, 1f)]float timer = 0.1f; // Tiempo de espera antes de seleccionar el botón

    private void OnEnable()
    {
        boton = GetComponent<Button>();
        StartCoroutine(SelectButton());
    }

    private IEnumerator SelectButton()
    {
        yield return new WaitForSeconds(timer);
        boton.Select();
    }
}
