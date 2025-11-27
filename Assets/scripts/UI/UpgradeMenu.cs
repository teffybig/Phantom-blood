using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenu : MonoBehaviour
{
    public GameObject upgradePanelUI;

    public void HandleLevelUp(int newLevel)
    {
        PauseGame();

        upgradePanelUI.SetActive(true);
    }

    public void SelectUpgrade(string upgradeName)
    {
        upgradePanelUI.SetActive(false);

        ResumeGame();
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
    }
}