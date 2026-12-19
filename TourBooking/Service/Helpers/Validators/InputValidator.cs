using System.Globalization;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;

namespace Service.Helpers.Validators
{
    public static class InputValidator
    {
        public static int ValidatePositiveInt(string? input, string message)
        {
            if (!int.TryParse(input?.Trim(), out int value))
                throw new ValidationException(ResponseMessage.InvalidInput);

            if (value <= 0)
                throw new ValidationException(message);

            return value;
        }

        public static int ValidateId(string? input)
        {
            return ValidatePositiveInt(input, ResponseMessage.IdMustBePositive);
        }

        public static int ValidateIdOrBack(string? input)
        {
            if (input?.Trim() == "0")
                return 0;

            return ValidateId(input);
        }

        public static DateTime? ValidateOptionalDate(string? input, DateTime? dateFrom = null)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            if (!DateTime.TryParseExact(input.Trim(), "d.M.yyyy", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime date))
                throw new ValidationException(ResponseMessage.InvalidDateFormat);

            if (dateFrom != null && date < dateFrom)
                throw new ValidationException(ResponseMessage.DateFromAfterTo);

            return date;
        }

        public static int ValidateSortChoice(string? input)
        {
            string? text = input?.Trim();

            if (text == "1")
                return 1;
            if (text == "2")
                return 2;

            throw new ValidationException(ResponseMessage.InvalidSortChoice);
        }

        public static bool ValidateYesNo(string? input)
        {
            string? text = input?.Trim().ToLower();

            if (text == "b")
                return true;
            if (text == "x")
                return false;

            throw new ValidationException(ResponseMessage.YesNoInvalid);
        }

    }
}
