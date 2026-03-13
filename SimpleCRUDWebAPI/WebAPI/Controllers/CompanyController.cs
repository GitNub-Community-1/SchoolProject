using Microsoft.AspNetCore.Mvc;
using WebAPI.Entities;
using WebAPI.Responses;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("/api/Companies/")]
    public class CompanyController(ICompanyService companyService) : ControllerBase
    {
        private readonly ICompanyService _companyService = companyService;

        [HttpGet]
        public List<Company> GetCompanies()
        {
            return _companyService.GetCompanies();
        }
        [HttpGet("{companyId:int}")]
        public Response<Company?> GetCompanyById(int companyId)
        {
            return _companyService.GetCompanyById(companyId);
        }
        [HttpPost]
        public Response<string> Add(Company model)
        {
            return _companyService.Add(model);
        }
        [HttpPut]
        public Response<string> Update(Company model)
        {
            return _companyService.Update(model);
        }
        [HttpDelete("{companyId:int}")]
        public Response<string> Delete(int companyId)
        {
            return _companyService.Delete(companyId);
        }
    }
}
