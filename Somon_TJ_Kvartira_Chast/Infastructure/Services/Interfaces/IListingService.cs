using WebAPIWithJWTAndIdentity.Response;

public interface IListingService
{
     public  Task<Response<List<ListingDto>>> GetListingAsync(ListingFilterDto filter);
     public  Task<Response<ListingDto>> AddListingAsync(ListingCreatDto listing, int currentuser);
     public  Task<Response<ListingDto>> UpdateListingAsync(ListingDto listing, int currentuser);
     public  Task<Response<string>> DeleteListingAsync(int id, int currentuser);
     public  Task<Response<ListingDto>> GetListingByIdAsync(int id);
}