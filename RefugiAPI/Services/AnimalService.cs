using Microsoft.AspNetCore.Mvc;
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
        Animal? p = await _context.Animals.FindAsync(id);
        if (p == null)
        {
            return new NotFoundObjectResult($"No existeix l'animal {id}");  // 404
        }
        return new OkObjectResult(p);  // 200 + JSON
    }

    public async Task<IActionResult> GetAnimals()
    {
        List<Animal> animals = _context.Animals.ToList();

        return new OkObjectResult(animals);
    }
}
