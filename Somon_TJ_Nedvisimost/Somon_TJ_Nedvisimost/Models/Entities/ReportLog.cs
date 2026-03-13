namespace Models;

public class ReportLog : BaseEntity
{
    public DateTime DateStart {get;set;} = DateTime.UtcNow;
    public bool Finish{get;set;}
    public string ResultDescription {get;set;}
}