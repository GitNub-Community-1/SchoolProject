using TestExam.Api.DTOs;

namespace TestExam.Api.Services
{
    public interface IExamService
    {
        Task<IEnumerable<ExamDto>> GetAllAsync(string? titleFilter = null, int page = 1, int pageSize = 50);
        Task<ExamDto?> GetByIdAsync(int id);
        Task<ExamDto> CreateAsync(CreateExamDto dto);
        Task<bool> UpdateAsync(int id, CreateExamDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
