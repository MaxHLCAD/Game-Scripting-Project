using UnityEngine;
using UnityEngine.Audio;

public class DiceSFXScript : MonoBehaviour
{
    [SerializeField] private AudioClip collisionSound;
    private AudioSource audioSource;
    [SerializeField] private float minPitch = 0.75f;
    [SerializeField] private float maxPitch = 1.25f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(collisionSound);
    }
}
