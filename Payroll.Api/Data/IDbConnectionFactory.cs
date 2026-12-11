using System.Data.Common;
using Npgsql;

namespace Payroll.Api.Data
{
    public interface IDbConnectionFactory
    {
        DbConnection CreateConnection();
    }
}
