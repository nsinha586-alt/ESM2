
using ESM.Application.DTOs;
using ESM.Application.Events;
using ESM.Application.Interfaces;
using ESM.Business.Entities;

namespace ESM.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ICacheService _cacheService;
        private readonly IStudentEventPublisher _eventPublisher;

        private const string StudentsCacheKey = "students:all";

        public StudentService(
            IStudentRepository repository,
            ICacheService cacheService,
            IStudentEventPublisher eventPublisher   )
        {
            _repository = repository;
            _cacheService = cacheService;
            _eventPublisher = eventPublisher;
        }

        public async Task<int> AddAsync(Student student)
        {
            var result = await _repository.AddAsync(student);

            if (result > 0)
            {
                await _cacheService.RemoveAsync("students:all");

                var studentEvent = new StudentRegisteredEvent
                {
                    StudentId = student.Id > 0 ? student.Id : result,
                    FullName = student.FullName,
                    Email = student.Email
                };

                await _eventPublisher.PublishStudentRegisteredAsync(
                    studentEvent);
            }

            return result;
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<Student>> GetAllAsync()
        {
            // 1. Check Redis cache
            var cachedStudents =
                await _cacheService.GetAsync<List<Student>>(StudentsCacheKey);

            if (cachedStudents != null)
                return cachedStudents;

            // 2. Cache miss: fetch from database
            var students = await _repository.GetAllAsync();

            // 3. Store result in Redis for 5 minutes
            await _cacheService.SetAsync(
                StudentsCacheKey,
                students,
                TimeSpan.FromMinutes(5));

            return students;
        }

        public async Task<bool> UpdateAsync(Student student)
        {
            var result = await _repository.UpdateAsync(student);

            if (result)
                await _cacheService.RemoveAsync(StudentsCacheKey);

            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);

            if (result)
                await _cacheService.RemoveAsync(StudentsCacheKey);

            return result;
        }

        public async Task<PagedResult<Student>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string? sortBy,
            bool descending)
        {
            return await _repository.GetPagedAsync(
                pageNumber,
                pageSize,
                search,
                sortBy,
                descending);
        }
    }
}
