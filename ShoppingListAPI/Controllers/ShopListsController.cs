using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    const string DuplicateDescriptionMessage = "Există deja o listă cu această descriere.";

    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    // GET: api/ShopLists
    // ordonate descrescător după dată, ca în Laboratorul 7
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList
                             .OrderByDescending(s => s.Date)
                             .ToListAsync();
    }

    // Sarcina 1: GET: api/ShopLists/search?text=lapte
    // Contains devine LIKE în SQL; colația implicită a SQL Server nu face
    // diferența între litere mari și mici, deci „lidl” găsește „Lidl”.
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(string text)
    {
        return await _context.ShopList
                             .Where(s => s.Description.Contains(text))
                             .OrderByDescending(s => s.Date)
                             .ToListAsync();
    }

    // GET: api/ShopLists/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList == null)
        {
            return NotFound();
        }

        return shopList;
    }

    // PUT: api/ShopLists/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int id, ShopList shopList)
    {
        if (id != shopList.ID)
        {
            return BadRequest();
        }

        // Sarcina 2: nu permitem o altă listă cu aceeași descriere
        // (lista modificată își poate păstra descrierea, deci o excludem).
        if (await _context.ShopList.AnyAsync(s => s.ID != id && s.Description == shopList.Description))
        {
            return Conflict(DuplicateDescriptionMessage);
        }

        _context.Entry(shopList).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShopListExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // POST: api/ShopLists
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shopList)
    {
        // Sarcina 2: descrierea trebuie să fie unică
        if (await _context.ShopList.AnyAsync(s => s.Description == shopList.Description))
        {
            return Conflict(DuplicateDescriptionMessage);
        }

        _context.ShopList.Add(shopList);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetShopList), new { id = shopList.ID }, shopList);
    }

    // DELETE: api/ShopLists/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);
        if (shopList == null)
        {
            return NotFound();
        }

        _context.ShopList.Remove(shopList);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShopListExists(int id)
    {
        return _context.ShopList.Any(e => e.ID == id);
    }
}
