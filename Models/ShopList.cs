using SQLite;

namespace MesarosDavidLab7.Models;

public class ShopList
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    [MaxLength(250), Unique]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    // Sarcina 2: bugetul listei. sqlite-net adaugă automat coloana
    // în tabelul existent la apelul CreateTableAsync.
    // sqlite-net salvează decimal ca REAL (double), deci 99.99 se citește înapoi
    // ca 99.98999...; rotunjim la 2 zecimale ca valoarea să rămână exactă.
    decimal budget;
    public decimal Budget
    {
        get => budget;
        set => budget = Math.Round(value, 2);
    }
}
