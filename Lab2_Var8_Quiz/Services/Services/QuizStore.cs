using System.Collections.ObjectModel;
using Lab2_Var8_Quiz.Models;

namespace Lab2_Var8_Quiz.Services;

public class QuizStore
{
    public ObservableCollection<Question> Questions { get; } = new();

    private int _nextId = 1;
    private Random _random = new();

    public QuizStore()
    {
        Questions.Add(new Question { Id = _nextId++, Text = "2+2=?", Answer = "4" });
        Questions.Add(new Question { Id = _nextId++, Text = "Столица Франции?", Answer = "Париж" });
    }

    public void Add(string text, string answer)
    {
        Questions.Add(new Question
        {
            Id = _nextId++,
            Text = text,
            Answer = answer
        });
    }


    public void Remove(Question q)
    {
        Questions.Remove(q);
    }
    public void Update(Question q, string newText, string newAnswer)
    {
        if (q == null) return;

        q.Text = newText;
        q.Answer = newAnswer;
    }

    public Question? GetRandom()
    {
        if (Questions.Count == 0) return null;
        return Questions[_random.Next(Questions.Count)];
    }
}
