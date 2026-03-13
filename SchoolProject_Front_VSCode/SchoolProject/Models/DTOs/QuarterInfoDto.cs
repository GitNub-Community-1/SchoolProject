namespace SchoolProject.Models.DTOs;

public class QuarterInfoDto
{
    public int QuarterNumber { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public int DaysRemaining { get; set; }
}