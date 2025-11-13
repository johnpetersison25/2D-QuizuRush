using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTran : MonoBehaviour
{
    [SerializeField] private Animator transition;
    [SerializeField] private float transitionDuration = 1f;

    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(LoadLevel(sceneIndex));
    }

    private IEnumerator LoadLevel(int sceneIndexPassedValue)
    {
        if (transition != null)
        {
            transition.SetTrigger("start");
        }
        
        yield return new WaitForSeconds(transitionDuration);
        SceneManager.LoadScene(sceneIndexPassedValue);
    }
}
