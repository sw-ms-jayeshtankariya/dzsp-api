using component.common.model.Struct;
using component.exception;

using System;
using System.Linq;
using System.Text.RegularExpressions;

using static component.common.model.Struct.CommonException;
using static component.helper.EnumHelper;

namespace component.helper
{
    public class ValidationHelper
    {
        public ValidationHelper()
        {

        }
        public void _validateRequiredField(string name, string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new BadRequestCustomException(CommonException.REQUIRED_FIELD, name);
        }
        public void _validateRequiredField(string name, string[] values)
        {
            if (values == null || values.Length == 0)
                throw new BadRequestCustomException(CommonException.REQUIRED_FIELD, name);
        }
        public void _validateAccountStatus(string name, int value)
        {
            if (value <= (int)AccountStatus.NotFound || value > (int)AccountStatus.Terminated)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, name);
        }
        public void _validatePassword(string name, string value, bool checkRequired = true)
        {
            if (checkRequired)
                _validateRequiredField(name, value);

            int minimumLength = 15;
            //string specialCharacters = @"!@#$%^&*()-_=+[]{};:'""|,.<>/?";
            string specialCharacters = @"~`!@#$%^&*()_-+=|\{[]}:;""'<,.>?/";
            Regex alphanumericRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).*$");

            var errorCode = string.Empty;
            if (value.Length < minimumLength)
                errorCode = CommonException.MINIMUM_LENGTH;
            else if (!value.Any(char.IsUpper))
                errorCode = CommonException.Password.REQUIRE_UPPER_CASE;
            else if (!value.Any(char.IsDigit))
                errorCode = CommonException.Password.REQUIRE_DIGIT;
            else if (!value.Intersect(specialCharacters).Any())
                errorCode = CommonException.Password.REQUIRE_SPECIAL_CHARACTER;
            else if (!alphanumericRegex.IsMatch(value))
                errorCode = CommonException.Password.REQUIRE_LOWER_CASE;

            if (!string.IsNullOrEmpty(errorCode))
                throw new BadRequestCustomException(errorCode, name);
        }
        public void _validateEmail(string name, string value, bool checkRequired = true)
        {
            Regex emailRegex = new Regex(@"^[\w-]+(\.[\w-]+)*@([\w-]+\.)+[a-zA-Z]{2,7}$");

            if (checkRequired)
                _validateRequiredField(name, value);

            if (!string.IsNullOrEmpty(value) && !emailRegex.IsMatch(value))
                throw new BadRequestCustomException(CommonException.INVALID_FORMAT, name);
        }
        public void _validateZipCode(string name, string value, bool checkRequired = true)
        {
            if (checkRequired)
                _validateRequiredField(name, value);

            else if (int.TryParse(value, out int iZipCode) && iZipCode.ToString().Length != 5)
                throw new BadRequestCustomException(CommonException.INVALID_FORMAT, name);
        }
        public void _validateYear(string name, string value, bool checkRequired = true)
        {
            if (checkRequired)
                _validateRequiredField(name, value);

            else if (int.TryParse(value, out int iYear) && iYear.ToString().Length != 4)
                throw new BadRequestCustomException(CommonException.INVALID_FORMAT, name);
        }
        public void _validatePositiveNumber(string name, int value)
        {
            if (value <= 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, name);
        }
        public void _validateDateTime(string name, string value, bool checkRequired = true)
        {
            if (checkRequired)
                _validateRequiredField(name, value);

            else if (DateTime.TryParse(value, out DateTime dDateTime) && dDateTime.Date < DateTime.Now.Date)
                _validatePastDateTime(name, dDateTime);
        }
        public void _validatePastDateTime(string name, DateTime value)
        {
            if (value < DateTime.Now.Date)
                throw new BadRequestCustomException(CommonException.INVALID, name);
        }
        public void _validatePhoneNumber(string name, string value, bool checkRequired = true)
        {
            if (checkRequired)
                _validateRequiredField(name, value);

            if (value == null || value.Length != 10)
                throw new BadRequestCustomException(CommonException.INVALID_LENGTH, name);
            else if (!value.All(char.IsDigit))
                throw new BadRequestCustomException(CommonException.INVALID_FORMAT, name);
        }
        public void _validatePasswordMatch(string passowrd, string confirmpassword, bool checkRequired = true)
        {
            if (checkRequired)
            {
                _validateRequiredField(passowrd, passowrd);
                _validateRequiredField(confirmpassword, confirmpassword);
            }
            if (!passowrd.Equals(confirmpassword))
                throw new BadRequestCustomException(Password.PASSWORD_MISMATCH, passowrd);

        }

        public string GetFormattedDateTime(DateTime dateTime, TimeOnly? timeOnly)
        {
            if (timeOnly == null)
                return dateTime.Date.FormatDate();
            return dateTime.Date.AddHours(timeOnly.Value.Hour).AddMinutes(timeOnly.Value.Minute).Format(false);
        }
    }
}
