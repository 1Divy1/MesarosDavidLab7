using MesarosDavidLab7.Data;
using MesarosDavidLab7.Models;

namespace MesarosDavidLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Se execută de fiecare dată când pagina devine vizibilă,
    // deci și la revenirea din pagina ListPage.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // păstrăm filtrul curent al căutării la revenirea pe pagină
        await LoadShopListsAsync(searchBar.Text);
    }

    // Sarcina 1: filtrăm listele la fiecare modificare a textului căutat.
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync(e.NewTextValue);
    }

    // Dacă textul este gol, afișăm toate listele.
    async Task LoadShopListsAsync(string? text)
    {
        collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(text.Trim());
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        // deselectăm elementul, ca aceeași listă să poată fi aleasă din nou
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
