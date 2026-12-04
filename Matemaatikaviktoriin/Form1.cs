using System.Diagnostics;

namespace Matemaatikaviktoriin;

public partial class Form1 : Form
{
    private const int RoundSeconds = 30;
    private readonly Stopwatch roundClock = new();
    private readonly Label[] questions;
    private readonly TextBox[] answers;
    private readonly int[] correctAnswers = new int[4];

    public Form1()
    {
        InitializeComponent();
        questions = [additionLabel, subtractionLabel, multiplicationLabel, divisionLabel];
        answers = [sumBox, differenceBox, productBox, quotientBox];

        foreach (TextBox answer in answers)
            answer.TextChanged += CheckRound;

        startButton.Click += StartQuiz;
        quizTimer.Tick += CheckRound;
    }

    private void StartQuiz(object? sender, EventArgs e)
    {
        Random random = Random.Shared;
        int addLeft = random.Next(1, 51);
        int addRight = random.Next(1, 51);
        int subtractLeft = random.Next(1, 101);
        int subtractRight = random.Next(1, subtractLeft + 1);
        int multiplyLeft = random.Next(2, 13);
        int multiplyRight = random.Next(2, 13);
        int divisor = random.Next(2, 13);
        int quotient = random.Next(2, 13);

        SetQuestion(0, addLeft, "+", addRight, addLeft + addRight);
        SetQuestion(1, subtractLeft, "−", subtractRight, subtractLeft - subtractRight);
        SetQuestion(2, multiplyLeft, "×", multiplyRight, multiplyLeft * multiplyRight);
        SetQuestion(3, divisor * quotient, "÷", divisor, quotient);

        statusLabel.Text = "Sisesta kõik neli vastust.";
        startButton.Enabled = false;
        UpdateTime(RoundSeconds);
        answers[0].Focus();
        roundClock.Restart();
        quizTimer.Start();
    }

    private void SetQuestion(int index, int left, string operation, int right, int answer)
    {
        questions[index].Text = $"{left} {operation} {right} =";
        answers[index].AccessibleName = questions[index].Text;
        correctAnswers[index] = answer;
        answers[index].Clear();
        answers[index].Enabled = true;
    }

    private void CheckRound(object? sender, EventArgs e)
    {
        if (!roundClock.IsRunning)
            return;

        int secondsLeft = Math.Max(0, RoundSeconds - (int)roundClock.Elapsed.TotalSeconds);
        UpdateTime(secondsLeft);

        if (secondsLeft == 0)
        {
            FinishQuiz(false);
            return;
        }

        for (int i = 0; i < answers.Length; i++)
        {
            if (!int.TryParse(answers[i].Text, out int answer) || answer != correctAnswers[i])
                return;
        }

        FinishQuiz(true);
    }

    private void UpdateTime(int seconds)
    {
        timeLabel.Text = $"Aega jäänud: {seconds} s";
        timeLabel.ForeColor = seconds <= 5 ? Color.Firebrick : SystemColors.ControlText;
    }

    private void FinishQuiz(bool won)
    {
        quizTimer.Stop();
        roundClock.Stop();

        for (int i = 0; i < answers.Length; i++)
        {
            if (!won)
                answers[i].Text = correctAnswers[i].ToString();

            answers[i].Enabled = false;
        }

        statusLabel.Text = won ? "Kõik vastused on õiged!" : "Aeg sai otsa. Kuvatud on õiged vastused.";
        startButton.Text = "Alusta uuesti";
        startButton.Enabled = true;
        startButton.Focus();
    }
}
