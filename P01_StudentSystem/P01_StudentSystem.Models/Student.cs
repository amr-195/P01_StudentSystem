using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models

{
       public class Student
    {
        [Key]   
        public int StudentId { get; set; }
        [Required]
        [MaxLength(100)]
        [Unicode(true)]
        public string Name { get; set; }
        [MaxLength(10)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }
        [Required]
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }

        public List<Course> Courses { get; set; }
        public List <HomeWork> HomeWorks { get; set; }

    }
}
