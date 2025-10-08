
using UnityEngine;

public class DrumHit : MonoBehaviour
{
    public AudioSource audioSource;
    public float maxVelocity = 5f; // Adjust this value based on typical stick speed
    public float minVolume = 0.3f;
    public float maxVolume = 1.0f;

    private void OnCollisionEnter(Collision collision)
    {
        // 1. Check if the object hitting us is the drum stick (or has the correct tag)
        if (collision.gameObject.CompareTag("DrumStick"))
        {
            
            if (audioSource == null || audioSource.clip == null) return;

           
            float hitVelocity = collision.relativeVelocity.magnitude;

          
            float normalizedVelocity = Mathf.Clamp01(hitVelocity / maxVelocity);

           
            float hitVolume = Mathf.Lerp(minVolume, maxVolume, normalizedVelocity);

  
            audioSource.PlayOneShot(audioSource.clip, hitVolume);
        }
    }
}