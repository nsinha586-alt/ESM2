
using ESM.Application.DTOs;
using ESM.Business.Entities;

namespace ESM.Application.Mappings;

public static class StudentMapping
{
    public static Student ToEntity(this CreateStudentRequestDto dto)
    {
        return new Student
        {
            FullName = dto.FullName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth,
            IsActive = true
        };
    }

    public static Student ToEntity(
        this UpdateStudentRequestDto dto, int id)
    {
        return new Student
        {
            Id = id,
            FullName = dto.FullName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth,
            IsActive = dto.IsActive
        };
    }

    public static StudentResponseDto ToDto(this Student student)
    {
        return new StudentResponseDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth,
            IsActive = student.IsActive
        };
    }
}
