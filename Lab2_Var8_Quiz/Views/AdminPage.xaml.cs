using Lab2_Var8_Quiz.Models;
using Lab2_Var8_Quiz.Services;

namespace Lab2_Var8_Quiz.Views;

public partial class AdminPage : ContentPage
{
    private readonly QuizStore _store;

    public AdminPage(QuizStore store)
    {
        InitializeComponent();
        _store = store;

        QuestionPicker.ItemsSource = _store.Questions;
        UpdateButton.IsEnabled = false;
    }

    private void AddClicked(object sender, EventArgs e)
    {
        var qText = (QuestionEntry.Text ?? "").Trim();
        var aText = (AnswerEntry.Text ?? "").Trim();

        if (string.IsNullOrWhiteSpace(qText) || string.IsNullOrWhiteSpace(aText))
        {
            StatusLabel.Text = "Введите данные.";
            return;
        }

        _store.Add(qText, aText);

        QuestionEntry.Text = "";
        AnswerEntry.Text = "";
        StatusLabel.Text = "Добавлено.";

        RefreshPickerKeepSelection();
    }

    private void DeleteClicked(object sender, EventArgs e)
    {
        if (QuestionPicker.SelectedItem is not Question q)
        {
            StatusLabel.Text = "Не выбран вопрос.";
            return;
        }

        _store.Remove(q);

        StatusLabel.Text = "Удалено.";
        QuestionEntry.Text = "";
        AnswerEntry.Text = "";

        RefreshPickerKeepSelection();

        UpdateButton.IsEnabled = EditModeSwitch.IsToggled && QuestionPicker.SelectedItem != null;
    }

    private void EditModeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        UpdateButton.IsEnabled = e.Value && QuestionPicker.SelectedItem != null;
    }

    private void QuestionPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (QuestionPicker.SelectedItem is not Question q)
        {
            UpdateButton.IsEnabled = false;
            return;
        }

        QuestionEntry.Text = q.Text;
        AnswerEntry.Text = q.CorrectAnswer;

        UpdateButton.IsEnabled = EditModeSwitch.IsToggled;
    }

    private async void UpdateClicked(object sender, EventArgs e)
    {
        if (QuestionPicker.SelectedItem is not Question selected)
        {
            StatusLabel.Text = "Не выбран вопрос для редактирования.";
            return;
        }

        var newText = (QuestionEntry.Text ?? "").Trim();
        var newAnswer = (AnswerEntry.Text ?? "").Trim();

        if (string.IsNullOrWhiteSpace(newText) || string.IsNullOrWhiteSpace(newAnswer))
        {
            StatusLabel.Text = "Заполните текст вопроса и правильный ответ.";
            return;
        }

        // Обновляем объект
        selected.Text = newText;
        selected.CorrectAnswer = newAnswer;

        // Если UI не обновляется сам — принудительно обновляем ItemsSource
        RefreshPickerKeepSelection(selected);

        StatusLabel.Text = "Изменения сохранены.";
        await DisplayAlert("ОК", "Вопрос обновлён", "Закрыть");
    }

    private void RefreshPickerKeepSelection(Question? keep = null)
    {
        var selected = keep ?? (QuestionPicker.SelectedItem as Question);

        // переустанавливаем ItemsSource, чтобы Picker обновил отображение
        QuestionPicker.ItemsSource = null;
        QuestionPicker.ItemsSource = _store.Questions;

        if (selected != null)
            QuestionPicker.SelectedItem = selected;
    }
}
