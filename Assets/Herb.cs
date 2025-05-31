using Unity.VisualScripting;
using UnityEngine;

public class Herb : MonoBehaviour
{
    
    [Range(0.1f, 2.0f)]
    public float bounceHeight = 0.5f; // Height of the bounce

    [Range(0.1f, 5.0f)]
    public float bounceSpeed = 2.0f;  // Speed of the bounce

    private Vector3 originalPosition;

    private void Start()
    {
        originalPosition = transform.position;
    }

    private void Update()
    {
        // Calculate the new position
        float newY = originalPosition.y + Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
        transform.position = new Vector3(originalPosition.x, newY, originalPosition.z);
    }

    [SerializeField] int healAmount = 20;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player") // Ensure it's the player collecting the coin
        {
        PlayerHealthManager playerHealthManager = collision.gameObject.GetComponent<PlayerHealthManager>();
            if (playerHealthManager.CurrentHealth < playerHealthManager.MaxHealth)
        {
            playerHealthManager.Heal(healAmount);
            Destroy(gameObject);
        }
        
        }
    }
}
