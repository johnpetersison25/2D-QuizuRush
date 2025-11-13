using UnityEngine;
using UnityEngine.UI;
public class examnieNPC : MonoBehaviour
{
    public GameObject examineButton;
    public Transform npcSprite;

    private bool playerNearby = false; // Track if the player is near the NPC

    private void Start()
    {
        examineButton.SetActive(false);

        Button button = examineButton.GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(FlipNPCToFacePlayer);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Show the examine button when the player enters the trigger area
            examineButton.SetActive(true);
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Hide the examine button when the player exits the trigger area
            examineButton.SetActive(false);
            playerNearby = false;
        }
    }

    private void FlipNPCToFacePlayer()
    {
        if (npcSprite == null) return; // If no sprite is assigned, do nothing

        // Get the player's position (assuming there's only one player in the scene)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        Vector3 playerPosition = player.transform.position;

        // Flip the NPC to face the player
        if (playerPosition.x < transform.position.x)
        {
            npcSprite.localScale = new Vector3(1, 1, 1); // Face left
        }
        else
        {
            npcSprite.localScale = new Vector3(-1, 1, 1); // Face right
        }
    }
}
