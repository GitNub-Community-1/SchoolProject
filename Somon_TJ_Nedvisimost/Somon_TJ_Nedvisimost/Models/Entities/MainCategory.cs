namespace Models;
public class MainCategory : BaseEntity
{
    public string Name {get;set;}
    public List<Subcategory> Subcategories {get;set;}
}