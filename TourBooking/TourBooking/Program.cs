using System.Text;
using Domain.Models;
using Repository.Repositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services;
using TourBooking.Controllers;
using TourBooking.Helpers;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Logo.Show();

TourRepository tourRepository = new TourRepository();
BookingRepository bookingRepository = new BookingRepository();
UserRepository userRepository = new UserRepository();

TourService tourService = new TourService(tourRepository);
BookingService bookingService = new BookingService(bookingRepository, tourRepository);
UserService userService = new UserService(userRepository);

TourController tourController = new TourController(tourService);
BookingController bookingController = new BookingController(bookingService, tourService);
AuthController authController = new AuthController(userService);

while (true)
{
    ConsoleHelper.Title("XOŞ GƏLMİSİNİZ");
    Console.WriteLine("1. Daxil ol");
    Console.WriteLine("2. Qeydiyyat");
    Console.WriteLine("0. Çıxış");

    int startChoice = InputHelper.ReadMenuChoice(2);
    if (startChoice == 0)
    {
        ConsoleHelper.Info(ResponseMessage.ExitMessage);
        return;
    }

    try
    {
        if (startChoice == 1)
        {
            User user = authController.Login();
            ShowMainMenu(user);
        }
        else
        {
            authController.Register();
        }
    }
    catch (ValidationException ex)
    {
        ConsoleHelper.Error(ex.Message);
        if (ex.Message == ResponseMessage.LoginFailed)
            ConsoleHelper.Info(ResponseMessage.RegisterFirst);
    }
    catch (Exception)
    {
        ConsoleHelper.Error(ResponseMessage.UnexpectedError);
    }
}

void ShowMainMenu(User user)
{
    ConsoleHelper.Info($"Xoş gəldiniz, {user.FullName}!");

    while (true)
    {
        ConsoleHelper.Title("TUR REZERVASİYA SİSTEMİ");
        Console.WriteLine("1. Turlar");
        Console.WriteLine("2. Rezervasiyalar");
        Console.WriteLine("0. Hesabdan çıx");

        int mainChoice = InputHelper.ReadMenuChoice(2);

        switch (mainChoice)
        {
            case 1:
                tourController.ShowMenu();
                break;
            case 2:
                bookingController.ShowMenu();
                break;
            case 0:
                ConsoleHelper.Info(ResponseMessage.LogoutSuccess);
                return;
        }
    }
}