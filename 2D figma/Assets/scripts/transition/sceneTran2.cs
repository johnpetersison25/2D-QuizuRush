using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTran2 : MonoBehaviour
{
    [SerializeField] private Animator transition; // Animator for fade transitions
    [SerializeField] private float transitionDuration = 1f; // Duration for fade transitions
    [SerializeField] private int nextSceneIndex; // The index of the next scene to load
    public GameObject hideButtons;


    // Coroutine to handle the scene loading with fade transition
    private IEnumerator LoadLevel()
    {
        // Trigger the fade-in animation
        if (transition != null)
        {
            transition.SetTrigger("start");
        }

        // Wait for the fade-in animation to complete
        yield return new WaitForSeconds(transitionDuration);

        // Load the specified scene
        SceneManager.LoadScene(nextSceneIndex);
    }

    // Detect when the player enters the trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Ensure only the player triggers this
        {
            StartCoroutine(LoadLevel());
            hideButtons.SetActive(false);
        }
    }
}
