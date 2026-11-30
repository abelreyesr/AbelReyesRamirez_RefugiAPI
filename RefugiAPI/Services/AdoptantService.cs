using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RefugiAPI.Data;
using RefugiAPI.Models;

namespace RefugiAPI.Services;

public class AdoptantService
{
    private readonly RefugiContext _context;
 
    public AdoptantService(RefugiContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> GetAnimals(string dni)
    {
        Adoptant? a = await _context.Adoptants.FirstOrDefaultAsync(a => a.DNI == dni);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix l'adoptant amb dni {dni}");  // 404
        }

        return new OkObjectResult(a.Animals);  // 200 + JSON
    }

}