using Dapper;
using Microsoft.Data.SqlClient;
using MstStateAPI.Models;
using MstStateAPI.Repository.Interface;
using System.Data;

namespace MstStateAPI.Repository
{
    public class MstStateRepository: IMstStateRepository
    {
        private readonly string _connectionString;

        public MstStateRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<MstState>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<MstState>("spGetAllStates", commandType: CommandType.StoredProcedure);
        }

        public async Task<MstState> GetByIdAsync(long id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<MstState>("spGetStateByID", new { Id = id }, commandType: CommandType.StoredProcedure);
        }

        public async Task<long> AddAsync(MstState state)
        {
            using var connection = new SqlConnection(_connectionString);
            var parms = new
            {
                state.StateCode,
                state.State,
                state.CountryCode,
                state.CersaiStateCode,
                state.ActiveFlag,
                CreatedBy = state.CreatedBy
            };
            return await connection.ExecuteScalarAsync<long>("spAddState", parms, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> UpdateAsync(MstState state)
        {
            using var connection = new SqlConnection(_connectionString);
            var parms = new
            {
                state.ID,
                state.StateCode,
                state.State,
                state.CountryCode,
                state.CersaiStateCode,
                state.ActiveFlag,
                ModifiedBy = state.ModifiedBy
            };

            return await connection.ExecuteAsync("spUpdateState", parms, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteAsync(long id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync("spDeleteState", new { Id = id }, commandType: CommandType.StoredProcedure);
        }
    }
}
