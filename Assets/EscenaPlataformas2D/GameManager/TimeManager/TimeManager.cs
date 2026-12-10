using DesignPatterns.Singleton;
using UnityEngine;

public class TimeManager : Singleton<TimeManager>
{
    //Variables de control
    [SerializeField, Range(0f, 300f)] float startTime = 120f;
    [SerializeField] public float timeLeft;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeLeft = startTime;
    }

    // Update is called once per frame
    void Update()
    {
        //Si hemos llegado a 0, no hacemos nada
        if (timeLeft <= 0) return;

        //Restamos el tiempo transcurrido desde el último frame
        timeLeft -= Time.deltaTime;

        //Si hemos llegado a 0, llamamos al GameOver
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            PlataformGameManager.Instance.GameOver();
        }
    }

    public void AddTime(float timeToAdd)
    {
        timeLeft += timeToAdd;

        //TODO Efecto visual o de sonido al añadir tiempo
        //OnTimeAdded.Invoke();
    }

    public void SaveRecord()
    {
        float currentRecord = GetRecord();
        if (timeLeft > currentRecord)
        {
            PlayerPrefs.SetFloat("RecordTime", timeLeft);
            PlayerPrefs.Save();
        }
    }

    public float GetRecord()
    {
        return PlayerPrefs.GetFloat("RecordTime", 0f);
    }
}
