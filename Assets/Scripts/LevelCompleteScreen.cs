using System.Collections;
using TMPro;
using UnityEngine;

public class LevelCompleteScreen : MonoBehaviour
{
    [SerializeField] CanvasGroup background;

    [Header("Title")]
    [SerializeField] Transform title;
    [SerializeField] TMP_Text reason;
    [SerializeField] ParticleSystem confetti;

    [Header("Result and score")]
    [SerializeField] RectTransform resultCard;
    [SerializeField] RectTransform scoreCard;
    [SerializeField] TMP_Text flipsText;
    [SerializeField] Transform[] flipFills;
    [SerializeField] TMP_Text flipPointsText;
    [SerializeField] TMP_Text bonusLabel;
    [SerializeField] TMP_Text bonusText;
    [SerializeField] TMP_Text totalText;

    [Header("Level path")]
    [SerializeField] Transform[] levelNodes;
    [SerializeField] RectTransform pathLine;
    [SerializeField] RectTransform pathFill;
    [SerializeField] Transform doneMark;
    [SerializeField] Transform nextGlow;

    [Header("Next level and countdown")]
    [SerializeField] RectTransform nextCard;
    [SerializeField] RectTransform readyBanner;
    [SerializeField] TMP_Text readyText;
    [SerializeField] Transform prompt;

    Vector2 resultHome, scoreHome, nextHome;

    void Awake()
    {
        resultHome = resultCard.anchoredPosition;
        scoreHome = scoreCard.anchoredPosition;
        nextHome = nextCard.anchoredPosition;
    }

    public void Hide() => gameObject.SetActive(false);

    public void Show(int flips, int flipsNeeded, int flipPoints, int secondsLeft, int bonusPerSecond)
    {
        gameObject.SetActive(true);
        PrepareStart(flips, flipsNeeded, flipPoints, secondsLeft, bonusPerSecond);
        StartCoroutine(Sequence(flips, flipPoints, secondsLeft * bonusPerSecond));
    }

    void PrepareStart(int flips, int flipsNeeded, int flipPoints, int secondsLeft, int bonusPerSecond)
    {
        reason.text = flips >= flipsNeeded ? "ALL FLIPS LANDED!" : "TIME'S UP!";
        flipsText.text = flips + " / " + flipsNeeded;
        flipPointsText.text = flipPoints.ToString();
        bonusLabel.text = "TIME BONUS  " + secondsLeft + " x " + bonusPerSecond;
        bonusText.text = "+0";
        totalText.text = flipPoints.ToString();

        background.alpha = 0f;
        resultCard.anchoredPosition = resultHome + Vector2.left * 1500f;
        scoreCard.anchoredPosition = scoreHome + Vector2.right * 1500f;
        nextCard.anchoredPosition = nextHome + Vector2.down * 500f;
        pathLine.localScale = pathFill.localScale = new Vector3(0f, 1f, 1f);

        foreach (Transform fill in flipFills) fill.localScale = Vector3.zero;
        foreach (Transform node in levelNodes) node.localScale = Vector3.zero;
        title.localScale = reason.transform.localScale = Vector3.zero;
        doneMark.localScale = nextGlow.localScale = Vector3.zero;
        readyBanner.gameObject.SetActive(false);
        prompt.gameObject.SetActive(false);
    }

    IEnumerator Sequence(int flips, int flipPoints, int bonus)
    {
        StartCoroutine(Tween.Run(0.3f, t => background.alpha = t));
        confetti.Play();
        yield return Pop(title, 0.5f);
        yield return Pop(reason.transform, 0.25f);

        StartCoroutine(Slide(resultCard, resultHome));
        yield return Slide(scoreCard, scoreHome);

        for (int i = 0; i < flips; i++) yield return Pop(flipFills[i], 0.3f);
        if (bonus > 0)
        {
            yield return Tween.Run(1f, t =>
            {
                int counted = Mathf.RoundToInt(bonus * t);
                bonusText.text = "+" + counted;
                totalText.text = (flipPoints + counted).ToString();
            });
        }
        yield return Tween.Run(0.35f, t => totalText.transform.localScale = Vector3.one * (1f + 0.3f * t), Ease.Pulse);

        StartCoroutine(Tween.Run(0.6f, t => pathLine.localScale = new Vector3(t, 1f, 1f)));
        foreach (Transform node in levelNodes)
        {
            StartCoroutine(Pop(node, 0.35f));
            yield return new WaitForSeconds(0.08f);
        }
        yield return new WaitForSeconds(0.3f);
        yield return Pop(doneMark, 0.3f);
        yield return Tween.Run(0.4f, t => pathFill.localScale = new Vector3(t, 1f, 1f));
        StartCoroutine(Pop(nextGlow, 0.35f));

        yield return Slide(nextCard, nextHome);
        yield return new WaitForSeconds(1.6f);

        yield return Countdown();

        prompt.gameObject.SetActive(true);
        while (true)
        {
            prompt.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.time * 4f));
            nextGlow.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 4f));
            yield return null;
        }
    }

    IEnumerator Countdown()
    {
        readyBanner.gameObject.SetActive(true);
        readyText.text = "GET READY";
        readyText.transform.localScale = Vector3.one;
        yield return Tween.Run(0.35f, t => readyBanner.localScale = new Vector3(1f, t, 1f), Ease.OutBack);
        yield return new WaitForSeconds(0.7f);

        for (int number = 3; number > 0; number--)
        {
            readyText.text = number.ToString();
            yield return Tween.Run(0.35f, t => readyText.transform.localScale = Vector3.one * Mathf.LerpUnclamped(2.2f, 1f, t), Ease.OutBack);
            yield return new WaitForSeconds(0.35f);
        }

        yield return Tween.Run(0.2f, t => readyBanner.localScale = new Vector3(1f, 1f - t, 1f), Ease.InCubic);
        readyBanner.gameObject.SetActive(false);
    }

    IEnumerator Pop(Transform item, float duration)
    {
        return Tween.Run(duration, t => item.localScale = Vector3.one * t, Ease.OutBack);
    }

    IEnumerator Slide(RectTransform card, Vector2 home)
    {
        Vector2 from = card.anchoredPosition;
        return Tween.Run(0.5f, t => card.anchoredPosition = Vector2.LerpUnclamped(from, home, t), Ease.OutBack);
    }
}
