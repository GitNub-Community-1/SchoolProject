namespace SchoolProject.Models.DTOs;
public class SchoolYearInfoDto
{
    public string CurrentSchoolYear { get; set; } = string.Empty;
    public DateTime YearStart { get; set; }
    public DateTime YearEnd { get; set; }
    public List<QuarterInfoDto> Quarters { get; set; } = new();
    public List<HolidayDto> Holidays { get; set; } = new();
}