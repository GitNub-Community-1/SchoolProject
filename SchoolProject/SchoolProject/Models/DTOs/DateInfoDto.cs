namespace SchoolProject.Models.DTOs;

public class DateInfoDto
{
    /// <summary>Текущая дата на сервере</summary>
    public DateTime CurrentDate { get; set; }
    
    /// <summary>Отформатированная дата (например: "15 марта 2026, пятница")</summary>
    public string FormattedDate { get; set; } = string.Empty;
    
    /// <summary>Текущий год (2026)</summary>
    public int CurrentYear { get; set; }
    
    /// <summary>Копирайт (например: "2024-2026")</summary>
    public string Copyright { get; set; } = string.Empty;
    
    /// <summary>Текущий учебный год (например: "2025-2026")</summary>
    public string SchoolYear { get; set; } = string.Empty;
    
    /// <summary>Номер четверти (1, 2, 3, 4)</summary>
    public int Quarter { get; set; }
    
    /// <summary>Номер недели в учебном году</summary>
    public int SchoolWeek { get; set; }
    
    /// <summary>До конца четверти (дней)</summary>
    public int DaysUntilQuarterEnd { get; set; }
    
    /// <summary>До конца учебного года (дней)</summary>
    public int DaysUntilYearEnd { get; set; }
    
    /// <summary>Каникулы ли сейчас?</summary>
    public bool IsHoliday { get; set; }
    
    /// <summary>Название текущих каникул (если есть)</summary>
    public string? CurrentHolidayName { get; set; }
}
