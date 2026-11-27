using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class Course
{
    public int Id { get; set; }

    public string CourseCode { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string UniversityName { get; set; } = null!;

    public string DepartmentName { get; set; } = null!;

    public string Semester { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<CourseBook> CourseBooks { get; set; } = new List<CourseBook>();
}
