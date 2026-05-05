using Dapper;
using Domain.Models;
using Domain.Queries;

namespace SalinasFramework.Queries
{
    public class GetAllCarwash : IGetallCarwash
    {
        private readonly Repository _repository;

        public GetAllCarwash(Repository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Carwash>?> ExecuteAsync()
        {
            return await _repository.GetDataAsync<Carwash>("DefaultConnection", "[dbo].[GetallCarwash]", null);
        }
    }
}
