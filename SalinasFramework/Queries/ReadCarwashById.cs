using Dapper;
using Domain.Models;
using Domain.Queries;
using System.Linq;

namespace SalinasFramework.Queries
{
    public class ReadCarwashById : IReadCarwashById
    {
        private readonly Repository _repository;

        public ReadCarwashById(Repository repository)
        {
            _repository = repository;
        }

        public async Task<Carwash?> ExecuteAsync(int carwashId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@CarID", carwashId);

            var result = await _repository.GetDataAsync<Carwash>("DefaultConnection", "[dbo].[GetCarwash]", parameters);
            return result?.FirstOrDefault();
        }
    }
}
