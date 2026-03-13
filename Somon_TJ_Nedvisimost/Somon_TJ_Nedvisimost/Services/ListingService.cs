using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Models;
using Somon_TJ_Nedvisimost.Data;
using WebAPIWithJWTAndIdentity.Response;

public class ListingService(ApplicationDbContext context, IMapper mapper, IMemoryCache memoryCache) : IListingService
{
    public async Task<Response<ListingDto>> AddListingAsync(ListingCreatDto listing, int currentUserId)
    {
        var ad = mapper.Map<Listing>(listing);
        ad.UserId = currentUserId; 
        ad.CreatedAt = DateTime.UtcNow;

        context.Listings.Add(ad);
        await context.SaveChangesAsync();

        var result = mapper.Map<ListingDto>(ad);
        memoryCache.Remove("listing_list");

        return new Response<ListingDto>(HttpStatusCode.Created, "Listing created successfully!", result);
    }

    public async Task<Response<string>> DeleteListingAsync(int id, int currentUserId)
    {
        var listing = await context.Listings.FindAsync(id);
        if (listing == null)
            return new Response<string>(HttpStatusCode.NotFound, "Listing not found");

        if (listing.UserId != currentUserId)
            return new Response<string>(HttpStatusCode.Forbidden, "You cannot delete someone else's listing");

        context.Listings.Remove(listing);
        await context.SaveChangesAsync();

        memoryCache.Remove($"listing_{id}");
        memoryCache.Remove("listing_list");

        return new Response<string>(HttpStatusCode.OK, "Listing deleted successfully!");
    }

    public async Task<Response<List<ListingDto>>> GetListingAsync(ListingFilterDto filter)
    {
        const string cacheKey = "listing_list";

        if (memoryCache.TryGetValue(cacheKey, out Response<List<ListingDto>>? cachedResponse))
        {
            return cachedResponse!;
        }

        var query = context.Listings.AsQueryable();

        if (filter.Id.HasValue)
            query = query.Where(x => x.Id == filter.Id.Value);
        if (!string.IsNullOrEmpty(filter.City))
            query = query.Where(x => x.City.Contains(filter.City));
        if (!string.IsNullOrEmpty(filter.District))
            query = query.Where(x => x.District.Contains(filter.District));
        if (filter.PriceFrom.HasValue)
            query = query.Where(l => l.Price >= filter.PriceFrom.Value);
        if (filter.PriceTo.HasValue)
            query = query.Where(l => l.Price <= filter.PriceTo.Value);
        if (filter.Currency.HasValue)
            query = query.Where(l => l.Currency == filter.Currency.Value);
        if (filter.Rooms.HasValue)
            query = query.Where(l => l.Rooms == filter.Rooms.Value);
        if (filter.Floor.HasValue)
            query = query.Where(l => l.Floor == filter.Floor.Value);
        if (filter.AreaSqm.HasValue)
            query = query.Where(l => l.AreaSqm == filter.AreaSqm.Value);
        if (filter.Condition.HasValue)
            query = query.Where(l => l.Condition == filter.Condition.Value);
        if (filter.BuildingType.HasValue)
            query = query.Where(l => l.BuildingType == filter.BuildingType.Value);
        if (filter.IsVip.HasValue)
            query = query.Where(l => l.IsVip == filter.IsVip.Value);
        if (filter.CreatedFrom.HasValue)
            query = query.Where(l => l.CreatedAt >= filter.CreatedFrom.Value);
        if (filter.CreatedTo.HasValue)
            query = query.Where(l => l.CreatedAt <= filter.CreatedTo.Value);

        var listing = await query.ToListAsync();
        var result = mapper.Map<List<ListingDto>>(listing);

        var response = new Response<List<ListingDto>>
        {
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Listing retrieved successfully!",
            Data = result
        };

        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(10));
        memoryCache.Set(cacheKey, response, cacheEntryOptions);

        return response;
    }

    public async Task<Response<ListingDto>> GetListingByIdAsync(int id)
    {
        string cacheKey = $"listing_{id}";

        if (memoryCache.TryGetValue(cacheKey, out Response<ListingDto>? cachedResponse))
        {
            return cachedResponse!;
        }

        var listing = await context.Listings.FirstOrDefaultAsync(a => a.Id == id);
        if (listing == null)
            return new Response<ListingDto>(HttpStatusCode.NotFound, "Listing not found");

        var result = mapper.Map<ListingDto>(listing);
        var response = new Response<ListingDto>(HttpStatusCode.OK, "Listing retrieved successfully!", result);

        var cacheEntryOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
        memoryCache.Set(cacheKey, response, cacheEntryOptions);

        return response;
    }

    public async Task<Response<ListingDto>> UpdateListingAsync(ListingDto listing, int currentUserId)
    {
        var check = await context.Listings.FindAsync(listing.Id);
        if (check == null)
            return new Response<ListingDto>(HttpStatusCode.NotFound, "Listing not found");

        if (check.UserId != currentUserId)
            return new Response<ListingDto>(HttpStatusCode.Forbidden, "You cannot update someone else's listing");

        check.SubcategoryId = listing.SubcategoryId;
        check.Title = listing.Title;
        check.Description = listing.Description;
        check.Condition = listing.Condition;
        check.BuildingType = listing.BuildingType;
        check.Price = listing.Price;
        check.Currency = listing.Currency;
        check.City = listing.City;
        check.District = listing.District;
        check.Rooms = listing.Rooms;
        check.Floor = listing.Floor;
        check.AreaSqm = listing.AreaSqm;
        check.CreatedAt = listing.CreatedAt;
        check.IsVip = listing.IsVip;

        await context.SaveChangesAsync();

        var result = mapper.Map<ListingDto>(check);

        memoryCache.Remove($"listing_{listing.Id}");
        memoryCache.Remove("listing_list");

        return new Response<ListingDto>(HttpStatusCode.OK, "Listing updated successfully!", result);
    }
}
