using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace RefugiAPI.Models;

[Index(nameof(Codi), IsUnique = true)]
public class Xip
{
    public int XipID { get; set; }
    [Required] [StringLength(15, MinimumLength = 15)] public string Codi { get; set; }
    [Required] public DateTime DataImplantacio { get; set; }
    
    [JsonIgnore] [Required] public virtual Animal Animal { get; set; }
    
    public Xip()
    {
        DataImplantacio = DateTime.Now;
    }
    
    public Xip(string codi, DateTime dataImplantacio)
    {
        Codi = codi;
        DataImplantacio = dataImplantacio;
    }

    public override string ToString()
    {
        return $"Xip {XipID}: [Codi = {Codi}, DataImplantacio = {DataImplantacio}]";
    }
}