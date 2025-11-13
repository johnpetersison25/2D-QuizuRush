using UnityEngine;

public class texCont : MonoBehaviour
{
    public GameObject warningText; // Assign the Text GameObject in the Inspector

    public void ShowWarningText()
    {
        // Show the warning text
        warningText.SetActive(true);

        // Hide the warning text after 2 seconds
        Invoke("HideWarningText", 1.5f);
    }

    void HideWarningText()
    {
        // Hide the warning text
        warningText.SetActive(false);
    }
}
