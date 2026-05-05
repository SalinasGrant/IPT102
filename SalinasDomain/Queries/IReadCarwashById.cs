using Domain.Models;
namespace Domain.Queries
{
    public interface IReadCarwashById
    {
        Task<Carwash?> ExecuteAsync(int carwashID);

    }
}
