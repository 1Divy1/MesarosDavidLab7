using MesarosDavidLab7.Models;

namespace MesarosDavidLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();

    // Sarcina 1: căutarea listelor pe server
    Task<List<ShopList>> SearchShopListsAsync(string text);

    Task SaveShopListAsync(ShopList slist);

    Task DeleteShopListAsync(ShopList slist);
}
