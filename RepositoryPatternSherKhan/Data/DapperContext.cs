using Microsoft.Data.SqlClient;
using System.Data;

namespace RepositoryPatternSherKhan.Data
{
    public class DapperContext
    {

        IConfiguration configuration;

        public DapperContext(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IDbConnection CreateConnection()
        {
            SqlConnection con = new SqlConnection(configuration.GetConnectionString("dbcs"));
            return con;
        }

    }
}
