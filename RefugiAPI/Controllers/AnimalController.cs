using Microsoft.AspNetCore.Mvc;
using RefugiAPI.Models;
using RefugiAPI.Services;

namespace RefugiAPI.Controllers;

[ApiController]
[Route("api/animals")]
public class AnimalController : ControllerBase
{
    private readonly AnimalService _animalService;
 
    public AnimalController(AnimalService animalService)
    {
        _animalService = animalService;
    }
 
    [HttpGet("")]
    public async Task<IActionResult> GetAnimals()
    {
        return await _animalService.GetAnimals();
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAnimal(int id)
    {
        return await _animalService.GetAnimal(id);
    }
    
    [HttpGet("disponibles/{especie}")]
    public async Task<IActionResult> GetDisponibles(string especie)
    {
        return await _animalService.GetDisponibles(especie);
    } 
    
    [HttpGet("xip/{codi}")]
    public async Task<IActionResult> GetByCodi(string codi)
    {
        return await _animalService.GetByCodi(codi);
    }
    
    [HttpGet("cerca")]
    public async Task<IActionResult> GetByName([FromQuery] string text)
    {
        return await _animalService.GetByName(text);
    }
}