using System.Globalization;

namespace ISeaAPI.Helpers
{
    public static class StringHelper
    {
        public const string DATE_FORMAT = "yyyyMMdd";
        public const string YYYYMM_FORMAT = "yyyyMM";
        public const string FROM_MOBILE_DATE_FORMAT = "yyyy-MM-dd";
        public static string Left(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            maxLength = Math.Abs(maxLength);

            return (value.Length <= maxLength
                   ? value
                   : value.Substring(0, maxLength)
                   );
        }

        public static string Right(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            maxLength = Math.Abs(maxLength);

            return (value.Length <= maxLength
                   ? value
                   : value.Substring(value.Length - maxLength, maxLength)
                   );
        }

        public static string FormatDate(this string value, string toDateFormat, string fromDateFormat = DATE_FORMAT)
        {
            if (value == "") return "";
            DateTime dtm = DateTime.ParseExact(value, fromDateFormat, CultureInfo.InvariantCulture);
            return dtm.ToString(toDateFormat).Trim();
        }

        public static string AddDate(this string value, int addYear = 0, int addMonth = 0, int addDay = 0, string dateFormat = DATE_FORMAT)
        {
            DateTime dtm = DateTime.ParseExact(value, dateFormat, CultureInfo.InvariantCulture);
            dtm = dtm.AddYears(addYear).AddMonths(addMonth).AddDays(addDay);

            return dtm.ToString(dateFormat).Trim();
        }

        // add by daus 20210511
        public static bool isNumeric(this string par)
        {
            int test;
            return int.TryParse(par, out test);
        }
        public static bool isNumericFloat(this string par)
        {
            double test;
            return double.TryParse(par, out test);
        }
        public static string formatQty(this double par)
        {
            return string.Format("{0:#,##0.##}", par);
        }

        public static string CalculateDate(this string date1, string date2, string dateFormat = DATE_FORMAT)
        {
            DateTime dtm1 = DateTime.ParseExact(date1, dateFormat, CultureInfo.InvariantCulture);
            DateTime dtm2 = DateTime.ParseExact(date2, dateFormat, CultureInfo.InvariantCulture);
            double dtm3 = 0;
            try
            {
                dtm3 = (dtm1.Date - dtm2.Date).TotalDays;
            }
            catch (Exception)
            {

                return dtm3.ToString();
            }
            return dtm3.ToString().Trim();
        }
        // end add

        // add by daus 20231023

        public static string getSafeAmount(string parAmt)
        {
            return parAmt.Replace(",", "");
        }

        //end add
        public static string GetTimeAgo(DateTime fromDate, DateTime toDate)
        {

            TimeSpan timeDifference = toDate - fromDate;

            if (timeDifference.TotalSeconds < 60)
            {
                return $"{(int)timeDifference.TotalSeconds} seconds ago";
            }
            else if (timeDifference.TotalMinutes < 60)
            {
                return $"{(int)timeDifference.TotalMinutes} minutes ago";
            }
            else if (timeDifference.TotalHours < 24)
            {
                return $"{(int)timeDifference.TotalHours} hours ago";
            }
            else if (timeDifference.TotalDays < 7)
            {
                return $"{(int)timeDifference.TotalDays} days ago";
            }
            else if (timeDifference.TotalDays < 30)
            {
                return $"{(int)(timeDifference.TotalDays / 7)} weeks ago";
            }
            else if (timeDifference.TotalDays < 365)
            {
                return $"{(int)(timeDifference.TotalDays / 30)} months ago";
            }
            else
            {
                return $"{(int)(timeDifference.TotalDays / 365)} years ago";
            }
        }


        public static string formatNPWP(string par)
        {
            if (par == null) return string.Empty;
            if (par.Length == 20)
                return par;
            if (par.Length < 15)
                return par; // Not enough length to format, return as is

            // Format: 12.345.678.9-012.345
            // Indexes: 0-1, 2-4, 5-7, 8, 9-11, 12-14
            return $"{par.Substring(0, 2)}.{par.Substring(2, 3)}.{par.Substring(5, 3)}.{par.Substring(8, 1)}-{par.Substring(9, 3)}.{par.Substring(12, 3)}";
        }


        public static string formatInvoice(string parInInvoiceNo)
        {
            if (parInInvoiceNo == null) return string.Empty;
            string trimmed = parInInvoiceNo.Trim();

            if (trimmed.isNumericFloat())
            {
                if (trimmed.Length == 10)
                {
                    return trimmed.Left(2) + "." + trimmed.Right(8);
                }
                else if (trimmed.Length == 13)
                {
                    return trimmed.Left(3) + "-" + trimmed.Substring(3, 2) + "." + trimmed.Right(8);
                }
                else if (trimmed.Length == 16)
                {
                    return trimmed.Left(3) + "." + trimmed.Substring(3, 3) + "-" + trimmed.Substring(6, 2) + "." + trimmed.Right(8);
                }
                else
                {
                    return trimmed;
                }
            }
            else if (trimmed.Contains("FPS"))
            {
                if (trimmed.Length == 10)
                {
                    return trimmed;
                }
                else if (trimmed.Length == 13)
                {
                    return trimmed.Right(10);
                }
                else if (trimmed.Length == 16)
                {
                    return trimmed.Right(10);
                }
                else
                {
                    return trimmed;
                }
            }
            else // as is
            {
                return trimmed;
            }
        }

        public static string date_yyyyMMdd_2_LongDateIndonesian(string parDate)
        {
            if (string.IsNullOrWhiteSpace(parDate)) return string.Empty;
            parDate = parDate.Trim();
            if (parDate.Length != 8) return parDate; // Expecting "yyyyMMdd" format

            string day = parDate.Substring(6, 2);
            string monthNum = parDate.Substring(4, 2);
            string year = parDate.Substring(0, 4);

            string monthName = "";
            switch (monthNum)
            {
                case "01": monthName = "Januari"; break;
                case "02": monthName = "Februari"; break;
                case "03": monthName = "Maret"; break;
                case "04": monthName = "April"; break;
                case "05": monthName = "Mei"; break;
                case "06": monthName = "Juni"; break;
                case "07": monthName = "Juli"; break;
                case "08": monthName = "Agustus"; break;
                case "09": monthName = "September"; break;
                case "10": monthName = "Oktober"; break;
                case "11": monthName = "November"; break;
                case "12": monthName = "Desember"; break;
                default: monthName = ""; break;
            }

            return $"{int.Parse(day)} {monthName} {year}";
        }

        public static string date_yyyyMMdd_2_LongDateEnglish(string parDate)
        {
            if (string.IsNullOrWhiteSpace(parDate)) return string.Empty;
            parDate = parDate.Trim();
            if (parDate.Length != 8) return parDate; // Expecting "yyyyMMdd" format

            string day = parDate.Substring(6, 2);
            string monthNum = parDate.Substring(4, 2);
            string year = parDate.Substring(0, 4);

            string monthName = "";
            switch (monthNum)
            {
                case "01": monthName = "January"; break;
                case "02": monthName = "February"; break;
                case "03": monthName = "March"; break;
                case "04": monthName = "April"; break;
                case "05": monthName = "May"; break;
                case "06": monthName = "June"; break;
                case "07": monthName = "July"; break;
                case "08": monthName = "August"; break;
                case "09": monthName = "September"; break;
                case "10": monthName = "October"; break;
                case "11": monthName = "November"; break;
                case "12": monthName = "December"; break;
                default: monthName = ""; break;
            }

            return $"{int.Parse(day)} {monthName} {year}";
        }

        public static string Mid(string input, int start, int length)
        {
            if (string.IsNullOrEmpty(input) || start < 1 || length < 0 || start > input.Length)
                return string.Empty;
            // C# is 0-based, VB is 1-based, so subtract 1 from start
            if (start - 1 + length > input.Length)
                length = input.Length - (start - 1);
            return input.Substring(start - 1, length);
        }

        public static string Trim(string input)
        {
            return input?.Trim() ?? string.Empty;
        }

        public static string FormatAmt(decimal amount)
        {
            // You can adjust the formatting as needed
            return amount.ToString("#,##0.00");
        }

        public static string formatTax(string parInTaxNo)
        {
            // parameter 1: 0001900000001 (InvoiceCode + Year + InvoiceNo)
            // parameter 2: 0100001900000001 (TransCode + ModStatus + InvoiceCode + Year + InvoiceNo)
            if (parInTaxNo.isNumericFloat())
            {
                if (parInTaxNo.Trim().Length == 10)
                {
                    return parInTaxNo.Trim().Left(2) + "." + parInTaxNo.Trim().Right(8);
                }
                else if (parInTaxNo.Trim().Length == 13)
                {
                    return parInTaxNo.Trim().Left(3) + "-" + StringHelper.Mid(parInTaxNo.Trim(), 4, 2) + "." + parInTaxNo.Trim().Right(8);
                }
                else if (parInTaxNo.Trim().Length == 16)
                {
                    return parInTaxNo.Trim().Left(3) + "." + StringHelper.Mid(parInTaxNo.Trim(), 4, 3) + "-" + StringHelper.Mid(parInTaxNo.Trim(), 7, 2) + "." + parInTaxNo.Trim().Right(8);
                }
                else
                {
                    return parInTaxNo;
                }
            }
            else if (parInTaxNo.Contains("FPS"))
            {
                if (parInTaxNo.Trim().Length == 10)
                {
                    return parInTaxNo;
                }
                else if (parInTaxNo.Trim().Length == 13)
                {
                    return parInTaxNo.Right(10);
                }
                else if (parInTaxNo.Trim().Length == 16)
                {
                    return parInTaxNo.Right(10);
                }
                else
                {
                    return parInTaxNo;
                }
            }
            else // as is
            {
                return parInTaxNo;
            }
        }


        public static string SafeSubstring(this string value, int startIndex, int length)
        {
            return new string((value ?? string.Empty).Skip(startIndex).Take(length).ToArray());
        }
    }
}
