using Microsoft.AspNetCore.Mvc;
using RefugiAPI.Models;
using RefugiAPI.Services;

namespace RefugiAPI.Controllers;

[ApiController]
[Route("api/adoptants")]
public class AdoptantController : ControllerBase
{
    private readonly AdoptantService _adoptantService;
 
    public AdoptantController(AdoptantService adoptantService)
    {
        _adoptantService = adoptantService;
    }
 
    [HttpGet("{dni}/animals")]
    public async Task<IActionResult> GetDisponibles(string dni)
    {
        return await _adoptantService.GetAnimals(dni);
    }

    [HttpPut("{dni}/adopta/{codiXip}")]
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        return await _adoptantService.Adoptar(dni, codiXip);
    }
}