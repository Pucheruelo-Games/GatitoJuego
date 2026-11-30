using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private Color defaultColorPrimary;
        [SerializeField] private Color defaultColorSecondary;
        [SerializeField] private Color defeatColorPrimary;
        [SerializeField] private Color defeatColorSecondary;
        [SerializeField] private Color victoryColorPrimary;
        [SerializeField] private Color victoryColorSecondary;
        [SerializeField] private TMP_Text menuTitle;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button returnButton;
        [SerializeField] private Animator animator;
        [SerializeField] private Image background;

        private void Start()
        {
            GameManager.Instance.OnHealthChange += OnHealthChange;
        }

        private void OnDestroy()
        {
            GameManager.Instance.OnHealthChange -= OnHealthChange;
        }

        private void OnHealthChange(int health)
        {
            if (health <= 0)
            {
                RoundEndDefeat();
            }
        }

        public void Pause()
        {
            resumeButton.gameObject.SetActive(true);
            returnButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
            background.color = defaultColorSecondary;
            menuTitle.color = defaultColorPrimary;
            menuTitle.text = "PAUSED";
            if (animator) animator.SetTrigger("Pause");
        }

        public void RoundEndVictory()
        {
            resumeButton.gameObject.SetActive(false);
            returnButton.gameObject.SetActive(false);
            nextButton.gameObject.SetActive(true);
            background.color = victoryColorSecondary;
            menuTitle.color = victoryColorPrimary;
            menuTitle.text = "VICTORY";
            if (animator) animator.SetTrigger("Pause");
        }
        
        public void RoundEndDefeat()
        {
            resumeButton.gameObject.SetActive(false);
            returnButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
            background.color = defeatColorSecondary;
            menuTitle.color = defeatColorPrimary;
            menuTitle.text = "DEFEAT";
            if (animator) animator.SetTrigger("Pause");
        }
        
        public void PauseGame() => GameManager.Instance.Pause();

        public void Resume()
        {
            GameManager.Instance.Resume();
            if (animator) animator.SetTrigger("Resume");
        }

        public void RoundEnd()
        {
            GameManager.Instance.RoundEnd();
        }
        
        public void Return() => GameManager.Instance.Return();
    }
}