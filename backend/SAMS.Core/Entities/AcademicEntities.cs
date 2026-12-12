namespace SAMS.Core.Entities;

public sealed class College
{
    public int CollegeId { get; set; }
    public string CollegeCode { get; set; } = string.Empty;
    public string CollegeName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public sealed class Department
{
    public int DepartmentId { get; set; }
    public int CollegeId { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public sealed class AcademicYear
{
    public int AcademicYearId { get; set; }
    public string YearName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public sealed class Semester
{
    public int SemesterId { get; set; }
    public int AcademicYearId { get; set; }
    public int DepartmentId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class Batch
{
    public int BatchId { get; set; }
    public int DepartmentId { get; set; }
    public int AcademicYearId { get; set; }
    public string BatchName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public sealed class Section
{
    public int SectionId { get; set; }
    public int BatchId { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

