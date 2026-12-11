using System.Globalization;
using SQLite;
using MesarosDavidLab7.Data;
using MesarosDavidLab7.Models;

namespace MesarosDavidLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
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
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            // descrierea trebuie să fie unică (atributul [Unique])
            await DisplayAlertAsync("Eroare",
                "Există deja o listă cu această descriere.", "OK");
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

            await database.DeleteShopListAsync(slist);
        }
        await Shell.Current.GoToAsync("..");
    }
}
