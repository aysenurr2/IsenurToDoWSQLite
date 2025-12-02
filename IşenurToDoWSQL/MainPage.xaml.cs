using System;
using System.Linq;
using System.Threading.Tasks;
using CetTodoApp.Data;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        DueDate.Date = DateTime.Now.Date;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await FakeDb.InitAsync();

        var existing = await FakeDb.GetAllAsync();
        if (existing.Count == 0)
        {
            await FakeDb.AddToDoAsync("Test A", DateTime.Now.AddDays(-1));
            await FakeDb.AddToDoAsync("Test B", DateTime.Now.Date);
            await FakeDb.AddToDoAsync("Test C", DateTime.Now.AddDays(1));
        }

        await RefreshListView();
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        var titleText = Title.Text?.Trim();

        if (string.IsNullOrEmpty(titleText))
        {
            await DisplayAlert("Uyarı", "Başlık alanı boş bırakılamaz.", "Tamam");
            return;
        }

        if (DueDate.Date < DateTime.Now.Date)
        {
            await DisplayAlert("Uyarı", "Bitiş tarihi bugünden önce olamaz.", "Tamam");
            return;
        }

        await FakeDb.AddToDoAsync(titleText, DueDate.Date);

        Title.Text = string.Empty;
        DueDate.Date = DateTime.Now.Date;

        await RefreshListView();
    }

    private async Task RefreshListView()
    {
        var allItems = await FakeDb.GetAllAsync();

        var items = allItems
            .Where(x => !x.IsComplete || x.DueDate > DateTime.Now.AddDays(-1))
            .ToList();

        TasksListView.ItemsSource = null;
        TasksListView.ItemsSource = items;
    }

    private async void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null)
            return;

        var selected = (TodoItem)e.SelectedItem;

        await FakeDb.ChangeCompletionStatusAsync(selected);

        await RefreshListView();

        TasksListView.SelectedItem = null;
    }
}
