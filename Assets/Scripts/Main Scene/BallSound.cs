//using UnityEngine;

//[RequireComponent(typeof(AudioSource))]
//public class BallCollisionSound : MonoBehaviour
//{
//    public AudioClip paddleHit;
//    public AudioClip wallHit;

//    public AudioSource audioSource;

//    void Awake()
//    {
//        audioSource = GetComponent<AudioSource>();
//        audioSource.playOnAwake = false;
//        audioSource.spatialBlend = 0f; // 2D sound (recommended for Pong)
//    }

//    void PlaySound(AudioClip clip, float volume)
//    {
//        if (clip == null) return;

//        // Small pitch randomness = better feel, no ML impact
//        audioSource.pitch = Random.Range(0.95f, 1.05f);
//        audioSource.PlayOneShot(clip, volume);
//    }

//    void OnCollisionEnter2D(Collision2D collision)
//    {
//        // Paddle collision
//        Debug.Log("Hit: " + collision.gameObject.name);



//        if (collision.collider.CompareTag("Player"))
//        {
//            PlaySound(paddleHit, 1.0f);
//        }
//        // Wall collision
//        else if (collision.collider.CompareTag("Wall"))
//        {
//            PlaySound(wallHit, 0.6f);
//        }
//    }


//}
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BallSound : MonoBehaviour
{
    public AudioClip paddleHitSound;
    public AudioClip wallHitSound;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("collision");
        if (collision.gameObject.CompareTag("Player"))
        {
            audioSource.PlayOneShot(paddleHitSound);
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            audioSource.PlayOneShot(wallHitSound);
        }
    }
}



