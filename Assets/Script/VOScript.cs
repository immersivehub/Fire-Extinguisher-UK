using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class VOScript : MonoBehaviour
{
    [Header("Voice Over Settings")]
    public AudioSource audioSource;
    public AudioClip[] IntroVoiceOverClips;
    public AudioClip[] voiceOverClips;   // Assign your instructional clips here

    private int currentClipIndex = 0;
    private int currentTextIndex = 0;

    public bool introDone { get; set; }
    [SerializeField] private GameObject[] infoText;
    void Start()
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>(); // auto-add if missing

        if (IntroVoiceOverClips.Length > 0)
        {
            PlayClip(0); // Start with the first clip
        }
        introDone = false;


    }
  
    // Play a specific clip by index
    public void PlayClip(int index)
    {
        if (index < 0 || index >= IntroVoiceOverClips.Length) return;

        currentClipIndex = index;
        audioSource.clip = IntroVoiceOverClips[currentClipIndex];
        audioSource.Play();
    }

    // Play the next clip in sequence
    public void PlayNextClip()
    {
        int nextIndex = currentClipIndex + 1;
        if (nextIndex < IntroVoiceOverClips.Length)
        {
            PlayClip(nextIndex);
            VOText(nextIndex - 1);
            Debug.Log(" voice overs completed! " + nextIndex);
        }
        else
        {
            introDone = true;
            Debug.Log("All voice overs completed!");
        }
    }

    // Check if the current clip is still playing
    public bool IsPlaying()
    {
        return audioSource.isPlaying;
    }

    void VOText(int index)
    {
        
        infoText[index].SetActive(true);
    }
}
