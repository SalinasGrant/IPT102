using SalinasFramework.Extensions;
using Domain.Commands;
using Domain.Models;
namespace SalinasFramework.Commands
{
    public class CreateCommand : ICreateCommand
    {
        private readonly Repository _repository;

        public CreateCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Carwash carwash)
        {
            var parameters = carwash.ToCreateCarwashDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[CreateCarwash]", parameters);
        }
    }
}
