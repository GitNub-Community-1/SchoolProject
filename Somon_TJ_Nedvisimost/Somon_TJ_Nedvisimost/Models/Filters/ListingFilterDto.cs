public class ListingFilterDto
{
    public int? Id{get;set;}
    // public RealEstateSection? Section { get; set; }
    // public RealEstateCategory? Category { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }

    public decimal? PriceFrom { get; set; }
    public decimal? PriceTo { get; set; }
    public CurrencyType? Currency { get; set; }

    public int? Rooms { get; set; }
    public int? Floor { get; set; }
    public decimal? AreaSqm { get; set; }

    public Condition? Condition { get; set; }
    public BuildingType? BuildingType { get; set; }

    public bool? IsVip { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    // public bool? OnlyWithPhotos { get; set; }
    // public bool? IsActive { get; set; }
}
