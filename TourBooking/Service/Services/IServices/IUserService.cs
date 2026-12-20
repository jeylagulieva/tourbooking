using Domain.Models;

namespace Service.Services.IServices
{
    public interface IUserService
    {
        string ValidateFullName(string? input);
        string ValidateEmail(string? input);
        void CheckEmailAvailable(string email);
        string ValidatePassword(string? input);
        void ValidateConfirmPassword(string? confirmPassword, string password);

        void Register(User user, string password, string confirmPassword);
        User Login(string? email, string? password);
    }
}
