
using ESM.Application.DTOs;
using ESM.Application.Mappings;
using ESM.Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ESM.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    ILogger<StudentsController> _logger;
    private readonly IValidator<CreateStudentRequestDto> _validator;
    private readonly IValidator<UpdateStudentRequestDto> _validator1;

    public StudentsController(IStudentService studentService, ILogger<StudentsController> logger, IValidator<CreateStudentRequestDto> validator, IValidator<UpdateStudentRequestDto> validator1)
    {
        _studentService = studentService;
        _logger = logger;
        _validator = validator;
        _validator1 = validator1;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _studentService.GetAllAsync();
        _logger.LogInformation("Fetching all students");
        return Ok(students.Select(x => x.ToDto()));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student == null)
            return NotFound();

        return Ok(student.ToDto());
    }

    [HttpPost]
    public async Task<IActionResult> Add(CreateStudentRequestDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(x => new
            {
                Field = x.PropertyName,
                Error = x.ErrorMessage
            }));
        }

        var student = dto.ToEntity();
        var id = await _studentService.AddAsync(student);
        _logger.LogInformation("Student created successfully. StudentId: {Id}", id);
        return CreatedAtAction(
            nameof(GetById),
            new { id },
            student.ToDto());
    }

    //[HttpPut("{id}")]
    //public async Task<IActionResult> Update(
    //    int id, UpdateStudentRequestDto dto)
    //{
    //    var existing = await _studentService.GetByIdAsync(id);

    //    if (existing == null)
    //        return NotFound();

    //    var student = dto.ToEntity(id);
    //    var result = await _studentService.UpdateAsync(student);

    //    return result ? NoContent() : NotFound();
    //}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id, UpdateStudentRequestDto dto)
    {
        var validation = await _validator1.ValidateAsync(dto);

        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(x => new
            {
                Field = x.PropertyName,
                Error = x.ErrorMessage
            }));

        var existing = await _studentService.GetByIdAsync(id);

        if (existing == null)
            return NotFound();

        var student = dto.ToEntity(id);
        var result = await _studentService.UpdateAsync(student);

        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _studentService.DeleteAsync(id);

        return result ? NoContent() : NotFound();
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        int pageNumber = 1,
        int pageSize = 10,
        string? search = null,
        string? sortBy = "id",
        bool descending = false)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest("Invalid pagination parameters.");

        var result = await _studentService.GetPagedAsync(
            pageNumber, pageSize, search, sortBy, descending);

        return Ok(new PagedResult<StudentResponseDto>
        {
            Data = result.Data.Select(x => x.ToDto()).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        });
    }
    [HttpGet("admin-only")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok("Welcome Admin! You have access.");
    }

}
