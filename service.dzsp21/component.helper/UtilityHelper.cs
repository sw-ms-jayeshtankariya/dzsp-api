using System;
using System.Text.RegularExpressions;

namespace component.helper
{
    public static class UtilityHelper
    {
        /// <summary>
        /// Mask
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>        
        public static string Mask(this string value, string mask)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                Regex regex = new Regex("[a-zA-Z0-9]");
                return regex.Replace(value, mask);
            }
            return string.Empty;
        }

        public static string Format(this DateTime value, bool isDateOnly = true)
        {
            var dateTime = $"{value.ToString("MM").PadLeft(2, '0')}/{value.ToString("dd").PadLeft(2, '0')}/{value.ToString("yyyy").PadLeft(4, '0')}";
            if (!isDateOnly)
            {
                dateTime += $" {value.ToString("hh").PadLeft(2, '0')}:{value.ToString("mm").PadLeft(2, '0')} {value.ToString("tt")}";
            }
            return dateTime;
        }
        public static string FormatDate(this DateTime value)
        {
            return $"{value.ToString("MM").PadLeft(2, '0')}/{value.ToString("dd").PadLeft(2, '0')}/{value.ToString("yyyy").PadLeft(4, '0')}";
        }
        public static string FormatTime(this DateTime value)
        {
            return $" {value.ToString("hh").PadLeft(2, '0')}:{value.ToString("mm").PadLeft(2, '0')} {value.ToString("tt")}";
        }
    }
}
