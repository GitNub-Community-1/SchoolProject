public class ListingDto
{
    public int Id{get;set;}
    public int SubcategoryId {get;set;}
    public string Title {get;set;}
    public string Description {get;set;}
    public Condition Condition { get; set; } 
    public BuildingType BuildingType { get; set; }
    public decimal Price{get;set;}
    public CurrencyType Currency {get;set;}
    public string City {get;set;}
    public string? District {get;set;}
    public int? Rooms {get;set;}
    public int? Floor {get;set;}
    public decimal? AreaSqm {get;set;}
    public DateTime CreatedAt {get;set;}
    public bool IsVip {get;set;}
    public int UserId{get;set;}
}