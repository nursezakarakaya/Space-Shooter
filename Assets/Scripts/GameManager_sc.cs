using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager_sc : MonoBehaviour
{
    bool isGameOver = false;
    [SerializeField] InputActionReference restartAction;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
            
    }

    public void onRestart()
    {
        //Eğer oyun bitmişse ve R tuşuna basılmışsa oyunu tekrar başlat.
        //game sahnesini load et
        if (isGameOver) SceneManager.LoadScene("Game");
        
    }

    public void GameOver()
    {
        isGameOver = true;
    }
}