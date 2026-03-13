using WebAPIWithJWTAndIdentity.Response;

public interface IMainCategoryService
{
     public  Task<Response<List<MainCategoryDto>>> GetMainCategoryAsync(MainCategoryFilter filter);
     public  Task<Response<MainCategoryDto>> AddMainCategoryAsync(MainCategoryCreatDto mainCategory);
     public  Task<Response<MainCategoryDto>> UpdateAdvertisementAsync(MainCategoryDto mainCategory);
     public  Task<Response<string>> DeleteMainCategoryAsync(int id);
     public  Task<Response<MainCategoryDto>> GetMainCategoryByIdAsync(int id);
}