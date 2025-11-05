using UnityEngine;

public class ExtinguisherParticle : MonoBehaviour
{
    public ParticleSystem firePS;          // Fire particle system
    public string firePlaneName = "Plane"; // Fire collision plane name
    public float extinguishRate = 20f;     // How fast emission rate drops
    public float restoreRate = 50f;        // How fast emission rate restores
    public float sprayGraceTime = 0.1f;    // small window to keep fading after last collision

    private ParticleSystem.EmissionModule emission;
    private ParticleSystem.MainModule main;
    private float sprayTimer = 0f;         // tracks if spray is active
    private float originalRate;

    void Start()
    {
        emission = firePS.emission;
        main = firePS.main;
        originalRate = emission.rateOverTime.constant; // store original emission rate
    }

    void OnParticleCollision(GameObject other)
    {
        if (other.name == firePlaneName)
        {
            sprayTimer = sprayGraceTime; // reset timer whenever hitting
        }
    }

    void Update()
    {
        float currentRate = emission.rateOverTime.constant;

        if (sprayTimer > 0f)
        {
            sprayTimer -= Time.deltaTime;
            // Reduce emission rate while spraying
            float newRate = Mathf.Max(0f, currentRate - extinguishRate * Time.deltaTime);
            emission.rateOverTime = newRate/20;

            // Optional: shrink particle size
            main.startSize = Mathf.Max(0f, main.startSize.constant - (extinguishRate * 0.05f * Time.deltaTime));
        }
        else
        {
            // Restore emission rate when not spraying
            float newRate = Mathf.Min(originalRate, currentRate + restoreRate * Time.deltaTime);
            emission.rateOverTime = newRate;

            // Optional: restore particle size
            main.startSize = Mathf.Min(main.startSize.constant, main.startSize.constant + (restoreRate * 0.05f * Time.deltaTime));
        }

        // Stop system if fully faded
        if (currentRate <= 0f && firePS.isPlaying)
        {
           // firePS.Stop();
            Debug.Log("🔥 Fire fully extinguished!");
        }
    }
}
