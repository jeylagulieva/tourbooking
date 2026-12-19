using Domain.Enums;
using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface IBookingRepository : IBaseRepository<Booking>
    {
        bool HasActiveBooking(int tourId, string customerName, int excludeId);
        List<Booking> GetByTour(int tourId);
        List<Booking> Search(string keyword);
        List<Booking> Filter(BookingStatus? status, DateTime? dateFrom, DateTime? dateTo, bool ascending);
    }
}