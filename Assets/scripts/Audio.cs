using UnityEngine;
using UnityEngine.Audio;

public class Audio : MonoBehaviour
{
    public AudioMixer audioMixer;

    public void soundManager (float volume)
    {
        audioMixer.SetFloat("volume",volume);
    }
}
