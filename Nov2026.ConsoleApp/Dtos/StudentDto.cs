using System;

namespace Nov2026.ConsoleApp.Dtos;

public class StudentDto
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string? Address { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? MobileNo { get; set; }

    public string? Email { get; set; }

    public string? FatherName { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime? ModifiedDateTime { get; set; }

    public string? ModifiedBy { get; set; }

    public bool DeleteFlag { get; set; }
}
