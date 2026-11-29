using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMenuManager : MonoBehaviour
{
    [SerializeField] private Button loadGameButton;

    private void Start()
    {
        if (!GameManager.Instance.LoadGameFile())
        {
            loadGameButton.gameObject.SetActive(false);
        }
    }

    public void StartNewGame()
    {
        SceneManager.LoadScene("Map");
    }
    public void LoadGame()
    {
        if (!GameManager.Instance || !GameManager.Instance.HasSavedGame) return;
        GameManager.Instance.LoadGame();
        SceneManager.LoadScene("Map");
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
