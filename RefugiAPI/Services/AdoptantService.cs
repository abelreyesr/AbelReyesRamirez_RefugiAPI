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

    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        Adoptant? adoptant = await _context.Adoptants.FirstOrDefaultAsync(a => a.DNI == dni);
        if (adoptant == null)
        {
            return new NotFoundObjectResult($"No existeix l'adoptant amb dni {dni}");  // 404
        }

        Animal? animal = await _context.Animals.FirstOrDefaultAsync(a => a.Xip.Codi == codiXip);
        if (animal == null)
        {
            return new NotFoundObjectResult($"No existeix l'animal amb xip {codiXip}");  // 404
        }

        if (animal.EstaAdoptat)
        {
            return new ConflictObjectResult($"L'animal {animal.Nom} ja está adoptat");  // 409
        }

        if (animal.Especie == Especie.GOS && !adoptant.TeJardi)
        {
            return new BadRequestObjectResult($"Es necessita jardí per poder tenir un gos");  // 400
        }

        if (adoptant.Animals.Count >= 3)
        {
            return new ConflictObjectResult($"L'adoptant ja té el máxim d'animals adoptats");  // 409
        }

        animal.Adoptant = adoptant;
        animal.EstaAdoptat = true;
        animal.DataAdopcio = DateTime.Now;
        animal.Voluntaris = new List<Voluntari>();

        await _context.SaveChangesAsync();
        
        return new OkObjectResult($"{adoptant.Nom} ha adoptat a {animal.Nom}!");    //20
    }
}