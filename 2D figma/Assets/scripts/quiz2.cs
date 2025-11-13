using UnityEngine;
using TMPro;

public class MultipleChoiceQuiz : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public GameObject questionUI; // The UI GameObject (panel, image, etc.)
        public string correctAnswer; // The correct answer (e.g., "a", "b", "c", "d")
    }

    public Question[] questions;              // Array of questions
    public TextMeshProUGUI resultTextUI;      // TextMeshPro component for displaying results
    public TextMeshProUGUI scoreTextUI;       // TextMeshPro component for displaying the score
    public TextMeshProUGUI answersTextUI;     // TextMeshPro component for displaying chosen answers
    public GameObject[] answerButtons;        // Array of buttons for answers (A, B, C, D)

    private int currentQuestionIndex = 0;     // Current question index
    private int score = 0;                    // Score counter
    private string chosenAnswers = "";        // Track chosen answers (e.g., "1.a 2.c")

    void Start()
    {
        DisplayQuestion();
        UpdateScore();
        UpdateChosenAnswers();

        // Add button listeners for each choice
        for (int i = 0; i < answerButtons.Length; i++)
        {
            string answer = ((char)('a' + i)).ToString(); // Convert index to "a", "b", "c", "d"
            answerButtons[i].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => CheckAnswer(answer));
        }
    }

    void DisplayQuestion()
    {
        // Hide all question GameObjects
        foreach (var question in questions)
        {
            question.questionUI.SetActive(false);
        }

        // Show the current question if within range
        if (currentQuestionIndex < questions.Length)
        {
            questions[currentQuestionIndex].questionUI.SetActive(true);
            resultTextUI.text = ""; // Clear the result text
        }
        else
        {
            // Quiz finished
            resultTextUI.text = $"Your Score: {score}/{questions.Length} thanks sa testing";
            foreach (var button in answerButtons)
            {
                button.SetActive(false); // Hide answer buttons
            }
        }
    }

    void CheckAnswer(string playerAnswer)
    {
        // Record the chosen answer
        chosenAnswers += $"{currentQuestionIndex + 1}.{playerAnswer} ";

        if (questions[currentQuestionIndex].correctAnswer.ToLower() == playerAnswer.ToLower())
        {
            resultTextUI.text = "Correct!";
            score++; // Increment score for correct answers
            UpdateScore();
        }
        else
        {
            resultTextUI.text = "Wrong!";
        }

        UpdateChosenAnswers();

        currentQuestionIndex++;
        Invoke(nameof(DisplayQuestion), 1.5f); // Delay before showing the next question
    }

    void UpdateScore()
    {
        scoreTextUI.text = $"Score: {score}"; // Update the score display
    }

    void UpdateChosenAnswers()
    {
        answersTextUI.text = chosenAnswers.Trim(); // Update the chosen answers display
    }
}
