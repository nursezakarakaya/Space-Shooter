using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager_sc : MonoBehaviour
{
    bool isGameOver = false;
    [SerializeField] InputActionReference restartAction;

    private void OnEnable()
    {
        if (restartAction == null || restartAction.action == null)
        {
            Debug.LogError("Restart action tanımlanmamış!");
            return;
        }
        
        restartAction.action.performed += HandleRestart;
    }

    private void OnDisable()
    {
        if (restartAction == null || restartAction.action == null) return;     
        restartAction.action.performed -= HandleRestart;
    }

    public void GameOver()
    {
        isGameOver = true;
    }

    private void HandleRestart(InputAction.CallbackContext context)
    {
        onRestart();
    }

    public void onRestart()
    {
        Debug.Log("R tuşu algılandı");

        if (isGameOver)
        {
            Debug.Log("Sahne yeniden yükleniyor.");
            SceneManager.LoadScene("Game");
        }
    }
}