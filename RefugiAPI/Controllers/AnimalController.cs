using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using RefugiAPI.DTOs;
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
    
    [HttpGet("{id:int}")]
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

    [HttpPost]
    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        return await _animalService.CrearAnimal(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteById(int id)
    {
        return await _animalService.DeleteById(id);
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> CanviarDades(int id, [FromQuery] string? nom, [FromQuery, Range(0.1, 100)] double? pes)
    {
        return await _animalService.CanviarDades(id, nom, pes);
    }
}