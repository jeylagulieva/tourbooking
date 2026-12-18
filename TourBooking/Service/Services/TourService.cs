using System.Text.RegularExpressions;
using System.Globalization;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using Service.Helpers.Extensions;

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
            name = ValidateName(name);
            destination = ValidateDestination(destination);
            startDate = startDate.Date;
            CheckStartDate(startDate, null);
            CheckPrice(price);
            CheckCapacity(capacity, 0);
            CheckDuplicate(name, destination, startDate);

            Tour tour = new Tour
            {
                Name = name,
                Destination = destination,
                StartDate = startDate,
                Price = price,
                Capacity = capacity
            };

            _tourRepository.Create(tour);
        }

        public void Delete(int id)
        {
            Tour tour = GetById(id);
            _tourRepository.Delete(tour);
        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice,
                              DateTime? dateFrom, DateTime? dateTo, int sortChoice)
        {
            if (string.IsNullOrWhiteSpace(destination))
                destination = null;
            else
                destination = Regex.Replace(destination.Trim(), @"\s+", " ");

            if (minPrice < 0 || maxPrice < 0)
                throw new ValidationException(ResponseMessage.FilterPriceNegative);

            if (minPrice > MaxPrice || maxPrice > MaxPrice)
                throw new ValidationException(ResponseMessage.PriceTooHigh);

            if (minPrice != null && maxPrice != null && minPrice > maxPrice)
                throw new ValidationException(ResponseMessage.MinGreaterThanMax);

            if (dateFrom != null && dateTo != null && dateFrom > dateTo)
                throw new ValidationException(ResponseMessage.DateFromAfterTo);

            if (sortChoice != 1 && sortChoice != 2)
                throw new ValidationException(ResponseMessage.InvalidSortChoice);

            return _tourRepository.Filter(destination, minPrice, maxPrice, dateFrom, dateTo, sortChoice == 1);
        }

        public int GetActiveSeatCount(int tourId)
        {
            GetById(tourId);
            return _tourRepository.GetActiveSeatCount(tourId);
        }

        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }

        public int GetAvailableSeats(int tourId)
        {
            Tour tour = GetById(tourId);
            return tour.Capacity - _tourRepository.GetActiveSeatCount(tourId);
        }

        public int GetBookingCount(int tourId)
        {
            GetById(tourId);
            return _tourRepository.GetBookingCount(tourId);
        }

        public Tour GetById(int id)
        {
            if (id <= 0)
                throw new ValidationException(ResponseMessage.IdMustBePositive);

            Tour? tour = _tourRepository.GetById(id);
            if (tour == null)
                throw new NotFoundException(ResponseMessage.TourNotFound);

            return tour;
        }

        public Tour GetTourForUpdate(int id)
        {
            Tour tour = GetById(id);

            if (tour.StartDate < DateTime.Today)
                throw new ValidationException(ResponseMessage.TourStartedCannotUpdate);

            return tour;
        }

        public List<(string Name, int BookedSeats)> GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
                throw new ValidationException(ResponseMessage.TopCountMustBePositive);

            return _tourRepository.GetMostBooked(topCount);
        }

        public List<Tour> SearchTours(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ValidationException(ResponseMessage.SearchTextRequired);

            keyword = Regex.Replace(keyword.Trim(), @"\s+", " ");
            return _tourRepository.Search(keyword);
        }

        public void Update(int id, string name, string destination, DateTime startDate, decimal price, int capacity)
        {
            Tour tour = GetTourForUpdate(id);

            name = ValidateName(name);
            destination = ValidateDestination(destination);
            startDate = startDate.Date;

            if (name == tour.Name && destination == tour.Destination && startDate == tour.StartDate
                && price == tour.Price && capacity == tour.Capacity)
                throw new ValidationException(ResponseMessage.NoChanges);

            int activeSeats = _tourRepository.GetActiveSeatCount(id);
            bool destinationChanged = !destination.EqualsIgnoreCase(tour.Destination);
            bool dateChanged = startDate != tour.StartDate;

            if (activeSeats > 0 && (destinationChanged || dateChanged))
                throw new ValidationException(ResponseMessage.TourHasActiveBookings);

            CheckStartDate(startDate, tour.StartDate);
            CheckPrice(price);
            CheckCapacity(capacity, activeSeats);
            CheckDuplicate(name, destination, startDate, id);

            tour.Name = name;
            tour.Destination = destination;
            tour.StartDate = startDate;
            tour.Price = price;
            tour.Capacity = capacity;
            tour.UpdatedAt = DateTime.Now;

            _tourRepository.Update(tour);
        }

        public int ValidateCapacity(string? input, int bookedSeats = 0)
        {
            if (!int.TryParse(input?.Trim(), out int capacity))
                throw new ValidationException(ResponseMessage.InvalidInput);

            CheckCapacity(capacity, bookedSeats);
            return capacity;
        }

        private static void CheckCapacity(int capacity, int bookedSeats)
        {
            if (capacity <= 0)
                throw new ValidationException(ResponseMessage.CapacityMustBePositive);

            if (capacity < bookedSeats)
                throw new ValidationException(ResponseMessage.CapacityBelowBooked);
        }

        public string ValidateDestination(string? input)
        {
            string destination = ValidateText(input, ResponseMessage.DestinationRequired);

            if (destination.Any(char.IsDigit))
                throw new ValidationException(ResponseMessage.DestinationHasDigits);

            return destination;
        }

        public string ValidateName(string? input)
        {
            return ValidateText(input, ResponseMessage.NameRequired);
        }

        private static string ValidateText(string? input, string requiredMessage)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(requiredMessage);

            string text = Regex.Replace(input.Trim(), @"\s+", " ");

            if (text.Length > 100)
                throw new ValidationException(ResponseMessage.TextTooLong);

            if (!text.Any(char.IsLetter))
                throw new ValidationException(ResponseMessage.TextMustContainLetter);

            return text;
        }

        public decimal ValidatePrice(string? input)
        {
            string text = (input ?? string.Empty).Trim().Replace(',', '.');

            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                  CultureInfo.InvariantCulture, out decimal price))
                throw new ValidationException(ResponseMessage.InvalidInput);

            CheckPrice(price);
            return price;
        }

        private static void CheckPrice(decimal price)
        {
            if (price <= 0)
                throw new ValidationException(ResponseMessage.PriceMustBePositive);

            if (price > MaxPrice)
                throw new ValidationException(ResponseMessage.PriceTooHigh);

            if (decimal.Round(price, 2) != price)
                throw new ValidationException(ResponseMessage.PriceTooManyDecimals);
        }

        public decimal? ValidateFilterPrice(string? input, decimal? minPrice = null)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            string text = input.Trim().Replace(',', '.');

            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                  CultureInfo.InvariantCulture, out decimal price))
                throw new ValidationException(ResponseMessage.InvalidInput);

            if (price < 0)
                throw new ValidationException(ResponseMessage.FilterPriceNegative);

            if (price > MaxPrice)
                throw new ValidationException(ResponseMessage.PriceTooHigh);

            if (minPrice != null && price < minPrice)
                throw new ValidationException(ResponseMessage.MinGreaterThanMax);

            return price;
        }
        public DateTime ValidateStartDate(string? input, DateTime? currentDate = null)
        {
            if (!DateTime.TryParseExact(input?.Trim(), "d.M.yyyy", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime date))
                throw new ValidationException(ResponseMessage.InvalidDateFormat);

            CheckStartDate(date, currentDate);
            return date;
        }

        private static void CheckStartDate(DateTime date, DateTime? currentDate)
        {
            if (date == currentDate)
                return;

            if (date < DateTime.Today)
                throw new ValidationException(ResponseMessage.StartDateInPast);

            if (date > DateTime.Today.AddYears(5))
                throw new ValidationException(ResponseMessage.StartDateTooFar);
        }
    }
}