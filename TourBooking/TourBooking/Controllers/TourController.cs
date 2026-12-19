using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;
using Service.Services.IServices;
using TourBooking.Helpers;

namespace TourBooking.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;

        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void ShowMenu()
        {
            while (true)
            {
                ConsoleHelper.Title("TURLAR");
                Console.WriteLine("1. Tur yarat");
                Console.WriteLine("2. Turu yenilə");
                Console.WriteLine("3. Turu sil");
                Console.WriteLine("4. Bütün turlar");
                Console.WriteLine("5. Turları axtar");
                Console.WriteLine("6. Turları filtrlə");
                Console.WriteLine("7. Boş yerlərə bax");
                Console.WriteLine("8. Ən çox rezerv olunan turlar");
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
                        case 3: Delete(); break;
                        case 4: ShowAll(); break;
                        case 5: Search(); break;
                        case 6: Filter(); break;
                        case 7: ShowAvailableSeats(); break;
                        case 8: ShowMostBooked(); break;
                    }
                }
                catch (ValidationException ex)
                {
                    if (ex.Message == ResponseMessage.NoChanges)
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

        private void Create()
        {
            string name = InputHelper.ReadValue("Ad", _tourService.ValidateName);
            string destination = InputHelper.ReadValue("İstiqamət", _tourService.ValidateDestination);
            DateTime startDate = InputHelper.ReadValue("Başlama tarixi (gg.aa.iiii)",
                                                       input => _tourService.ValidateStartDate(input));
            _tourService.CheckDuplicate(name, destination, startDate);

            decimal price = InputHelper.ReadValue("Qiymət (AZN)", _tourService.ValidatePrice);
            int capacity = InputHelper.ReadValue("Tutum", input => _tourService.ValidateCapacity(input));

            _tourService.Create(name, destination, startDate, price, capacity);
            ConsoleHelper.Success(ResponseMessage.CreateSuccess);
        }

        private void ShowAll()
        {
            List<Tour> tours = _tourService.GetAll();
            if (tours.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            PrintTours(tours);
        }

        private void PrintTours(List<Tour> tours)
        {
            foreach (Tour tour in tours)
            {
                int freeSeats = _tourService.GetAvailableSeats(tour.Id);
                Console.WriteLine($"{tour.Id}. {tour.Name} | {tour.Destination} | {tour.StartDate:dd.MM.yyyy} | " +
                                  $"{tour.Price:F2} AZN | Tutum: {tour.Capacity} | Boş yer: {freeSeats}");
            }
        }

        private void Update()
        {
            List<Tour> tours = _tourService.GetAll();
            if (tours.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            PrintTours(tours);
            Tour? tour = InputHelper.ReadEntity<Tour>("Turun Id-si", _tourService.GetTourForUpdate);
            if (tour == null)
                return;

            int id = tour.Id;
            int activeSeats = _tourService.GetActiveSeatCount(id);

            string name = InputHelper.ReadValue("Ad", _tourService.ValidateName, tour.Name, tour.Name);

            string destination = tour.Destination;
            DateTime startDate = tour.StartDate;

            if (activeSeats > 0)
            {
                ConsoleHelper.Warning(ResponseMessage.TourHasActiveBookings);
            }
            else
            {
                destination = InputHelper.ReadValue("İstiqamət", _tourService.ValidateDestination,
                                                    tour.Destination, tour.Destination);
                startDate = InputHelper.ReadValue("Başlama tarixi (gg.aa.iiii)",
                                                  input => _tourService.ValidateStartDate(input, tour.StartDate),
                                                  tour.StartDate, tour.StartDate.ToString("dd.MM.yyyy"));
            }

            _tourService.CheckDuplicate(name, destination, startDate, id);

            decimal price = InputHelper.ReadValue("Qiymət (AZN)", _tourService.ValidatePrice,
                                                  tour.Price, tour.Price.ToString("F2"));
            int capacity = InputHelper.ReadValue("Tutum", input => _tourService.ValidateCapacity(input, activeSeats),
                                                 tour.Capacity, tour.Capacity.ToString());

            _tourService.Update(id, name, destination, startDate, price, capacity);
            ConsoleHelper.Success(ResponseMessage.UpdateSuccess);
        }
        private void Delete()
        {
            List<Tour> tours = _tourService.GetAll();
            if (tours.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            PrintTours(tours);
            Tour? tour = InputHelper.ReadEntity<Tour>("Turun Id-si", _tourService.GetById);
            if (tour == null)
                return;

            int id = tour.Id;
            int bookingCount = _tourService.GetBookingCount(id);
            if (bookingCount > 0)
                ConsoleHelper.Warning(string.Format(ResponseMessage.TourBookingsWillBeDeleted, bookingCount));

            bool confirmed = InputHelper.ReadValue("Silmək istədiyinizə əminsiniz? (b/x)", InputValidator.ValidateYesNo);
            if (!confirmed)
            {
                ConsoleHelper.Info(ResponseMessage.DeleteCancelled);
                return;
            }

            _tourService.Delete(id);
            ConsoleHelper.Success(ResponseMessage.DeleteSuccess);
        }
        private void Search()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            List<Tour> result = InputHelper.ReadValue("Axtarış sözü (ad və ya istiqamət)",
                                                      input => _tourService.SearchTours(input));
            if (result.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoResult);
                return;
            }

            PrintTours(result);
        }

        private void Filter()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            string? destination = InputHelper.ReadValue("İstiqamət (Enter = keç)", input => input);
            decimal? minPrice = InputHelper.ReadValue("Minimum qiymət (Enter = keç)",
                                                      input => _tourService.ValidateFilterPrice(input));
            decimal? maxPrice = InputHelper.ReadValue("Maksimum qiymət (Enter = keç)",
                                                      input => _tourService.ValidateFilterPrice(input, minPrice));
            DateTime? dateFrom = InputHelper.ReadValue("Başlanğıc tarix (Enter = keç)",
                                                       input => InputValidator.ValidateOptionalDate(input));
            DateTime? dateTo = InputHelper.ReadValue("Son tarix (Enter = keç)",
                                                     input => InputValidator.ValidateOptionalDate(input, dateFrom));
            List<Tour> result = _tourService.FilterTours(destination, minPrice, maxPrice, dateFrom, dateTo, 1);
            if (result.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoResult);
                return;
            }

            int sortChoice = InputHelper.ReadValue("Qiymətə görə sıralama (1 artan, 2 azalan)",
                                                   InputValidator.ValidateSortChoice);
            if (sortChoice == 2)
                result = _tourService.FilterTours(destination, minPrice, maxPrice, dateFrom, dateTo, sortChoice);

            PrintTours(result);
        }
        private void ShowAvailableSeats()
        {
            List<Tour> tours = _tourService.GetAll();
            if (tours.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            PrintTours(tours);
            Tour? tour = InputHelper.ReadEntity<Tour>("Turun Id-si", _tourService.GetById);
            if (tour == null)
                return;

            int freeSeats = _tourService.GetAvailableSeats(tour.Id);

            ConsoleHelper.Info($"{tour.Name}: {freeSeats} boş yer (tutum: {tour.Capacity}).");
        }

        private void ShowMostBooked()
        {
            if (_tourService.GetAll().Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoToursCreateFirst);
                return;
            }

            int topCount = InputHelper.ReadValue("Neçə tur göstərilsin",
                input => InputValidator.ValidatePositiveInt(input, ResponseMessage.TopCountMustBePositive));

            List<(string Name, int BookedSeats)> result = _tourService.GetMostBookedTours(topCount);
            if (result.Count == 0)
            {
                ConsoleHelper.Info(ResponseMessage.NoResult);
                return;
            }

            int place = 1;
            foreach ((string Name, int BookedSeats) item in result)
            {
                Console.WriteLine($"{place}. {item.Name} — {item.BookedSeats} yer");
                place++;
            }
        }
    }
}
