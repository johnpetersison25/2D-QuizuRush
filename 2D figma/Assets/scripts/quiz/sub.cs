/*using UnityEngine;
using TMPro;

public class sub : MonoBehaviour
{
    public GameObject MathQuiz;
    public GameObject EnglishQuiz;
    public GameObject GeographyQuiz;
    public GameObject FilipinoQuiz;

    void Start()
    {
        // Get the selected subject
        string selectedSubject = PlayerPrefs.GetString("SelectedSubject", "Math");

        // Activate the corresponding quiz
        switch (selectedSubject)
        {
            case "Math":
                MathQuiz.SetActive(true);
                break;
            case "English":
                EnglishQuiz.SetActive(true);
                break;
            case "Geography":
                GeographyQuiz.SetActive(true);
                break;
            case "Filipino":
                FilipinoQuiz.SetActive(true);
                break;
            default:
                MathQuiz.SetActive(true); // Default to Math
                break;
        }

        // Deactivate all other quizzes
        if (selectedSubject != "Math") MathQuiz.SetActive(false);
        if (selectedSubject != "English") EnglishQuiz.SetActive(false);
        if (selectedSubject != "Geography") GeographyQuiz.SetActive(false);
        if (selectedSubject != "Filipino") FilipinoQuiz.SetActive(false);
    }
}
*/