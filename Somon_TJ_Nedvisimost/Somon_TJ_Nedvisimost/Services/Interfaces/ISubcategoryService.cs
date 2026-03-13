using WebAPIWithJWTAndIdentity.Response;

public interface ISubcategoryService
{
     public  Task<Response<List<SubcategoryDto>>> GetSubcategoryAsync(SubcategoryFilter filter);
     public  Task<Response<SubcategoryDto>> AddSubcategoryAsync(SubcategoryCreatDto subcategory);
     public  Task<Response<SubcategoryDto>> UpdateSubcategoryAsync(SubcategoryDto subcategory);
     public  Task<Response<string>> DeleteSubcategoryAsync(int id);
     public  Task<Response<SubcategoryDto>> GetSubcategoryByIdAsync(int id);
}