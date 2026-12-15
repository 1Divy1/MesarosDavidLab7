using MesarosDavidLab7.Data;
using MesarosDavidLab7.Models;

namespace MesarosDavidLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    // numărul ultimei cereri de încărcare; vezi LoadShopListsAsync
    int loadRequest;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    // Se execută de fiecare dată când pagina devine vizibilă,
    // deci și la revenirea din pagina ListPage.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // păstrăm filtrul curent al căutării la revenirea pe pagină
        await LoadShopListsAsync(searchBar.Text);
    }

    // Sarcina 1: căutăm pe server la fiecare modificare a textului căutat.
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync(e.NewTextValue);
    }

    // Sarcina 3: tragerea în jos a listei reîncarcă listele de pe server.
    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadShopListsAsync(searchBar.Text);
        refreshView.IsRefreshing = false;
    }

    // Încarcă listele de pe server: toate, dacă textul căutat este gol,
    // altfel doar cele a căror descriere conține textul.
    async Task LoadShopListsAsync(string? text)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        // La tastare pornesc mai multe cereri, iar răspunsurile pot sosi în altă ordine.
        // Afișăm doar rezultatul ultimei cereri, ca lista să corespundă textului din SearchBar.
        int request = ++loadRequest;
        try
        {
            List<ShopList> lists = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text.Trim());

            if (request == loadRequest)
                collectionView.ItemsSource = lists;
        }
        catch (HttpRequestException ex)
        {
            if (request == loadRequest)
                await DisplayAlertAsync("Eroare",
                    $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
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
