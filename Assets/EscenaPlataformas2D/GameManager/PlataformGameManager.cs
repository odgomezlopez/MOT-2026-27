using DesignPatterns.Singleton;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class PlataformGameManager : Singleton<PlataformGameManager>
{
    [SerializeField]UnityEvent OnGameOver;
    [SerializeField]UnityEvent OnWin;
    [SerializeField, Range(0f,3f)]float restartDelay = 0.5f;

    private void Start()
    {
        Time.timeScale = 1f;
    }

    public void WinGame()
    {
        Time.timeScale = 0f;
        //UIManager.Instance.ShowWinPanel();
        //TimeManager.Instance.gameObject.SetActive(false);
        TimeManager.Instance.SaveRecord();
        OnWin.Invoke();
        //StartCoroutine(RestartGameWithDelay(restartDelay));
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        //UIManager.Instance.ShowGameOverPanel();
        //RestartGame();
        TimeManager.Instance.gameObject.SetActive(false);

        OnGameOver.Invoke();
        //StartCoroutine(RestartGameWithDelay(restartDelay));
    }


    public IEnumerator RestartGameWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        RestartGame();
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = false;
        }
#else
        Application.Quit();
#endif

    }
}
