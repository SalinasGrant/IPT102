using SalinasFramework.Extensions;
using Domain.Commands;
using Domain.Models;

namespace SalinasFramework.Commands
{
    public class DeleteCommand : IDeleteCommand
    {
        private readonly Repository _repository;

        public DeleteCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Carwash carwash)
        {
            var parameters = carwash.ToDeleteCarwashDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[DeleteCarwash]", parameters);
        }
    }
}
