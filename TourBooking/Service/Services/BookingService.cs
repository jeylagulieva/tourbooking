using System.Text.RegularExpressions;
using Domain.Enums;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;
using Service.Services.IServices;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ITourRepository _tourRepository;

        public BookingService(IBookingRepository bookingRepository, ITourRepository tourRepository)
        {
            _bookingRepository = bookingRepository;
            _tourRepository = tourRepository;
        }

        public Tour ValidateTourForBooking(int tourId)
        {
            Tour tour = GetTourOrThrow(tourId);

            if (tour.StartDate < DateTime.Today)
                throw new ValidationException(ResponseMessage.TourAlreadyStarted);

            if (GetFreeSeats(tour) <= 0)
                throw new ValidationException(ResponseMessage.NotEnoughSeats);

            return tour;
        }

        private Tour GetTourOrThrow(int tourId)
        {
            Tour? tour = _tourRepository.GetById(tourId);
            if (tour == null)
                throw new NotFoundException(ResponseMessage.TourNotFound);

            return tour;
        }

        private int GetFreeSeats(Tour tour)
        {
            return tour.Capacity - _tourRepository.GetActiveSeatCount(tour.Id);
        }

        public string ValidateCustomerName(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(ResponseMessage.CustomerNameRequired);

            string name = Regex.Replace(input.Trim(), @"\s+", " ");

            if (name.Length > 100)
                throw new ValidationException(ResponseMessage.TextTooLong);

            if (name.Any(char.IsDigit))
                throw new ValidationException(ResponseMessage.CustomerNameHasDigits);

            if (!Regex.IsMatch(name, @"^[\p{L} '-]+$"))
                throw new ValidationException(ResponseMessage.CustomerNameInvalid);

            if (!char.IsLetter(name[0]) || !char.IsLetter(name[name.Length - 1])
                || name.Contains("--") || name.Contains("''") || name.Contains("-'") || name.Contains("'-"))
                throw new ValidationException(ResponseMessage.CustomerNameEdges);

            return name;
        }

        public void CheckActiveBooking(int tourId, string customerName, int excludeId = 0)
        {
            if (_bookingRepository.HasActiveBooking(tourId, customerName, excludeId))
                throw new ValidationException(ResponseMessage.ActiveBookingExists);
        }

        public int ValidateSeatCount(string? input, int tourId, int currentSeats = 0)
        {
            int seatCount = InputValidator.ValidatePositiveInt(input, ResponseMessage.SeatCountMustBePositive);
            CheckSeatCount(seatCount, tourId, currentSeats);
            return seatCount;
        }

        private void CheckSeatCount(int seatCount, int tourId, int currentSeats)
        {
            if (seatCount <= 0)
                throw new ValidationException(ResponseMessage.SeatCountMustBePositive);

            Tour tour = GetTourOrThrow(tourId);
            int maxSeats = GetFreeSeats(tour) + currentSeats;

            if (seatCount > maxSeats)
                throw new ValidationException(ResponseMessage.NotEnoughSeats);
        }

        public BookingStatus? ValidateStatusFilter(string? input)
        {
            string? text = input?.Trim();

            if (string.IsNullOrEmpty(text))
                return null;
            if (text == "1")
                return BookingStatus.Active;
            if (text == "2")
                return BookingStatus.Cancelled;

            throw new ValidationException(ResponseMessage.InvalidMenuChoice);
        }

                public void Create(int tourId, string customerName, int seatCount)
        {
            Tour tour = ValidateTourForBooking(tourId);
            customerName = ValidateCustomerName(customerName);
            CheckActiveBooking(tourId, customerName);
            CheckSeatCount(seatCount, tourId, 0);

            Booking booking = new Booking
            {
                TourId = tourId,
                CustomerName = customerName,
                SeatCount = seatCount,
                Status = BookingStatus.Active,
                TotalPrice = seatCount * tour.Price
            };

            _bookingRepository.Create(booking);
        }

        public void Update(int id, string customerName, int seatCount)
        {
            Booking booking = GetBookingForUpdate(id);

            customerName = ValidateCustomerName(customerName);

            if (customerName == booking.CustomerName && seatCount == booking.SeatCount)
                throw new ValidationException(ResponseMessage.NoChanges);

            CheckActiveBooking(booking.TourId, customerName, id);
            CheckSeatCount(seatCount, booking.TourId, booking.SeatCount);

            Tour tour = GetTourOrThrow(booking.TourId);
            int difference = seatCount - booking.SeatCount;

            if (difference > 0)
            {
                booking.TotalPrice += difference * tour.Price;
            }
            else if (difference < 0)
            {
                decimal averagePrice = booking.TotalPrice / booking.SeatCount;
                int removedSeats = -difference;
                booking.TotalPrice -= averagePrice * removedSeats;
            }

            booking.TotalPrice = Math.Round(booking.TotalPrice, 2, MidpointRounding.AwayFromZero);
            booking.CustomerName = customerName;
            booking.SeatCount = seatCount;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);
        }

        public void Delete(int id)
        {
            Booking booking = GetById(id);
            _bookingRepository.Delete(booking);
        }

        public Booking GetById(int id)
        {
            if (id <= 0)
                throw new ValidationException(ResponseMessage.IdMustBePositive);

            Booking? booking = _bookingRepository.GetById(id);
            if (booking == null)
                throw new NotFoundException(ResponseMessage.BookingNotFound);

            return booking;
        }

        public Booking GetBookingForUpdate(int id)
        {
            Booking booking = GetById(id);

            if (booking.Status == BookingStatus.Cancelled)
                throw new ValidationException(ResponseMessage.CancelledBookingCannotBeUpdated);

            Tour tour = GetTourOrThrow(booking.TourId);
            if (tour.StartDate < DateTime.Today)
                throw new ValidationException(ResponseMessage.BookingTourStarted);

            return booking;
        }

        public List<Booking> GetAll()
        {
            return _bookingRepository.GetAll();
        }

        public List<Tour> GetBookableTours()
        {
            return _tourRepository.GetBookableTours();
        }

        public void CancelBooking(int id)
        {
            Booking booking = GetById(id);

            if (booking.Status == BookingStatus.Cancelled)
                throw new ValidationException(ResponseMessage.BookingAlreadyCancelled);

            Tour tour = GetTourOrThrow(booking.TourId);
            if (tour.StartDate < DateTime.Today)
                throw new ValidationException(ResponseMessage.BookingTourStarted);

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.Now;

            _bookingRepository.Update(booking);
        }

        public List<Booking> GetBookingsByTour(int tourId)
        {
            GetTourOrThrow(tourId);
            return _bookingRepository.GetByTour(tourId);
        }

        public List<Booking> SearchBookings(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ValidationException(ResponseMessage.SearchTextRequired);

            keyword = Regex.Replace(keyword.Trim(), @"\s+", " ");
            return _bookingRepository.Search(keyword);
        }

        public List<Booking> FilterBookings(BookingStatus? status, DateTime? dateFrom, DateTime? dateTo, int sortChoice)
        {
            if (dateFrom != null && dateTo != null && dateFrom > dateTo)
                throw new ValidationException(ResponseMessage.DateFromAfterTo);

            if (sortChoice != 1 && sortChoice != 2)
                throw new ValidationException(ResponseMessage.InvalidSortChoice);

            return _bookingRepository.Filter(status, dateFrom, dateTo, sortChoice == 1);
        }
    }
}
