using System.Collections;
using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    public AudioSource track1;
    public AudioSource track2;

    public float fadeDuration = 2.0f;
    public float maxVolume = 0.5f;

    private bool isTrack1Active = true;
    private Coroutine activeFadeCoroutine;

    public void SwitchTrack(AudioClip newClip)
    {
        AudioSource activeSource = isTrack1Active ? track1 : track2;
        AudioSource newSource = isTrack1Active ? track2 : track1;
        if (activeSource.clip == newClip && activeSource.isPlaying) return;
        if (activeFadeCoroutine != null){StopCoroutine(activeFadeCoroutine);}
        newSource.clip = newClip;
        newSource.Play();

        isTrack1Active = !isTrack1Active;
        activeFadeCoroutine = StartCoroutine(Crossfade(activeSource, newSource));
    }

    private IEnumerator Crossfade(AudioSource outgoing, AudioSource incoming)
    {
        float timeElapsed = 0f;
        float startOutgoingVolume = outgoing.volume;
        float startIncomingVolume = incoming.volume;

        while (timeElapsed < fadeDuration)
        {
            timeElapsed += Time.deltaTime;
            float t = timeElapsed / fadeDuration;
            outgoing.volume = Mathf.Lerp(startOutgoingVolume, 0f, t);
            incoming.volume = Mathf.Lerp(startIncomingVolume, maxVolume, t);
            yield return null;
        }

        outgoing.volume = 0f;
        outgoing.Stop();
        incoming.volume = maxVolume;
    }
}

