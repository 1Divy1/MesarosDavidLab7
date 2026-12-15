using System.Net;
using System.Net.Http.Json;
using MesarosDavidLab7.Models;

namespace MesarosDavidLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET api/shoplists → 200 OK + listele in format JSON
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists") ?? [];
    }

    // Sarcina 1: GET api/shoplists/search?text=... → 200 OK + listele găsite
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        // textul este codificat, ca un text cu spații sau caractere ca & să ajungă corect
        return await client.GetFromJsonAsync<List<ShopList>>(
                   $"api/shoplists/search?text={Uri.EscapeDataString(text)}") ?? [];
    }

    // lista noua (ID = 0) → POST; lista existenta → PUT
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        // Sarcina 2: 409 Conflict → există deja o listă cu această descriere.
        // Serviciul nu afișează mesaje; aruncă o excepție, tratată de pagina ListPage.
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            string message = await response.Content.ReadAsStringAsync();
            throw new DuplicateDescriptionException(string.IsNullOrWhiteSpace(message)
                ? "Există deja o listă cu această descriere."
                : message);
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE api/shoplists/{id} → 204 No Content
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = await client.DeleteAsync($"api/shoplists/{slist.ID}");
        response.EnsureSuccessStatusCode();
    }
}
