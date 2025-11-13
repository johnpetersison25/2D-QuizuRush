using UnityEngine;
using UnityEngine.UI;
public class examineBut : MonoBehaviour
{
    public GameObject examineButton;
    

    private void Start()
    {
        examineButton.SetActive(false);

        Button button = examineButton.GetComponent<Button>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            examineButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            examineButton.SetActive(false);
        }
    }
}
