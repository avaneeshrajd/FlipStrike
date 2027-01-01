using System;
using System.Collections;
using UnityEngine;

public static class Tween
{
    public static IEnumerator Run(float duration, Action<float> step, Func<float, float> ease = null)
    {
        ease ??= Ease.OutCubic;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            step(ease(time / duration));
            yield return null;
        }
        step(ease(1f));
    }
}

public static class Ease
{
    public static float Linear(float t) => t;
    public static float InCubic(float t) => t * t * t;
    public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);

    public static float OutBack(float t)
    {
        const float overshoot = 1.9f;
        float p = t - 1f;
        return 1f + (overshoot + 1f) * p * p * p + overshoot * p * p;
    }

    public static float Pulse(float t) => Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);

    public static float Wobble(float t) => Mathf.Cos(t * Mathf.PI * 5f) * (1f - t) * (1f - t);
}
