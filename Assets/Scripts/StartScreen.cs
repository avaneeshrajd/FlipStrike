using UnityEngine;

public class StartScreen : MonoBehaviour
{
    [SerializeField] Transform logo;
    [SerializeField] Transform prompt;

    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(Tween.Run(0.7f, t => logo.localScale = Vector3.one * t, Ease.OutBack));
    }

    public void Hide() => gameObject.SetActive(false);

    void Update()
    {
        prompt.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.time * 4f));
    }
}
