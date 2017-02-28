using ManufacturingInformationSystem.Entities.DTOModel;
using ManufacturingInformationSystem.Entities.Model;
using Repository.Pattern.DataContext;
using Repository.Pattern.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Pattern.Ef6.Repositories
{
    public class StoredProcedureRepository : IStoredProcedureRepository
    {
        private readonly IDataContextAsync _context;
        public StoredProcedureRepository(IDataContextAsync context)
        {
            this._context = context;
        }
        public List<UserProfileDTO> GetUserProfile(Guid UserId)
        {
            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "GetUserProfile";

            var parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter()
            {
                ParameterName = "UserId",
                Value = UserId
            });

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<UserProfileDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }

        }

        public List<UserManagementDTO> UserManagement_ListOfUsers(Guid userId)
        {

            var dbContext = this._context as DbContext;
            var cmd = dbContext.Database.Connection.CreateCommand();
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "UserManagement_ListOfUsers";

            var parameters = new List<SqlParameter>();

            DataTable _dtDealerCode = new DataTable() { Columns = { "StringValue" } };

            //parameters.Add(new SqlParameter()
            //{
            //    ParameterName = "userId",
            //    Value = userId
            //});

            cmd.Parameters.AddRange(parameters.ToArray());

            dbContext.Database.Connection.Open();
            using (var reader = cmd.ExecuteReader())
            {
                var result = ((IObjectContextAdapter)dbContext).ObjectContext.Translate<UserManagementDTO>(reader).ToList();
                dbContext.Database.Connection.Close();
                return result;
            }
        }
    }
}
