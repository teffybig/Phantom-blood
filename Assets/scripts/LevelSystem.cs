using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelSystem : MonoBehaviour
{

    public int currentLevel = 1;
    public float currentXP = 0f;
    public float requiredXP = 5f;

    public TMP_Text levelText;

    public Slider xpSlider;

    public Transform playerTransform;

    public UpgradeMenu upgradeMenu;

    public delegate void LevelUpAction(int newLevel);
    public event LevelUpAction OnLevelUp;

    private void Awake()
    {
        playerTransform = transform;
    }

    private void Start()
    {
        UpdateUI();

        if (upgradeMenu != null)
        {
            OnLevelUp += upgradeMenu.HandleLevelUp;
        }
    }

    private float CalculateRequiredXP(int targetLevel)
    {
        int sourceLevel = targetLevel - 1;
        float baseXP = 5f;

        if (sourceLevel == 1)
        {
            return baseXP;
        }
        else if (sourceLevel >= 2 && sourceLevel <= 20)
        {
            return baseXP + (sourceLevel - 1) * 10f;
        }
        else if (sourceLevel >= 21 && sourceLevel <= 40)
        {
            float xpAtLevel20 = 185f;
            return xpAtLevel20 + (sourceLevel - 20) * 13f;
        }
        else
        {
            float xpAtLevel40 = 445f; 
            return xpAtLevel40 + (sourceLevel - 40) * 16f;
        }
    }

    public void AddXP(float xpAmount)
    {
        currentXP += xpAmount;

        while (currentXP >= requiredXP)
        {
            currentXP -= requiredXP;
            currentLevel++;

            requiredXP = CalculateRequiredXP(currentLevel + 1);

            OnLevelUp?.Invoke(currentLevel);

            Debug.Log($"Level Up! Nieuw Niveau: {currentLevel}.");
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (levelText != null)
        {
            levelText.text = $"Lvl: {currentLevel}";
        }

        if (xpSlider != null)
        {
            xpSlider.maxValue = requiredXP;

            xpSlider.value = currentXP;
        }
    }

    private void OnDestroy()
    {
        if (upgradeMenu != null)
        {
            OnLevelUp -= upgradeMenu.HandleLevelUp;
        }
    }
}