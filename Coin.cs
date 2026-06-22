using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject interactionPrompt; // Drag EPrompt dari InteractionUI
    private bool playerInRange = false;
    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (scoreManager != null)
                scoreManager.AddScore(1);

            // Matikan prompt sebelum destroy
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            Destroy(gameObject);
        }
    }
}