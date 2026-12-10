using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class UI : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    public float timer;
    public float MaxTime;
    public float score;
    public TMP_Text scoretext;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = MaxTime;
    }

    // Update is called once per frame
    void Update()
    {
        scoretext.text = score.ToString();
        timer = Mathf.Max(0f, timer - Time.deltaTime);
        timerText.SetText("{0}s", Mathf.CeilToInt(timer));
        if (timer <=0)
        {
            GameData.FinalScore = score;
            SceneManager.LoadScene(2);
        }
    }
}
