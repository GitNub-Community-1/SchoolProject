using Microsoft.AspNetCore.Identity;

namespace Models;

public class User : IdentityUser<int>
{
    public string Name{get;set;}
    public string Phone { get; set; } = "default";
    public string Email {get;set;}
    public List<Listing> Listings {get;set;}
}