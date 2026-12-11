using SQLite;
using MesarosDavidLab7.Models;

namespace MesarosDavidLab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;

    // Creează conexiunea și tabelul la prima utilizare.
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await database.CreateTableAsync<ShopList>();
        return database;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    // Sarcina 1: listele a căror descriere conține textul căutat,
    // ordonate descrescător după dată.
    // Contains devine instr() în SQL, care face diferența între litere mari
    // și mici; comparăm ambele texte cu litere mici, ca „lidl” să găsească „Lidl”.
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();
        var search = text.ToLower();
        return await db.Table<ShopList>()
                       .Where(s => s.Description.ToLower().Contains(search))
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .Where(s => s.ID == id)
                       .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return slist.ID != 0
            ? await db.UpdateAsync(slist)
            : await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(slist);
    }
}
