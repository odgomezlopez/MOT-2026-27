using UnityEngine;

public class OnTriggerEnterWin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlataformGameManager.Instance.WinGame();
        }
    }
}
