using UnityEngine;
using TMPro;

public class UIManager_sc : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText; //skor texti
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Score: 0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void updateScoreTMP(int score)
    {
        scoreText.text = "Score: " + score.ToString();
    }
}
