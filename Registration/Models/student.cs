using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Registration.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Email { get; set; } = null!;

    public string PhoneNo { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public string Course { get; set; } = null!;

    [NotMapped]
    public object Photo { get; internal set; }
    public string? PhotoPath { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<StudentCourseMapping> StudentCourseMappings { get; set; } = new List<StudentCourseMapping>();
   
}
