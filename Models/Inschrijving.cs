using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CourseRegistrationApi.Models
{
    public class Inschrijving
    {
        public int Id {get; set;}
        [Required]
        public int StudentId {get; set;}
        public Student Student {get; set;}
        [Required]
        public int CursusId {get; set;}
        public Cursus Cursus {get; set;}
        public bool IsWaitingList { get; set; } = false;
    }
}