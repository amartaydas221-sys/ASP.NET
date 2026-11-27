using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class StudyPlanTask
{
    public int Id { get; set; }

    public int StudyPlanId { get; set; }

    public string CourseName { get; set; } = null!;

    public string DayOfWeek { get; set; } = null!;

    public string TimeSlot { get; set; } = null!;

    public string TaskDescription { get; set; } = null!;

    public bool IsCompleted { get; set; }

    public virtual StudyPlan StudyPlan { get; set; } = null!;
}
