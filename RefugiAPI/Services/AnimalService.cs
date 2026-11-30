using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RefugiAPI.Data;
using RefugiAPI.Models;

namespace RefugiAPI.Services;

public class AnimalService
{
    private readonly RefugiContext _context;
 
    public AnimalService(RefugiContext context)
    {
        _context = context;
    }
 
    public async Task<IActionResult> GetAnimal(int id)
    {
        Animal? a = await _context.Animals.FindAsync(id);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix l'animal {id}");  // 404
        }
        return new OkObjectResult(a);  // 200 + JSON
    }

    public async Task<IActionResult> GetByCodi(string codi)
    {
        Animal? a = await _context.Animals.FirstOrDefaultAsync(a => a.Xip.Codi == codi);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix l'animal amb xip {codi}");  // 404
        }
        return new OkObjectResult(a);  // 200 + JSON
    }

    public async Task<IActionResult> GetAnimals()
    {
        List<Animal> animals = await _context.Animals.ToListAsync();

        return new OkObjectResult(animals);
    }
    
    public async Task<IActionResult> GetDisponibles(string especie)
    {
        if (!Enum.TryParse(especie, true, out Especie e))
        {
            return new BadRequestObjectResult($"L'espècie {especie} no existeix");     // 400
        }

        List<Animal> animals = await _context.Animals
            .Where(a => a.Especie == e && !a.EstaAdoptat)
            .OrderBy(a => a.DataEntrada)
            .ToListAsync();

        return new OkObjectResult(animals);
    }

    public async Task<IActionResult> GetByName(string text)
    {
        if (text.Length < 2)
        {
            return new BadRequestObjectResult($"El text ha de ser de més de 2 caracters");     // 400
        }
        
        List<Animal> animals = await _context.Animals
            .Where(a => a.Nom.ToLower().Contains(text.ToLower()))
            .ToListAsync();

        return new OkObjectResult(animals);
    }
}
