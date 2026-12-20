using System.Text;
using Repository.Repositories;
using Service.Helpers.Constants;
using Service.Services;
using TourBooking.Controllers;
using TourBooking.Helpers;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Logo.Show();

TourRepository tourRepository = new TourRepository();
BookingRepository bookingRepository = new BookingRepository();

TourService tourService = new TourService(tourRepository);
BookingService bookingService = new BookingService(bookingRepository, tourRepository);

TourController tourController = new TourController(tourService);
BookingController bookingController = new BookingController(bookingService, tourService);

while (true)
{
    ConsoleHelper.Title("TUR REZERVASİYA SİSTEMİ");
    Console.WriteLine("1. Turlar");
    Console.WriteLine("2. Rezervasiyalar");
    Console.WriteLine("0. Çıxış");

    int choice = InputHelper.ReadMenuChoice(2);

    try
    {
        switch (choice)
        {
            case 1:
                tourController.ShowMenu();
                break;
            case 2:
                bookingController.ShowMenu();
                break;
            case 0:
                ConsoleHelper.Info(ResponseMessage.ExitMessage);
                return;
        }
    }
    catch (Exception)
    {
        ConsoleHelper.Error(ResponseMessage.UnexpectedError);
    }
}