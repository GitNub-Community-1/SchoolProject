using System.Net;
using Microsoft.Extensions.Caching.Memory;
using SchoolProject.Models.DTOs;
using SchoolProject.Services.Interfaces;
using WebAPIWithJWTAndIdentity.Response;

namespace SchoolProject.Services;

public class DateService : IDateService
{
    private readonly IMemoryCache _cache;
    private const string CacheKey = "date_info";
    
    // Даты каникул и четвертей (можно вынести в конфиг или БД)
    private readonly List<SchoolHoliday> _holidays = new()
    {
        // Осенние каникулы
        new() { Name = "Осенние каникулы", StartDate = new DateTime(DateTime.Now.Year, 10, 28), EndDate = new DateTime(DateTime.Now.Year, 11, 5) },
        // Зимние каникулы
        new() { Name = "Зимние каникулы", StartDate = new DateTime(DateTime.Now.Year, 12, 29), EndDate = new DateTime(DateTime.Now.Year + 1, 1, 10) },
        // Весенние каникулы
        new() { Name = "Весенние каникулы", StartDate = new DateTime(DateTime.Now.Year + 1, 3, 24), EndDate = new DateTime(DateTime.Now.Year + 1, 3, 31) },
        // Летние каникулы
        new() { Name = "Летние каникулы", StartDate = new DateTime(DateTime.Now.Year + 1, 6, 1), EndDate = new DateTime(DateTime.Now.Year + 1, 8, 31) }
    };

    public DateService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<Response<DateInfoDto>> GetCurrentDateInfoAsync()
    {
        // Кешируем на 1 час (дата меняется не часто)
        if (_cache.TryGetValue(CacheKey, out DateInfoDto? cached))
            return new Response<DateInfoDto>(HttpStatusCode.OK, "Success", cached!);

        var now = DateTime.Now;
        var schoolYear = GetSchoolYear(now);
        var quarter = GetCurrentQuarter(now);
        var (startYear, endYear) = GetCopyrightYears();

        var dto = new DateInfoDto
        {
            CurrentDate = now,
            FormattedDate = FormatDate(now),
            CurrentYear = now.Year,
            Copyright = $"{startYear}-{endYear}",
            SchoolYear = schoolYear,
            Quarter = quarter.Number,
            SchoolWeek = GetSchoolWeek(now),
            DaysUntilQuarterEnd = (quarter.EndDate - now).Days,
            DaysUntilYearEnd = GetDaysUntilYearEnd(now),
            IsHoliday = IsHolidayNow(now, out var holidayName),
            CurrentHolidayName = holidayName
        };

        // Кешируем на 1 час
        _cache.Set(CacheKey, dto, TimeSpan.FromHours(1));

        return new Response<DateInfoDto>(HttpStatusCode.OK, "Success", dto);
    }

    public async Task<Response<SchoolYearInfoDto>> GetSchoolYearInfoAsync()
    {
        var now = DateTime.Now;
        var yearStart = GetSchoolYearStart(now);
        var yearEnd = GetSchoolYearEnd(now);

        var dto = new SchoolYearInfoDto
        {
            CurrentSchoolYear = GetSchoolYear(now),
            YearStart = yearStart,
            YearEnd = yearEnd,
            Quarters = GetQuartersInfo(now),
            Holidays = GetHolidaysInfo(now)
        };

        return new Response<SchoolYearInfoDto>(HttpStatusCode.OK, "Success", dto);
    }

    public async Task<Response<List<HolidayDto>>> GetUpcomingHolidaysAsync(int days = 30)
    {
        var now = DateTime.Now;
        var upcoming = _holidays
            .Select(h => new HolidayDto
            {
                Name = h.Name,
                StartDate = h.StartDate,
                EndDate = h.EndDate,
                IsActive = now >= h.StartDate && now <= h.EndDate,
                DaysUntil = (h.StartDate - now).Days,
                Status = GetHolidayStatus(h, now)
            })
            .Where(h => h.DaysUntil <= days || h.IsActive)
            .OrderBy(h => h.IsActive ? 0 : h.DaysUntil)
            .ToList();

        return new Response<List<HolidayDto>>(HttpStatusCode.OK, "Success", upcoming);
    }

    public async Task<Response<DateTime>> GetServerTimeAsync()
    {
        return new Response<DateTime>(HttpStatusCode.OK, "Success", DateTime.Now);
    }

    // ==================== ПРИВАТНЫЕ МЕТОДЫ ====================

    private string FormatDate(DateTime date)
    {
        string[] months = { "января", "февраля", "марта", "апреля", "мая", "июня",
                           "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        
        string[] days = { "воскресенье", "понедельник", "вторник", "среда", 
                         "четверг", "пятница", "суббота" };

        return $"{date.Day} {months[date.Month - 1]} {date.Year}, {days[(int)date.DayOfWeek]}";
    }

    private (int startYear, int endYear) GetCopyrightYears()
    {
        var now = DateTime.Now;
        // Если сейчас июнь или позже - следующий год уже в копирайте
        if (now.Month >= 6)
            return (now.Year, now.Year + 1);
        else
            return (now.Year - 1, now.Year);
    }

    private string GetSchoolYear(DateTime date)
    {
        // Учебный год начинается в сентябре
        if (date.Month >= 9)
            return $"{date.Year}-{date.Year + 1}";
        else
            return $"{date.Year - 1}-{date.Year}";
    }

    private (int Number, DateTime StartDate, DateTime EndDate) GetCurrentQuarter(DateTime date)
    {
        var year = date.Month >= 9 ? date.Year : date.Year - 1;
        
        var quarters = new[]
        {
            new { Number = 1, Start = new DateTime(year, 9, 1), End = new DateTime(year, 10, 27) },
            new { Number = 2, Start = new DateTime(year, 11, 6), End = new DateTime(year, 12, 28) },
            new { Number = 3, Start = new DateTime(year + 1, 1, 11), End = new DateTime(year + 1, 3, 23) },
            new { Number = 4, Start = new DateTime(year + 1, 4, 1), End = new DateTime(year + 1, 5, 31) }
        };

        var current = quarters.FirstOrDefault(q => date >= q.Start && date <= q.End);
        
        if (current != null)
            return (current.Number, current.Start, current.End);

        // Если каникулы - определяем следующую четверть
        if (date < quarters[0].Start) return (1, quarters[0].Start, quarters[0].End);
        if (date > quarters[0].End && date < quarters[1].Start) return (2, quarters[1].Start, quarters[1].End);
        if (date > quarters[1].End && date < quarters[2].Start) return (3, quarters[2].Start, quarters[2].End);
        if (date > quarters[2].End && date < quarters[3].Start) return (4, quarters[3].Start, quarters[3].End);
        
        return (1, quarters[0].Start, quarters[0].End); // fallback
    }

    private int GetSchoolWeek(DateTime date)
    {
        var startDate = GetSchoolYearStart(date);
        var daysDiff = (date - startDate).Days;
        return (daysDiff / 7) + 1;
    }

    private DateTime GetSchoolYearStart(DateTime date)
    {
        var year = date.Month >= 9 ? date.Year : date.Year - 1;
        return new DateTime(year, 9, 1);
    }

    private DateTime GetSchoolYearEnd(DateTime date)
    {
        var year = date.Month >= 9 ? date.Year + 1 : date.Year;
        return new DateTime(year, 8, 31);
    }

    private int GetDaysUntilYearEnd(DateTime date)
    {
        var endDate = GetSchoolYearEnd(date);
        return (endDate - date).Days;
    }

    private bool IsHolidayNow(DateTime date, out string? holidayName)
    {
        var holiday = _holidays.FirstOrDefault(h => date >= h.StartDate && date <= h.EndDate);
        holidayName = holiday?.Name;
        return holiday != null;
    }

    private List<QuarterInfoDto> GetQuartersInfo(DateTime now)
    {
        var year = now.Month >= 9 ? now.Year : now.Year - 1;
        
        return new List<QuarterInfoDto>
        {
            new() { 
                QuarterNumber = 1, 
                StartDate = new DateTime(year, 9, 1), 
                EndDate = new DateTime(year, 10, 27),
                IsCurrent = IsCurrentQuarter(now, 1, year),
                DaysRemaining = GetDaysRemaining(now, new DateTime(year, 10, 27))
            },
            new() { 
                QuarterNumber = 2, 
                StartDate = new DateTime(year, 11, 6), 
                EndDate = new DateTime(year, 12, 28),
                IsCurrent = IsCurrentQuarter(now, 2, year),
                DaysRemaining = GetDaysRemaining(now, new DateTime(year, 12, 28))
            },
            new() { 
                QuarterNumber = 3, 
                StartDate = new DateTime(year + 1, 1, 11), 
                EndDate = new DateTime(year + 1, 3, 23),
                IsCurrent = IsCurrentQuarter(now, 3, year),
                DaysRemaining = GetDaysRemaining(now, new DateTime(year + 1, 3, 23))
            },
            new() { 
                QuarterNumber = 4, 
                StartDate = new DateTime(year + 1, 4, 1), 
                EndDate = new DateTime(year + 1, 5, 31),
                IsCurrent = IsCurrentQuarter(now, 4, year),
                DaysRemaining = GetDaysRemaining(now, new DateTime(year + 1, 5, 31))
            }
        };
    }

    private bool IsCurrentQuarter(DateTime now, int quarter, int year)
    {
        var current = GetCurrentQuarter(now);
        return current.Number == quarter;
    }

    private int GetDaysRemaining(DateTime now, DateTime endDate)
    {
        return (endDate - now).Days > 0 ? (endDate - now).Days : 0;
    }

    private List<HolidayDto> GetHolidaysInfo(DateTime now)
    {
        return _holidays.Select(h => new HolidayDto
        {
            Name = h.Name,
            StartDate = h.StartDate,
            EndDate = h.EndDate,
            IsActive = now >= h.StartDate && now <= h.EndDate,
            DaysUntil = (h.StartDate - now).Days,
            Status = GetHolidayStatus(h, now)
        }).ToList();
    }

    private string GetHolidayStatus(SchoolHoliday holiday, DateTime now)
    {
        if (now >= holiday.StartDate && now <= holiday.EndDate)
            return "Идёт";
        if (now < holiday.StartDate)
            return "Скоро";
        return "Завершены";
    }

    // Внутренний класс для каникул
    private class SchoolHoliday
    {
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}