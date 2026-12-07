using ESM.Application.DTOs;
using ESM.Business.Entities;

namespace ESM.Application.Interfaces
{
    public interface IStudentRepository
    {
        Task<int> AddAsync(Student student);

        Task<Student?> GetByIdAsync(int id);

        Task<List<Student>> GetAllAsync();

        Task<bool> UpdateAsync(Student student);

        Task<bool> DeleteAsync(int id);
        Task<PagedResult<Student>> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    string? sortBy,
    bool descending);
    }
}