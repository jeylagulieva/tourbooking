using Domain.Models;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        string ValidateName(string? input);
        string ValidateDestination(string? input);
        DateTime ValidateStartDate(string? input, DateTime? currentDate = null);
        decimal ValidatePrice(string? input);
        int ValidateCapacity(string? input, int bookedSeats = 0);
        decimal? ValidateFilterPrice(string? input, decimal? minPrice = null);
        void CheckDuplicate(string name, string destination, DateTime startDate, int excludeId = 0);

        void Create(string name, string destination, DateTime startDate, decimal price, int capacity);
        void Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity);
        void Delete(int id);
        Tour GetById(int id);
        Tour GetTourForUpdate(int id);
        List<Tour> GetAll();

        List<Tour> SearchTours(string? keyword);
        List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice,
                               DateTime? dateFrom, DateTime? dateTo, int sortChoice);
        int GetAvailableSeats(int tourId);
        int GetActiveSeatCount(int tourId);
        int GetBookingCount(int tourId);
        List<(string Name, int BookedSeats)> GetMostBookedTours(int topCount);
    }
}