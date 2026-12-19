using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validators;

namespace TourBooking.Helpers
{
    public static class InputHelper
    {
        public static T ReadValue<T>(string prompt, Func<string?, T> validate)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string? input = ReadLineOrExit();

                try
                {
                    return validate(input);
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        public static T ReadValue<T>(string prompt, Func<string?, T> validate, T currentValue, string currentText)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentText}]: ");
                string? input = ReadLineOrExit();

                if (string.IsNullOrWhiteSpace(input))
                    return currentValue;

                try
                {
                    return validate(input);
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
            }
        }

        public static T? ReadEntity<T>(string prompt, Func<int, T> load) where T : class
        {
            return ReadValue<T?>($"{prompt} (0 = geri)", input =>
            {
                int id = InputValidator.ValidateIdOrBack(input);
                if (id == 0)
                    return null;

                return load(id);
            });
        }

        public static int ReadMenuChoice(int maxChoice)
        {
            return ReadValue("Seçim", input =>
            {
                string text = input?.Trim() ?? string.Empty;

                if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int choice)
                    || choice > maxChoice
                    || text != choice.ToString())
                    throw new ValidationException(ResponseMessage.InvalidMenuChoice);

                return choice;
            });
        }

        private static string? ReadLineOrExit()
        {
            string? input = Console.ReadLine();

            if (input == null)
                Environment.Exit(0);

            return input;
        }
    }
}
