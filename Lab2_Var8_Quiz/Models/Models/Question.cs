namespace Lab2_Var8_Quiz.Models;

public class Question
{
    public int Id { get; set; }

    public string Text { get; set; } = "";

    // Основное поле ответа (как у тебя было в QuizStore)
    public string Answer { get; set; } = "";

    // Если где-то в коде используется CorrectAnswer — пусть тоже работает
    public string CorrectAnswer
    {
        get => Answer;
        set => Answer = value;
    }

    // Счетчики для статистики (чтобы исправить твои CS1061)
    public int CorrectCount { get; set; }
    public int WrongCount { get; set; }

    public override string ToString() => Text;
}
