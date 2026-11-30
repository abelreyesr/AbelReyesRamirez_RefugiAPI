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
}