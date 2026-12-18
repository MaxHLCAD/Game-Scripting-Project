using UnityEngine;
using UnityEngine.SceneManagement;

public class HighlightAreaPachinko : MonoBehaviour
{
    public Transform player; //add player in inspector
    public float interactionDistance = 3f; //distance to interact with
    private bool isPlayerInRange = false;
    private SpriteRenderer spriteRenderer;
    public AudioClip buzzerSound; // Assign in Inspector
    private AudioSource audioSource;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (player == null) return;
        float distance = Vector2.Distance(transform.position, player.position);
        //distance of player to highlight area

        if (distance <= interactionDistance)
        {
            if (!isPlayerInRange)
            {
                isPlayerInRange = true;
                Debug.Log("Player in highlight zone");
            }
            spriteRenderer.color = Color.yellow; //change to whatever color we want later on

            if (Input.GetKeyDown(KeyCode.Return))
            {
                PlaySound();
            }
        }
        else
        {
            if (isPlayerInRange)
            {
                isPlayerInRange = false;
                Debug.Log("Player left highlight zone");
            }
            spriteRenderer.color = Color.white; //change back to whatever original color is
        }
        
    }
        public void PlaySound()
        {
            audioSource.PlayOneShot(buzzerSound);
        }
}