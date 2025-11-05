using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ParticleSystem extinguisherSpray;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private VOScript _VOScript;

    private void Start()
    {
        StartCoroutine(TeachMe());
    }

    void OnEnable()
    {
        inputManager.OnSqueezeStart += PlaySpray;
        inputManager.OnSqueezeStop += StopSpray;
    }

    void OnDisable()
    {
        inputManager.OnSqueezeStart -= PlaySpray;
        inputManager.OnSqueezeStop -= StopSpray;
    }

    private void PlaySpray()
    {
        if (!extinguisherSpray.isPlaying)
            extinguisherSpray.Play();
    }

    private void StopSpray()
    {
        if (extinguisherSpray.isPlaying)
            extinguisherSpray.Stop();
    }

    IEnumerator TeachMe()
    {
        yield return new WaitForSeconds(1f);

        while (!_VOScript.introDone)
        {
            yield return new WaitUntil(() => !_VOScript.audioSource.isPlaying);
            _VOScript.PlayNextClip();
        }

        // When intro is done, teleport player
        MovePlayer.OnTeleport?.Invoke();
    }
}
