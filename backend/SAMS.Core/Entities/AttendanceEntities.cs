using SAMS.Core.Enums;

namespace SAMS.Core.Entities;

public sealed class AttendanceSession
{
    public int AttendanceSessionId { get; set; }
    public int ScheduleId { get; set; }
    public int InstructorId { get; set; }
    public DateOnly SessionDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public SessionStatus SessionStatus { get; set; } = SessionStatus.Open;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public sealed class AttendanceRecord
{
    public int AttendanceRecordId { get; set; }
    public int AttendanceSessionId { get; set; }
    public int EnrollmentId { get; set; }
    public AttendanceStatus AttendanceStatus { get; set; } = AttendanceStatus.Present;
    public string? Remarks { get; set; }
    public DateTime MarkedAt { get; set; }
}

public sealed class AttendanceChange
{
    public int AttendanceChangeId { get; set; }
    public int AttendanceRecordId { get; set; }
    public int ChangedByUserId { get; set; }
    public AttendanceStatus PreviousStatus { get; set; }
    public AttendanceStatus NewStatus { get; set; }
    public string ChangeReason { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}

