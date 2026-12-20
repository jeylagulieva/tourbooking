using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;
using TourBooking.Helpers;

namespace TourBooking.Controllers
{
    public class AuthController
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        public void Register()
        {
            string fullName = InputHelper.ReadValue("Ad və soyad", _userService.ValidateFullName);
            string email = InputHelper.ReadValue("E-poçt", _userService.ValidateEmail);
            _userService.CheckEmailAvailable(email);

            string password = InputHelper.ReadValue("Şifrə", _userService.ValidatePassword);
            string confirmPassword = InputHelper.ReadValue<string>("Şifrənin təkrarı", input =>
            {
                _userService.ValidateConfirmPassword(input, password);
                return input!;
            });

            User user = new User { FullName = fullName, Email = email };
            _userService.Register(user, password, confirmPassword);
            ConsoleHelper.Success(ResponseMessage.RegisterSuccess);
        }

        public User Login()
        {
            string email = InputHelper.ReadValue("E-poçt", _userService.ValidateEmail);

            string password = InputHelper.ReadValue<string>("Şifrə", input =>
            {
                if (string.IsNullOrEmpty(input))
                    throw new ValidationException(ResponseMessage.PasswordRequired);
                return input;
            });

            User user = _userService.Login(email, password);
            ConsoleHelper.Success(ResponseMessage.LoginSuccess);
            return user;
        }
    }
}
