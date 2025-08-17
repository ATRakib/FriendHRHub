namespace FriendHRHub.Api.Helpers
{
    public static class DateUtilities
    {

        public static string GetMonthName(int monthNumber)
        {
            string[] months = {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
            };

            if (monthNumber >= 1 && monthNumber <= 12)
            {
                string  monthsName = months[monthNumber - 1];
                return monthsName;
            }
            else
            {
                return "Invalid month number";
            }
        }



        public static string GetMonthAndDay(int monthNumber, int dayNumber)
        {
            string monthName = GetMonthName(monthNumber);

            // Check if the day is valid for the given month
            int daysInMonth = DateTime.DaysInMonth(2025, monthNumber);  // Consider 2025 as a normal year
            if (dayNumber >= 1 && dayNumber <= daysInMonth)
            {
                return $"{monthName} {dayNumber}";
            }
            else
            {
                return "Invalid day number";
            }
        }
    }
}
