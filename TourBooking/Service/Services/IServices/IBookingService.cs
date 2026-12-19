using Domain.Enums;
using Domain.Models;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        Tour ValidateTourForBooking(int tourId);
        string ValidateCustomerName(string? input);
        void CheckActiveBooking(int tourId, string customerName, int excludeId = 0);
        int ValidateSeatCount(string? input, int tourId, int currentSeats = 0);
        BookingStatus? ValidateStatusFilter(string? input);

        void Create(int tourId, string customerName, int seatCount);
        void Update(int id, string customerName, int seatCount);
        void Delete(int id);
        Booking GetById(int id);
        Booking GetBookingForUpdate(int id);
        List<Booking> GetAll();
        List<Tour> GetBookableTours();

        void CancelBooking(int id);
        List<Booking> GetBookingsByTour(int tourId);
        List<Booking> SearchBookings(string? keyword);
        List<Booking> FilterBookings(BookingStatus? status, DateTime? dateFrom, DateTime? dateTo, int sortChoice);
    }
}
