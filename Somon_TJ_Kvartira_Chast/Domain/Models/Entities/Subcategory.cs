namespace Models;

public class Subcategory : BaseEntity
{
    public int MainCategoryId {get;set;}
    public MainCategory MainCategory {get;set;}

    public RealEstateSection Section {get;set;}
    public RealEstateCategory Category {get;set;}
    public string Title {get;set;}
    public List<Listing> Listings {get;set;}

}