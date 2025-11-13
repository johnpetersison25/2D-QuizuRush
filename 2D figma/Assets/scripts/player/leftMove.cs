using UnityEngine;
using UnityEngine.EventSystems;

public class leftMove : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public GameObject player;              // Player GameObject
    public float force = 5f;               // Speed of movement
    public Animator animator;              // Animator for player
    public SpriteRenderer spriteRenderer;  // SpriteRenderer for flipping
    private bool isPressed = false;        // Tracks bzzutton press

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true; // Button is pressed
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false; // Button is released
    }

    void Update()
    {
        if (isPressed)
        {
            // Move the player left
            player.transform.Translate(-force * Time.deltaTime, 0, 0);

            // Flip sprite to face left
            spriteRenderer.flipX = false;

            // Trigger running animation
            animator.SetBool("isMoving", true);
        }
        else
        {
            // Stop running animation when the button is not pressed
            animator.SetBool("isMoving", false);
        }
    }
}
