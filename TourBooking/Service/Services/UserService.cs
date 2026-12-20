using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public string ValidateFullName(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(ResponseMessage.FullNameRequired);

            string fullName = Regex.Replace(input.Trim(), @"\s+", " ");

            string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                throw new ValidationException(ResponseMessage.FullNameTwoParts);

            if (!Regex.IsMatch(fullName, @"^[\p{L}' -]+$") || parts.Any(part => !part.Any(char.IsLetter)))
                throw new ValidationException(ResponseMessage.FullNameInvalid);

            if (fullName.Length > 100)
                throw new ValidationException(ResponseMessage.TextTooLong);

            return fullName;
        }

        public string ValidateEmail(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(ResponseMessage.EmailRequired);

            string email = input.Trim().ToLowerInvariant();

            if (email.Length > 100)
                throw new ValidationException(ResponseMessage.TextTooLong);

            if (!Regex.IsMatch(email, @"^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$"))
                throw new ValidationException(ResponseMessage.EmailInvalid);

            return email;
        }

        public void CheckEmailAvailable(string email)
        {
            if (_userRepository.GetByEmail(email) != null)
                throw new ValidationException(ResponseMessage.EmailAlreadyExists);
        }

        public string ValidatePassword(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ValidationException(ResponseMessage.PasswordRequired);

            if (input.Length < 8 || !input.Any(char.IsUpper) || !input.Any(char.IsLower)
                || !input.Any(char.IsDigit) || input.All(char.IsLetterOrDigit))
                throw new ValidationException(ResponseMessage.PasswordWeak);

            return input;
        }

        public void ValidateConfirmPassword(string? confirmPassword, string password)
        {
            if (string.IsNullOrEmpty(confirmPassword))
                throw new ValidationException(ResponseMessage.ConfirmPasswordRequired);

            if (confirmPassword != password)
                throw new ValidationException(ResponseMessage.PasswordsDoNotMatch);
        }
        public void Register(User user, string password, string confirmPassword)
        {
            user.FullName = ValidateFullName(user.FullName);
            user.Email = ValidateEmail(user.Email);
            CheckEmailAvailable(user.Email);
            ValidatePassword(password);
            ValidateConfirmPassword(confirmPassword, password);

            user.PasswordHash = HashPassword(password);
            _userRepository.Create(user);
        }

        public User Login(string? email, string? password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException(ResponseMessage.EmailRequired);

            if (string.IsNullOrEmpty(password))
                throw new ValidationException(ResponseMessage.PasswordRequired);

            User? user = _userRepository.GetByEmail(email.Trim().ToLowerInvariant());
            if (user == null || user.PasswordHash != HashPassword(password))
                throw new ValidationException(ResponseMessage.LoginFailed);

            return user;
        }

        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
