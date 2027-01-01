using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Sfx : MonoBehaviour
{
    [SerializeField] AudioClip start, hit, miss, tick, complete;

    AudioSource source;

    void Awake() => source = GetComponent<AudioSource>();

    public void PlayStart() => source.PlayOneShot(start);
    public void PlayHit() => source.PlayOneShot(hit);
    public void PlayMiss() => source.PlayOneShot(miss);
    public void PlayTick() => source.PlayOneShot(tick);
    public void PlayComplete() => source.PlayOneShot(complete);
}
