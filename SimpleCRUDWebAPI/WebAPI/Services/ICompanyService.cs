using WebAPI.Entities;
using WebAPI.Responses;

namespace WebAPI.Services
{
    public interface ICompanyService
    {
        List<Company> GetCompanies();
        Response<Company?> GetCompanyById(int companyId);
        Response<string> Add(Company model);
        Response<string> Update(Company model);
        Response<string> Delete(int companyId);
    }
}