using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIgameElements : MonoBehaviour
{

    public GameObject bleedUI;
    public TMP_Text bleedText;
    private Coroutine bleedCoroutine;

    public GameObject slowUI;
    public TMP_Text slowText;
    private Coroutine slowCoroutine;

    public TMP_Text gameTimerText;
    private float playTime = 0f;

    private void Start()
    {
        StartCoroutine(UpdateGameTimer());
    }

    private IEnumerator UpdateGameTimer()
    {
        while (true)
        {
            playTime += Time.deltaTime;

            int minutes = Mathf.FloorToInt(playTime / 60f);
            int seconds = Mathf.FloorToInt(playTime % 60f);

            string timeString = string.Format("{0:D2}:{1:D2}", minutes, seconds);

            if (gameTimerText != null)
            {
                gameTimerText.text = timeString;
            }

            yield return null;
        }
    }

    public void ShowBleedUI(float duration)
    {
        if (bleedCoroutine != null)
            StopCoroutine(bleedCoroutine);

        bleedCoroutine = StartCoroutine(BleedUIDuration(duration));
    }

    private IEnumerator BleedUIDuration(float duration)
    {
        bleedUI.SetActive(true);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            bleedText.text = (duration - elapsed).ToString("F1");
            elapsed += Time.deltaTime;
            yield return null;
        }

        bleedUI.SetActive(false);
    }

    public void ShowSlowUI(float duration)
    {
        if (slowCoroutine != null)
            StopCoroutine(slowCoroutine);

        slowCoroutine = StartCoroutine(SlowUIDuration(duration));
    }

    private IEnumerator SlowUIDuration(float duration)
    {
        slowUI.SetActive(true);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            slowText.text = (duration - elapsed).ToString("F1");
            elapsed += Time.deltaTime;
            yield return null;
        }

        slowUI.SetActive(false);
        slowCoroutine = null;
    }
}