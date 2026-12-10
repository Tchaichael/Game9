using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{

   // [SerializeField] private TMP_Text scoretext;

    //private void Start()
    //{
    //    scoretext.text = GameData.FinalScore.ToString();
    //}

    public TMP_Text scoreText;
    public TMP_InputField initialsInput;

    void Start()
    {
        float score = GameData.FinalScore;
        float bestScore = PlayerPrefs.GetFloat("BestScore", 0f);

        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetFloat("BestScore", bestScore);
            PlayerPrefs.Save();
        }


        scoreText.text = $"{GameData.PlayerName} and I caught {score:0} jellyfish!\nBest Score: {bestScore:0}";
    }
}
