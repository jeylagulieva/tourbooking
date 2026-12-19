using Domain.Enums;
using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BookingRepository : BaseRepository<Booking>, IBookingRepository
    {
        public bool HasActiveBooking(int tourId, string customerName, int excludeId)
        {
            using AppDbContext context = new AppDbContext();
            return context.Bookings.Any(b => b.TourId == tourId
                                          && b.CustomerName == customerName
                                          && b.Status == BookingStatus.Active
                                          && b.Id != excludeId);
        }

        public List<Booking> GetByTour(int tourId)
        {
            using AppDbContext context = new AppDbContext();
            return context.Bookings
                .Where(b => b.TourId == tourId)
                .OrderBy(b => b.Id)
                .ToList();
        }

        public List<Booking> Search(string keyword)
        {
            using AppDbContext context = new AppDbContext();
            return context.Bookings
                .Where(b => b.CustomerName.Contains(keyword))
                .OrderBy(b => b.Id)
                .ToList();
        }

        public List<Booking> Filter(BookingStatus? status, DateTime? dateFrom, DateTime? dateTo, bool ascending)
        {
            using AppDbContext context = new AppDbContext();
            IQueryable<Booking> query = context.Bookings;

            if (status != null)
                query = query.Where(b => b.Status == status);
            if (dateFrom != null)
                query = query.Where(b => b.CreatedAt >= dateFrom);
            if (dateTo != null && dateTo.Value.Date < DateTime.MaxValue.Date)
            {
                DateTime nextDay = dateTo.Value.Date.AddDays(1);
                query = query.Where(b => b.CreatedAt < nextDay);
            }

            query = ascending
                ? query.OrderBy(b => b.SeatCount).ThenBy(b => b.Id)
                : query.OrderByDescending(b => b.SeatCount).ThenBy(b => b.Id);

            return query.ToList();
        }
    }
}