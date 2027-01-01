using System.Collections;
using TMPro;
using UnityEngine;

public class Effects : MonoBehaviour
{
    const int MaxRipples = 12;
    static readonly int RipplesId = Shader.PropertyToID("_Ripples");

    [SerializeField] Material water;
    [SerializeField] ParticleSystem hitSplash;
    [SerializeField] ParticleSystem hitConfetti;
    [SerializeField] ParticleSystem missSplash;
    [SerializeField] SpriteRenderer shockwave;
    [SerializeField] TextMeshPro popup;
    [SerializeField] Transform gameCamera;
    [SerializeField] Color hitColor = Color.yellow;
    [SerializeField] Color missColor = Color.white;

    readonly Vector4[] ripples = new Vector4[MaxRipples];
    int nextRipple;
    Vector3 cameraHome;
    Coroutine popupRoutine, shakeRoutine, waveRoutine;

    void Awake()
    {
        cameraHome = gameCamera.position;
        popup.gameObject.SetActive(false);
        shockwave.gameObject.SetActive(false);
    }

    void Update()
    {
        for (int i = 0; i < MaxRipples; i++) ripples[i].z += Time.deltaTime;
        water.SetVectorArray(RipplesId, ripples);
    }

    public void AddRipple(Vector2 position, float strength)
    {
        ripples[nextRipple] = new Vector4(position.x, position.y, 0f, strength);
        nextRipple = (nextRipple + 1) % MaxRipples;
    }

    public void PlayHit(Vector3 position, string text)
    {
        AddRipple(position, 1.6f);
        PlayAt(hitSplash, position);
        PlayAt(hitConfetti, position);
        Restart(ref waveRoutine, Shockwave(position));
        Restart(ref popupRoutine, Popup(position, text, hitColor, 1f));
        Restart(ref shakeRoutine, Shake(0.16f));
    }

    public void PlayMiss(Vector3 position)
    {
        AddRipple(position, 0.9f);
        PlayAt(missSplash, position);
        Restart(ref popupRoutine, Popup(position, "MISS", missColor, 0.6f));
        Restart(ref shakeRoutine, Shake(0.05f));
    }

    void PlayAt(ParticleSystem particles, Vector3 position)
    {
        particles.transform.position = position;
        particles.Play();
    }

    void Restart(ref Coroutine running, IEnumerator next)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(next);
    }

    IEnumerator Popup(Vector3 position, string text, Color color, float size)
    {
        Vector3 from = position + Vector3.up * 1.2f;
        from.x = Mathf.Clamp(from.x, -7.5f, 7.5f);
        from.y = Mathf.Clamp(from.y, -3.5f, 2.2f);

        popup.text = text;
        popup.color = color;
        popup.gameObject.SetActive(true);

        yield return Tween.Run(0.3f, t =>
        {
            popup.transform.localScale = Vector3.one * (size * t);
            popup.transform.position = from + Vector3.up * (0.7f * t);
        }, Ease.OutBack);
        yield return new WaitForSeconds(0.35f);
        yield return Tween.Run(0.3f, t =>
        {
            popup.alpha = 1f - t;
            popup.transform.position = from + Vector3.up * (0.7f + 0.5f * t);
        }, Ease.InCubic);

        popup.gameObject.SetActive(false);
    }

    IEnumerator Shockwave(Vector3 position)
    {
        shockwave.transform.position = position;
        shockwave.gameObject.SetActive(true);
        yield return Tween.Run(0.55f, t =>
        {
            shockwave.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 2.6f, t);
            shockwave.color = new Color(1f, 1f, 1f, 1f - t);
        });
        shockwave.gameObject.SetActive(false);
    }

    IEnumerator Shake(float strength)
    {
        yield return Tween.Run(0.35f, t =>
            gameCamera.position = cameraHome + (Vector3)(Random.insideUnitCircle * (strength * (1f - t))));
        gameCamera.position = cameraHome;
    }
}
