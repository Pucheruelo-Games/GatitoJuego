using System;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMenuManager : MonoBehaviour
{
    [SerializeField] private Button loadGameButton;
    [SerializeField] private TMP_Text highRoundText;

    private void Start()
    {
        highRoundText.text = "";
        loadGameButton.gameObject.SetActive(false);
        
        if (GameManager.Instance.LoadGameFile() && GameManager.Instance.HasSavedGame)
        {
            loadGameButton.gameObject.SetActive(true);
            
            if (GameManager.Instance.HighRound > 0)
                highRoundText.text = "HI " + GameManager.Instance.HighRound;
        }
    }

    public void StartNewGame()
    {
        GameManager.Instance.NewGame();
    }
    public void LoadGame()
    {
        GameManager.Instance.LoadGame();
    }
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
         Application.Quit();
#endif
    }
}
