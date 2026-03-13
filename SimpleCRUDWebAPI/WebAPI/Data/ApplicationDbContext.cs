using Npgsql;

namespace WebAPI.Data
{
    public class ApplicationDbContext
    {
        private readonly string _connectionString ="Host=localhost;Port=5432;Database=your-db-name;User Id=postgres;Password=your-pass;";
        public NpgsqlConnection Connection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
