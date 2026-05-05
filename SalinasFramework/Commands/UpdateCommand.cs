using SalinasFramework.Extensions;
using Domain.Commands;
using Domain.Models;

namespace SalinasFramework.Commands
{
    public class UpdateCommand : IUpdateCommand
    {
        private readonly Repository _repository;

        public UpdateCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Carwash carwash)
        {
            var parameters = carwash.ToCarwashDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[UpdateCarwash]", parameters);
        }
    }
}
