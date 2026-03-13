using Dapper;
using WebAPI.Data;
using WebAPI.Entities;
using WebAPI.Responses;
using System.Net;

namespace WebAPI.Services
{
    public class CompanyService(ApplicationDbContext dbContext) : ICompanyService
    {
        private readonly ApplicationDbContext _dbContext = dbContext;

        public Response<string> Add(Company model)
        {
            try
            {
                using var context = _dbContext.Connection();

                var query = "Insert into Companies(Name,Description) " +
                            "values(@Name,@Description)";

                var result = context.Execute(query,
                    new
                    {
                        model.Name,
                        model.Description
                    });

                return result == 0
                    ? new Response<string>(HttpStatusCode.InternalServerError, "Company data not added !")
                    : new Response<string>(HttpStatusCode.OK, "Company data successfully added !");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
            }
        }

        public Response<string> Delete(int companyId)
        {
            try
            {
                using var context = _dbContext.Connection();

                var query = "Delete from Companies " +
                            "where id = @Id";

                var result = context.Execute(query,
                    new
                    {
                        Id = companyId
                    });

                return result == 0
                    ? new Response<string>(HttpStatusCode.InternalServerError, "Company data not deleted !")
                    : new Response<string>(HttpStatusCode.OK, "Company data successfully deleted !");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
            }
        }

        public List<Company> GetCompanies()
        {
            using var context = _dbContext.Connection();

            var query = "Select * from Companies";

            var companies = context.Query<Company>(query).ToList();

            return companies;
        }

        public Response<Company?> GetCompanyById(int companyId)
        {
            try
            {
                using var context = _dbContext.Connection();

                var query = "Select * from Companies " +
                            "where id = @Id";

                var company = context.QueryFirstOrDefault<Company>(query,
                    new
                    {
                        Id = companyId
                    });

                return company == null
                    ? new Response<Company?>(HttpStatusCode.NotFound, "Company not found !")
                    : new Response<Company?>(HttpStatusCode.NotFound, "Company found !", company);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return new Response<Company?>(HttpStatusCode.InternalServerError, "Internal Server Error");
            }
        }

        public Response<string> Update(Company model)
        {
            try
            {
                using var context = _dbContext.Connection();

                var query = "Update Companies " +
                            "SET Name = @Name,Description = @Description " +
                            $"WHERE id = @Id";

                var result = context.Execute(query, model);

                return result == 0
                    ? new Response<string>(HttpStatusCode.InternalServerError, "Company data not updated !")
                    : new Response<string>(HttpStatusCode.OK, "Company data successfully updated !");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
            }
        }
    }
}
