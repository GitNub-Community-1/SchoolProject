using Microsoft.EntityFrameworkCore;
using TestExam.Api.Data;
using TestExam.Api.DTOs;
using TestExam.Api.Models;

namespace TestExam.Api.Services
{
    public class ExamService : IExamService
    {
        private readonly AppDbContext _db;

        public ExamService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ExamDto> CreateAsync(CreateExamDto dto)
        {
            var exam = new Exam
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                MaxScore = dto.MaxScore
            };

            _db.Exams.Add(exam);
            await _db.SaveChangesAsync();

            return ToDto(exam);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.Exams.FindAsync(id);
            if (e == null) return false;
            _db.Exams.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ExamDto>> GetAllAsync(string? titleFilter = null, int page = 1, int pageSize = 50)
        {
            var query = _db.Exams.AsQueryable();
            if (!string.IsNullOrWhiteSpace(titleFilter))
                query = query.Where(x => x.Title.Contains(titleFilter));

            var items = await query
                .OrderByDescending(x => x.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return items.Select(ToDto);
        }

        public async Task<ExamDto?> GetByIdAsync(int id)
        {
            var e = await _db.Exams.FindAsync(id);
            return e == null ? null : ToDto(e);
        }

        public async Task<bool> UpdateAsync(int id, CreateExamDto dto)
        {
            var e = await _db.Exams.FindAsync(id);
            if (e == null) return false;
            e.Title = dto.Title;
            e.Description = dto.Description;
            e.Date = dto.Date;
            e.MaxScore = dto.MaxScore;
            await _db.SaveChangesAsync();
            return true;
        }

        private static ExamDto ToDto(Exam e) => new ExamDto
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            Date = e.Date,
            MaxScore = e.MaxScore
        };
    }
}
