namespace SAMS.Core.Entities;

public sealed class Instructor
{
    public int InstructorId { get; set; }
    public int UserId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public DateOnly? HireDate { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class Course
{
    public int CourseId { get; set; }
    public int DepartmentId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public int CreditHours { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class CourseOffering
{
    public int CourseOfferingId { get; set; }
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public int SectionId { get; set; }
    public string OfferingCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public sealed class CourseOfferingInstructor
{
    public int CourseOfferingId { get; set; }
    public int InstructorId { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime AssignedAt { get; set; }
}

public sealed class ClassSchedule
{
    public int ScheduleId { get; set; }
    public int CourseOfferingId { get; set; }
    public byte DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? Room { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
}

