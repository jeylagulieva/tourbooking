using Domain.Enums;
using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class TourRepository : BaseRepository<Tour>, ITourRepository
    {
        public bool Exists(string name, string destination, DateTime startDate, int excludeId)
        {
            using AppDbContext context = new AppDbContext();
            return context.Tours.Any(t => t.Name == name
                                       && t.Destination == destination
                                       && t.StartDate == startDate.Date
                                       && t.Id != excludeId);
        }

        public int GetActiveSeatCount(int tourId)
        {
            using AppDbContext context = new AppDbContext();
            return context.Bookings
                .Where(b => b.TourId == tourId && b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);
        }

        public int GetBookingCount(int tourId)
        {
            using AppDbContext context = new AppDbContext();
            return context.Bookings.Count(b => b.TourId == tourId);
        }

        public List<Tour> Search(string keyword)
        {
            using AppDbContext context = new AppDbContext();
            return context.Tours
                .Where(t => t.Name.Contains(keyword) || t.Destination.Contains(keyword))
                .ToList();
        }

        public List<Tour> Filter(string? destination, decimal? minPrice, decimal? maxPrice,
                                 DateTime? dateFrom, DateTime? dateTo, bool ascending)
        {
            using AppDbContext context = new AppDbContext();
            IQueryable<Tour> query = context.Tours;

            if (destination != null)
                query = query.Where(t => t.Destination == destination);
            if (minPrice != null)
                query = query.Where(t => t.Price >= minPrice);
            if (maxPrice != null)
                query = query.Where(t => t.Price <= maxPrice);
            if (dateFrom != null)
                query = query.Where(t => t.StartDate >= dateFrom);
            if (dateTo != null)
                query = query.Where(t => t.StartDate <= dateTo);

            query = ascending
                ? query.OrderBy(t => t.Price).ThenBy(t => t.Id)
                : query.OrderByDescending(t => t.Price).ThenBy(t => t.Id);

            return query.ToList();
        }

        public List<(string Name, int BookedSeats)> GetMostBooked(int topCount)
        {
            using AppDbContext context = new AppDbContext();
            var result = context.Tours
                .Select(t => new
                {
                    t.Name,
                    BookedSeats = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.SeatCount)
                })
                .Where(x => x.BookedSeats > 0)
                .OrderByDescending(x => x.BookedSeats)
                .ThenBy(x => x.Name)
                .Take(topCount)
                .ToList();

            return result.Select(x => (x.Name, x.BookedSeats)).ToList();
        }
        public List<Tour> GetBookableTours()
        {
            using AppDbContext context = new AppDbContext();
            DateTime today = DateTime.Today;

            return context.Tours
                .Where(t => t.StartDate >= today
                         && t.Capacity > t.Bookings
                                .Where(b => b.Status == BookingStatus.Active)
                                .Sum(b => b.SeatCount))
                .OrderBy(t => t.StartDate)
                .ToList();
        }
    }
}