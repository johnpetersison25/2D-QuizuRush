using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Cinemachine;


public class newPlayerPosition : MonoBehaviour
{
    public float xPlayerPositionOnNextScene;
    public float yPlayerPositionOnNextScene;
    private int currentSceneIndex;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Trigger()
    {
        DontDestroyOnLoad(this.gameObject);
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex; // Store current scene
        StartCoroutine(SetPlayerPosition());
    }

    IEnumerator SetPlayerPosition()
    {
         yield return new WaitUntil(() => SceneManager.GetActiveScene().buildIndex != currentSceneIndex);

        GameObject player = GameObject.FindWithTag("Player");
        player.transform.position = new Vector3(xPlayerPositionOnNextScene, yPlayerPositionOnNextScene, 0f);

        GameObject canema = GameObject.FindWithTag("Virtual Camera"); // Change to your camera's name
        canema.SetActive(false);

        yield return new WaitForSeconds(0f);
        canema.SetActive(true);

        Destroy(gameObject); // Destroy itself after setting position
    }
}
