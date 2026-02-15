using Lab2_Var8_Quiz.Models;
using Lab2_Var8_Quiz.Services;

namespace Lab2_Var8_Quiz.Views;

public partial class QuizPage : ContentPage
{
    private readonly QuizStore _store;
    private Question? _current;

    public QuizPage(QuizStore store)
    {
        InitializeComponent();
        _store = store;
    }

    private void NewClicked(object sender, EventArgs e)
    {
        _current = _store.GetRandom();

        if (_current == null)
        {
            QuestionLabel.Text = "Вопросов нет.";
            return;
        }

        QuestionLabel.Text = _current.Text;
        AnswerEntry.Text = "";
        ResultLabel.Text = "";
    }

    private void CheckClicked(object sender, EventArgs e)
    {
        if (_current == null) return;

        if (AnswerEntry.Text?.Trim().ToLower() ==
            _current.Answer.Trim().ToLower())
        {
            _current.CorrectCount++;
            ResultLabel.Text = "Верно!";
        }
        else
        {
            _current.WrongCount++;
            ResultLabel.Text = $"Неверно. Ответ: {_current.Answer}";
        }
    }
}
