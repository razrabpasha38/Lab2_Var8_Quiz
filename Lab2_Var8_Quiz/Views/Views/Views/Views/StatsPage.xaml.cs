using Lab2_Var8_Quiz.Services;

namespace Lab2_Var8_Quiz.Views;

public partial class StatsPage : ContentPage
{
    private readonly QuizStore _store;

    public StatsPage(QuizStore store)
    {
        InitializeComponent();
        _store = store;
        StatsList.ItemsSource = _store.Questions;
    }
}
