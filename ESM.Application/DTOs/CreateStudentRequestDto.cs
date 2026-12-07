
using System.ComponentModel.DataAnnotations;

namespace ESM.Application.DTOs;

public class CreateStudentRequestDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }
}
