using System.Globalization;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class TourService : ITourService
    {
        private const decimal MaxPrice = 1_000_000;

        private readonly ITourRepository _tourRepository;

        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
        }

        public void CheckDuplicate(string name, string destination, DateTime startDate, int excludeId = 0)
        {
            if (_tourRepository.Exists(name, destination, startDate, excludeId))
                throw new ValidationException(ResponseMessage.TourAlreadyExists);
        }

        public void Create(string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? dateFrom, DateTime? dateTo, int sortChoice)
        {
            throw new NotImplementedException();
        }

        public int GetActiveSeatCount(int tourId)
        {
            throw new NotImplementedException();
        }

        public List<Tour> GetAll()
        {
            throw new NotImplementedException();
        }

        public int GetAvailableSeats(int tourId)
        {
            throw new NotImplementedException();
        }

        public int GetBookingCount(int tourId)
        {
            throw new NotImplementedException();
        }

        public Tour GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<(string Name, int BookedSeats)> GetMostBookedTours(int topCount)
        {
            throw new NotImplementedException();
        }

        public List<Tour> SearchTours(string? keyword)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            throw new NotImplementedException();
        }

        public int ValidateCapacity(string? input, int bookedSeats = 0)
        {
            if (!int.TryParse(input?.Trim(), out int capacity))
                throw new ValidationException(ResponseMessage.InvalidInput);

            if (capacity <= 0)
                throw new ValidationException(ResponseMessage.CapacityMustBePositive);

            if (capacity < bookedSeats)
                throw new ValidationException(ResponseMessage.CapacityBelowBooked);

            return capacity;
        }
        public string ValidateDestination(string? input)
        {
            return ValidateText(input, ResponseMessage.DestinationRequired);
        }

        public string ValidateName(string? input)
        {
            return ValidateText(input, ResponseMessage.NameRequired);
        }

        private static string ValidateText(string? input, string requiredMessage)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(requiredMessage);

            string text = input.Trim();
            if (text.Length > 100)
                throw new ValidationException(ResponseMessage.TextTooLong);

            return text;
        }

        public decimal ValidatePrice(string? input)
        {
            string text = (input ?? string.Empty).Trim().Replace(',', '.');

            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                  CultureInfo.InvariantCulture, out decimal price))
                throw new ValidationException(ResponseMessage.InvalidInput);

            if (price <= 0)
                throw new ValidationException(ResponseMessage.PriceMustBePositive);

            if (price > MaxPrice)
                throw new ValidationException(ResponseMessage.PriceTooHigh);

            if (decimal.Round(price, 2) != price)
                throw new ValidationException(ResponseMessage.PriceTooManyDecimals);

            return price;
        }

        public DateTime ValidateStartDate(string? input, DateTime? currentDate = null)
        {
            if (!DateTime.TryParseExact(input?.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime date))
                throw new ValidationException(ResponseMessage.InvalidDateFormat);

            if (date == currentDate)
                return date;

            if (date < DateTime.Today)
                throw new ValidationException(ResponseMessage.StartDateInPast);

            if (date > DateTime.Today.AddYears(5))
                throw new ValidationException(ResponseMessage.StartDateTooFar);

            return date;
        }
    }
}