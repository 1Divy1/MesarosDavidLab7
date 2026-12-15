using System.Globalization;
using MesarosDavidLab7.Data;
using MesarosDavidLab7.Models;

namespace MesarosDavidLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    // Primește parametrii transmiși prin GoToAsync
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        // Sarcina 2: bugetul trebuie să fie un număr pozitiv.
        // Citim textul din Entry: dacă textul nu este un număr, binding-ul
        // nu actualizează proprietatea Budget, care ar păstra valoarea veche.
        if (!TryParseBudget(budgetEntry.Text, out var budget) || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid",
                "Introduceți un buget pozitiv (de exemplu 150,50).", "OK");
            return;
        }
        slist.Budget = budget;

        slist.Date = DateTime.Now;
        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (DuplicateDescriptionException ex)
        {
            // Sarcina 2: serviciul a răspuns cu 409 Conflict
            await DisplayAlertAsync("Descriere duplicată", ex.Message, "OK");
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Lista nu a putut fi salvată: {ex.Message}", "OK");
        }
    }

    // Acceptă atât formatul local (ex. 150,50), cât și punctul zecimal (150.50).
    static bool TryParseBudget(string? text, out decimal budget) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out budget) ||
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out budget);

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        // o listă nouă, nesalvată (ID = 0), nu există încă în baza de date
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;

            try
            {
                await service.DeleteShopListAsync(slist);
            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync("Eroare",
                    $"Lista nu a putut fi ștearsă: {ex.Message}", "OK");
                return;
            }
        }
        await Shell.Current.GoToAsync("..");
    }
}
