using ESM.Application.DTOs;
using ESM.Application.Interfaces;
using ESM.Business.Entities;
using ESM.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ESM.Data.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);

            await _context.SaveChangesAsync();

            return student.Id;
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        //public async Task<bool> UpdateAsync(Student student)
        //{
        //    _context.Students.Update(student);

        //    return await _context.SaveChangesAsync() > 0;
        //}


        public async Task<bool> UpdateAsync(Student student)
        {
            var existingStudent = await _context.Students
                .FindAsync(student.Id);

            if (existingStudent == null)
                return false;

            existingStudent.FullName = student.FullName;
            existingStudent.Email = student.Email;
            existingStudent.DateOfBirth = student.DateOfBirth;
            existingStudent.IsActive = student.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return false;

            _context.Students.Remove(student);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<PagedResult<Student>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string? sortBy,
            bool descending)
        {
            var query = _context.Students.AsNoTracking().AsQueryable();

            // Filtering
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.FullName.Contains(search) ||
                    x.Email.Contains(search));
            }

            var totalRecords = await query.CountAsync();

            // Sorting
            query = sortBy?.ToLower() switch
            {
                "fullname" => descending
                    ? query.OrderByDescending(x => x.FullName)
                    : query.OrderBy(x => x.FullName),

                "email" => descending
                    ? query.OrderByDescending(x => x.Email)
                    : query.OrderBy(x => x.Email),

                _ => descending
                    ? query.OrderByDescending(x => x.Id)
                    : query.OrderBy(x => x.Id)
            };

            // Pagination
            var students = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Student>
            {
                Data = students,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords
            };
        }

    }
}