using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationApi.Dtos
{
    public class InschrijvingDto
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "StudentId is verplicht")]
        public int StudentId { get; set; }
        public string StudentNaam { get; set; } = string.Empty;
        [Required(ErrorMessage = "CursusId is verplicht")]
        public int CursusId { get; set; }
        public string CursusNaam { get; set; } = string.Empty;
        public bool IsWaitingList { get; set; }
    }
}