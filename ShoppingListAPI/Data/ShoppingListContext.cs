using Microsoft.EntityFrameworkCore;

namespace ShoppingListAPI.Data;

public class ShoppingListContext : DbContext
{
    public ShoppingListContext(DbContextOptions<ShoppingListContext> options)
        : base(options)
    {
    }

    public DbSet<ShoppingListAPI.Models.ShopList> ShopList { get; set; } = default!;
}
