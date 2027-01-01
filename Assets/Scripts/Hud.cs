using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] TMP_Text timerText;
    [SerializeField] Image timerRing;
    [SerializeField] Transform timerGroup;
    [SerializeField] Image warningGlow;
    [SerializeField] float warningTime = 10f;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color warningColor = Color.red;

    [Header("Flips")]
    [SerializeField] TMP_Text flipsText;
    [SerializeField] Transform[] flipFills;

    [Header("Score")]
    [SerializeField] TMP_Text scoreText;

    [Header("Big message (GO!, STRIKE!, TIME!)")]
    [SerializeField] TMP_Text message;

    int shownScore;
    int shownSecond;
    Coroutine scoreRoutine, messageRoutine;

    public void ResetHud(float levelTime)
    {
        StopAllCoroutines();
        gameObject.SetActive(true);

        shownScore = 0;
        scoreText.text = "0";
        scoreText.transform.localScale = Vector3.one;
        flipsText.text = "0 / " + flipFills.Length;
        foreach (Transform fill in flipFills) fill.localScale = Vector3.zero;

        timerGroup.localScale = Vector3.one;
        message.gameObject.SetActive(false);
        shownSecond = Mathf.CeilToInt(levelTime);
        SetTime(levelTime, levelTime);
    }

    public void Hide() => gameObject.SetActive(false);

    public bool SetTime(float timeLeft, float levelTime)
    {
        int second = Mathf.CeilToInt(timeLeft);
        bool warning = timeLeft <= warningTime;

        timerText.text = second.ToString();
        timerRing.fillAmount = timeLeft / levelTime;
        timerText.color = timerRing.color = warning ? warningColor : normalColor;

        float beat = timeLeft - Mathf.Floor(timeLeft);
        warningGlow.color = new Color(1f, 1f, 1f, warning && timeLeft > 0f ? 0.25f + 0.55f * beat : 0f);

        bool newSecond = second != shownSecond;
        shownSecond = second;
        if (!newSecond || !warning) return false;

        StartCoroutine(Tween.Run(0.3f, t => timerGroup.localScale = Vector3.one * (1f + 0.18f * t), Ease.Pulse));
        return true;
    }

    public void FillFlip(int flips)
    {
        flipsText.text = flips + " / " + flipFills.Length;
        Transform fill = flipFills[flips - 1];
        StartCoroutine(Tween.Run(0.5f, t => fill.localScale = Vector3.one * t, Ease.OutBack));
        StartCoroutine(Tween.Run(0.4f, t => flipsText.transform.localScale = Vector3.one * (1f + 0.35f * t), Ease.Pulse));
    }

    public void RollScore(int newScore)
    {
        if (scoreRoutine != null) StopCoroutine(scoreRoutine);
        int from = shownScore;
        scoreRoutine = StartCoroutine(Tween.Run(0.7f, t =>
        {
            shownScore = Mathf.RoundToInt(Mathf.Lerp(from, newScore, t));
            scoreText.text = shownScore.ToString();
            scoreText.transform.localScale = Vector3.one * (1f + 0.25f * Ease.Pulse(t));
        }));
    }

    public void ShowMessage(string text)
    {
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(Message(text));
    }

    IEnumerator Message(string text)
    {
        message.text = text;
        message.alpha = 1f;
        message.gameObject.SetActive(true);
        yield return Tween.Run(0.3f, t => message.transform.localScale = Vector3.one * Mathf.LerpUnclamped(2f, 1f, t), Ease.OutBack);
        yield return new WaitForSeconds(0.5f);
        yield return Tween.Run(0.25f, t => message.alpha = 1f - t, Ease.InCubic);
        message.gameObject.SetActive(false);
    }
}
