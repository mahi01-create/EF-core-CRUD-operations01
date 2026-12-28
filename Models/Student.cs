using System;
using System.ComponentModel.DataAnnotations;

namespace AspNetCoreCrudDemo.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Student Name")]
        public required string Name { get; set; }

        [Required]
        [Display(Name = "Enrollment No")]
        public required string EnrollmentNo { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Course { get; set; }
    }
}