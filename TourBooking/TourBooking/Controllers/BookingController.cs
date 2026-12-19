using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;
using Service.Services.IServices;
using TourBooking.Helpers;

namespace TourBooking.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;

        public BookingController(IBookingService bookingService, ITourService tourService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
        }

        public void ShowMenu()
        {
            while (true)
            {
                ConsoleHelper.Title("REZERVASİYALAR");
                Console.WriteLine("1. Rezervasiya yarat");
                Console.WriteLine("2. Rezervasiyanı yenilə");
                Console.WriteLine("3. Rezervasiyanı ləğv et");
                Console.WriteLine("4. Rezervasiyanı sil");
                Console.WriteLine("5. Bütün rezervasiyalar");
                Console.WriteLine("6. Tura görə rezervasiyalar");
                Console.WriteLine("7. Rezervasiyaları axtar");
                Console.WriteLine("8. Rezervasiyaları filtrlə");
                Console.WriteLine("0. Geri");

                int choice = InputHelper.ReadMenuChoice(8);
                if (choice == 0)
                    return;

                try
                {
                    switch (choice)
                    {
                        case 1: Create(); break;
                        case 2: Update(); break;
                        case 3: Cancel(); break;
                        case 4: Delete(); break;
                        case 5: ShowAll(); break;
                        case 6: ShowByTour(); break;
                        case 7: Search(); break;
                        case 8: Filter(); break;
                    }
                }
                catch (ValidationException ex)
                {
                    if (ex.Message == ResponseMessage.NoChanges || ex.Message == ResponseMessage.BookingAlreadyCancelled)
                        ConsoleHelper.Info(ex.Message);
                    else
                        ConsoleHelper.Error(ex.Message);
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (Exception)
                {
                    ConsoleHelper.Error(ResponseMessage.UnexpectedError);
                }
            }
        }

        private void ShowAll()
        {
            List<Booking> bookings = _bookingService.GetAll();
            if (bookings.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsYet);
                return;
            }

            PrintBookings(bookings);
        }

        private void PrintBookings(List<Booking> bookings)
        {
            foreach (Booking booking in bookings)
            {
                string tourName = _tourService.GetById(booking.TourId).Name;
                string status = booking.Status == BookingStatus.Active ? "Aktiv" : "Ləğv olunub";

                Console.WriteLine($"{booking.Id}. {booking.CustomerName} | {tourName} | Yer: {booking.SeatCount} | " +
                                  $"{booking.TotalPrice:F2} AZN | {status} | {booking.CreatedAt:dd.MM.yyyy HH:mm}");
            }
        }

        private void Delete()
        {
            List<Booking> bookings = _bookingService.GetAll();
            if (bookings.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsYet);
                return;
            }

            PrintBookings(bookings);
            Booking? booking = InputHelper.ReadEntity<Booking>("Rezervasiyanın Id-si", _bookingService.GetById);
            if (booking == null)
                return;

            bool confirmed = InputHelper.ReadValue("Silmək istədiyinizə əminsiniz? (b/x)", InputValidator.ValidateYesNo);
            if (!confirmed)
            {
                ConsoleHelper.Info(ResponseMessage.DeleteCancelled);
                return;
            }

            _bookingService.Delete(booking.Id);
            ConsoleHelper.Success(ResponseMessage.DeleteSuccess);
        }

        private void Search()
        {
            if (_bookingService.GetAll().Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsYet);
                return;
            }

            List<Booking> result = InputHelper.ReadValue("Müştəri adı (axtarış)",
                                                         input => _bookingService.SearchBookings(input));
            if (result.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoResult);
                return;
            }

            PrintBookings(result);
        }

        private void Create()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            List<Tour> bookableTours = _bookingService.GetBookableTours();
            if (bookableTours.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoAvailableTours);
                return;
            }

            foreach (Tour t in bookableTours)
            {
                Console.WriteLine($"{t.Id}. {t.Name} | {t.Destination} | {t.StartDate:dd.MM.yyyy} | " +
                                  $"{t.Price:F2} AZN | Boş yer: {_tourService.GetAvailableSeats(t.Id)}");
            }

            Tour? tour = InputHelper.ReadEntity<Tour>("Turun Id-si", _bookingService.ValidateTourForBooking);
            if (tour == null)
                return;

            string customerName = InputHelper.ReadValue("Müştəri adı", _bookingService.ValidateCustomerName);
            _bookingService.CheckActiveBooking(tour.Id, customerName);

            int freeSeats = _tourService.GetAvailableSeats(tour.Id);
            int seatCount = InputHelper.ReadValue($"Yer sayı (maks. {freeSeats})",
                                                  input => _bookingService.ValidateSeatCount(input, tour.Id));

            _bookingService.Create(tour.Id, customerName, seatCount);
            ConsoleHelper.Success(ResponseMessage.CreateSuccess);
            ConsoleHelper.Info($"Ümumi məbləğ: {seatCount * tour.Price:F2} AZN");
        }

        private void Update()
        {
            List<Booking> bookings = _bookingService.GetAll();
            if (bookings.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsYet);
                return;
            }

            PrintBookings(bookings);
            Booking? booking = InputHelper.ReadEntity<Booking>("Rezervasiyanın Id-si",
                                                              _bookingService.GetBookingForUpdate);
            if (booking == null)
                return;

            string customerName = InputHelper.ReadValue("Müştəri adı", _bookingService.ValidateCustomerName,
                                                        booking.CustomerName, booking.CustomerName);
            _bookingService.CheckActiveBooking(booking.TourId, customerName, booking.Id);

            int maxSeats = _tourService.GetAvailableSeats(booking.TourId) + booking.SeatCount;
            int seatCount = InputHelper.ReadValue($"Yer sayı (maks. {maxSeats})",
                                                  input => _bookingService.ValidateSeatCount(input, booking.TourId, booking.SeatCount),
                                                  booking.SeatCount, booking.SeatCount.ToString());

            _bookingService.Update(booking.Id, customerName, seatCount);

            Booking updated = _bookingService.GetById(booking.Id);
            ConsoleHelper.Success(ResponseMessage.UpdateSuccess);
            ConsoleHelper.Info($"Ümumi məbləğ: {booking.TotalPrice:F2} → {updated.TotalPrice:F2} AZN");
        }

        private void Cancel()
        {
            List<Booking> bookings = _bookingService.GetAll();
            if (bookings.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsYet);
                return;
            }

            PrintBookings(bookings);
            Booking? booking = InputHelper.ReadEntity<Booking>("Rezervasiyanın Id-si", _bookingService.GetById);
            if (booking == null)
                return;

            _bookingService.CancelBooking(booking.Id);
            ConsoleHelper.Success(ResponseMessage.CancelSuccess);
        }
        private void ShowByTour()
        {
            List<Tour> tours = _tourService.GetAll();
            if (tours.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            foreach (Tour t in tours)
            {
                Console.WriteLine($"{t.Id}. {t.Name} | {t.Destination} | {t.StartDate:dd.MM.yyyy}");
            }

            Tour? tour = InputHelper.ReadEntity<Tour>("Turun Id-si", _tourService.GetById);
            if (tour == null)
                return;

            List<Booking> bookings = _bookingService.GetBookingsByTour(tour.Id);
            if (bookings.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsForTour);
                return;
            }

            PrintBookings(bookings);
        }

        private void Filter()
        {
            if (_bookingService.GetAll().Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoBookingsYet);
                return;
            }

            BookingStatus? status = InputHelper.ReadValue("Status (Enter = hamısı, 1 Aktiv, 2 Ləğv olunub)",
                                                          _bookingService.ValidateStatusFilter);
            DateTime? dateFrom = InputHelper.ReadValue("Yaradılma tarixi, başlanğıc (Enter = keç)",
                                                       input => InputValidator.ValidateOptionalDate(input));
            DateTime? dateTo = InputHelper.ReadValue("Yaradılma tarixi, son (Enter = keç)",
                                                     input => InputValidator.ValidateOptionalDate(input, dateFrom));
            List<Booking> result = _bookingService.FilterBookings(status, dateFrom, dateTo, 1);
            if (result.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoResult);
                return;
            }

            int sortChoice = InputHelper.ReadValue("Yer sayına görə sıralama (1 artan, 2 azalan)",
                                                   InputValidator.ValidateSortChoice);
            if (sortChoice == 2)
                result = _bookingService.FilterBookings(status, dateFrom, dateTo, sortChoice);

            PrintBookings(result);
        }
    }
}
