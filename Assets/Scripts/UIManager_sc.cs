using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class UIManager_sc : MonoBehaviour
{
    GameManager_sc gameManager_sc;
    [SerializeField] TMP_Text scoreText; //skor texti buraya sürükleyeceğiz inspectorda
    [SerializeField] TMP_Text gameOverText;
    [SerializeField] TMP_Text restartText;
    [SerializeField] Image livesImg;
    [SerializeField] Sprite[] liveSprites; //0,1,2,3
    void Start()
    {
        scoreText.text = "Score: 0";
        gameOverText.gameObject.SetActive(false);
        restartText.gameObject.SetActive(false);
        gameManager_sc = GameObject.Find("GameManager").GetComponent<GameManager_sc>();
        if (gameManager_sc == null) Debug.LogError("UIManager::Start gameManager_sc is NULL");
    }
    public void updateScoreTMP(int score)
    {
        scoreText.text = "Score: " + score.ToString();
    }

    public void updateLives(int lives)
    {
        livesImg.sprite = liveSprites[lives];
        if (lives <= 0)
        {
            gameOverSequence();
        }
    }

    void gameOverSequence()
    {
        gameManager_sc.GameOver();
        gameOverText.gameObject.SetActive(true);
        restartText.gameObject.SetActive(true);
        StartCoroutine(GameOverFlickerRoutine());
    }

    IEnumerator GameOverFlickerRoutine()
    {
        while (true)
        {
            gameOverText.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            gameOverText.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
