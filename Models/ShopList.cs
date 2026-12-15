namespace MesarosDavidLab7.Models;

// Laborator 8: atributele SQLite au fost eliminate; datele sunt salvate pe server.
// Proprietățile au aceleași nume ca modelul din ShoppingListAPI.
public class ShopList
{
    public int ID { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    // Laborator 7, Sarcina 2: bugetul listei (păstrat și în Laboratorul 8).
    public decimal Budget { get; set; }
}
