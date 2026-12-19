using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ITourRepository : IBaseRepository<Tour>
    {
        bool Exists(string name, string destination, DateTime startDate, int excludeId);
        int GetActiveSeatCount(int tourId);
        int GetBookingCount(int tourId);
        List<Tour> Search(string keyword);
        List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice,
                          DateTime? dateFrom, DateTime? dateTo, bool ascending);
        List<(string Name, int BookedSeats)> GetMostBooked(int topCount);
        List<Tour> GetBookableTours();
    }
}

