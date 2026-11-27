using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class StudyPlan
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Semester { get; set; } = null!;

    public int DailyStudyHours { get; set; }

    public string GoalDescription { get; set; } = null!;

    public DateTime ExaminationDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<StudyPlanTask> StudyPlanTasks { get; set; } = new List<StudyPlanTask>();

    public virtual User User { get; set; } = null!;
}
