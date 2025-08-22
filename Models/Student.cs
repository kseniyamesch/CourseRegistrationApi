using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationApi.Models;

public class Student {
    public int Id {get; set;}
    [Required(ErrorMessage = "Naam is verplicht.")]
    public string Naam {get; set;}
    [Required(ErrorMessage = "Voornaam is verplicht.")]
    public string Voornaam {get; set;}
    [Required(ErrorMessage = "Geboortedatum is verplicht.")]
    public DateOnly Geboortedatum {get; set;}
    public List<Inschrijving> Inschrijvingen { get; set; } = new List<Inschrijving>();
}