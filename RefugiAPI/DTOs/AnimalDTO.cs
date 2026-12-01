using System.ComponentModel.DataAnnotations;
using RefugiAPI.Models;

namespace RefugiAPI.DTOs;

public class AnimalDTO
{
    [Required, MaxLength(50)] public string Nom { get; set; }
    [Required] public string Especie { get; set; }
    public bool EsFemella { get; set; }
    public DateTime DataNaixement { get; set; }
    [Range(0.1, 100)] public double Pes { get; set; }
    [StringLength(15, MinimumLength = 15)] public string CodiXip { get; set; }
}