using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RefugiAPI.Data;
using RefugiAPI.DTOs;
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

    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        // si el DTO no compleix les anotacions, el controller ja retorna 400 sol
        if (await _context.Animals.AnyAsync(a => a.Xip.Codi == dto.CodiXip))
        {
            return new ConflictObjectResult($"Ja hi ha un animal amb el xip {dto.CodiXip}");  // 409
        }

        if (!Enum.TryParse(dto.Especie, true, out Especie especie))
        {
            return new BadRequestObjectResult($"L'espècie {dto.Especie} no existeix");     // 400
        }

        Animal nou = new Animal
        {
            Nom = dto.Nom,
            Especie = especie,
            EsFemella = dto.EsFemella,
            DataNaixement = dto.DataNaixement,
            Pes = dto.Pes,
            Xip = new Xip{Codi = dto.CodiXip}
        };
        _context.Animals.Add(nou);
        await _context.SaveChangesAsync();
        return new ObjectResult(nou) { StatusCode = 201 };                        // 201
    }

    public async Task<IActionResult> DeleteById(int id)
    {
        Animal? a = await _context.Animals.FindAsync(id);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix cap animal amb l'id {id}");  // 404
        }
        if (a.EstaAdoptat)
        {
            return new ConflictObjectResult("No es pot esborrar un animal que estigui adoptat");  // 409
        }
        if (a.Cries.Count > 0)
        {
            return new ConflictObjectResult("No es pot esborrar un animal que tingui cries");  // 409
        }
        _context.Animals.Remove(a);
        _context.Xips.Remove(a.Xip);
        await _context.SaveChangesAsync();             // sense això retorna 204 però no esborra
        return new NoContentResult();                  // 204, sense body
    }

    public async Task<IActionResult> CanviarDades(int id, string? nom, double? pes)
    {
        Animal? a = await _context.Animals.FindAsync(id);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix l'animal {id}");  // 404
        }

        if (nom == null && pes == null)
        {
            return new NotFoundObjectResult($"No s'ha assignat cap parametre");  // 404
        }
        
        if (nom != null)
        {
            a.Nom = nom;
        }

        if (pes != null)
        {
            a.Pes = (double)pes;
        }

        await _context.SaveChangesAsync();
        
        return new OkObjectResult(a);  // 200 + JSON
    }
}
