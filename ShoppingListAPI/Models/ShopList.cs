using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ShoppingListAPI.Models;

public class ShopList
{
    public int ID { get; set; }

    [Required, StringLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    // Laborator 7, Sarcina 2: bugetul listei, un număr pozitiv cu 2 zecimale.
    // [Range] este verificat automat, ca [Required]: un buget <= 0 primește 400 Bad Request.
    [Range(0.01, double.MaxValue)]
    [Precision(18, 2)]
    public decimal Budget { get; set; }
}
