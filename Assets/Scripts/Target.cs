using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] Vector2 driftRange = new Vector2(5.4f, 1f);
    [SerializeField] float driftSpeed = 0.55f;

    [Header("Hit area (world units)")]
    [SerializeField] float radius = 1.9f;

    [Header("Parts")]
    [SerializeField] Transform visual;
    [SerializeField] Transform foam;
    [SerializeField] Transform arrows;
    [SerializeField] Effects effects;

    float driftTime;
    float nextWake;
    float hitScale;
    float pause;

    public bool Contains(Vector2 point)
    {
        return Vector2.Distance(point, transform.position) <= radius;
    }

    public void Hide() => gameObject.SetActive(false);

    public void ResetTarget()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        driftTime = hitScale = pause = 0f;
    }

    void Update()
    {
        pause = Mathf.Max(0f, pause - Time.deltaTime);
        driftTime += Time.deltaTime * driftSpeed * (1f - Mathf.Clamp01(pause));
        transform.position = new Vector3(
            Mathf.Sin(driftTime) * driftRange.x,
            Mathf.Sin(driftTime * 1.7f) * driftRange.y);

        float time = Time.time;
        float bob = 1f + Mathf.Sin(time * 2.1f) * 0.025f;
        visual.localScale = Vector3.one * (bob + hitScale);
        visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 1.3f) * 5f);

        foam.localRotation = Quaternion.Euler(0f, 0f, time * 12f);
        foam.localScale = Vector3.one * (1f + Mathf.Sin(time * 2.1f + 1f) * 0.04f + hitScale);
        arrows.localScale = Vector3.one * (1f + Mathf.Abs(Mathf.Sin(time * 3f)) * 0.07f + hitScale);

        if (time > nextWake)
        {
            nextWake = time + 1.1f;
            effects.AddRipple(transform.position, 0.35f);
        }
    }

    public void PlayHit()
    {
        pause = 1.4f;
        StopAllCoroutines();
        StartCoroutine(Tween.Run(0.9f, t => hitScale = -0.22f * t, Ease.Wobble));
    }
}
