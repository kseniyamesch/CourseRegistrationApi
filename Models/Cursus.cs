namespace CourseRegistrationApi.Models;
using System.ComponentModel.DataAnnotations;
public class Cursus {
    public int Id {get; set;}
    [Required(ErrorMessage = "Naam van de cursus is verplicht.")]
    public string Naam {get; set;}
    [Required]
    [Range(1, 20)]
    public int MaxStudenten { get; set; }

    [Required]
    public int HuidigAantalIngeschreven {get; set;}
    public List<Inschrijving> Inschrijvingen { get; set; } = new List<Inschrijving>();

}