namespace FriendHRHub.Api.Helpers
{
    public static class NumberToWordsConverter
    {
        private static readonly string[] UnitsMap =
            { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
          "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };

        private static readonly string[] TensMap =
            { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        public static string ConvertToWords(int number)
        {
            if (number == 0)
                return "Zero";

            if (number < 20)
                return UnitsMap[number];

            if (number < 100)
                return TensMap[number / 10] + ((number % 10 > 0) ? " " + UnitsMap[number % 10] : "");

            if (number < 1000)
                return UnitsMap[number / 100] + " Hundred" + ((number % 100 > 0) ? " and " + ConvertToWords(number % 100) : "");

            if (number < 1000000)
                return ConvertToWords(number / 1000) + " Thousand" + ((number % 1000 > 0) ? " " + ConvertToWords(number % 1000) : "");

            return ConvertToWords(number / 1000000) + " Million" + ((number % 1000000 > 0) ? " " + ConvertToWords(number % 1000000) : "");
        }
    }


    public static class NumberToBanglaWordsConverter
    {
        private static readonly string[] UnitsMap = { "শূন্য", "এক", "দুই", "তিন", "চার", "পাঁচ", "ছয়", "সাত", "আট", "নয়", "দশ",
                                                  "এগারো", "বারো", "তেরো", "চৌদ্দ", "পনেরো", "ষোল", "সতেরো", "আঠারো", "ঊনিশ" };
        private static readonly string[] TensMap = { "শূন্য", "দশ", "বিশ", "ত্রিশ", "চল্লিশ", "পঞ্চাশ", "ষাট", "সত্তর", "আশি", "নব্বই" };

        public static string ConvertToWords(int number)
        {
            if (number == 0) return "শূন্য";
            if (number < 20) return UnitsMap[number];

            if (number < 100)
                return TensMap[number / 10] + ((number % 10 > 0) ? " " + UnitsMap[number % 10] : "");

            if (number < 1000)
                return UnitsMap[number / 100] + " শত" + ((number % 100 > 0) ? " " + ConvertToWords(number % 100) : "");

            if (number < 100000)
                return ConvertToWords(number / 1000) + " হাজার" + ((number % 1000 > 0) ? " " + ConvertToWords(number % 1000) : "");

            if (number < 10000000)
                return ConvertToWords(number / 100000) + " লাখ" + ((number % 100000 > 0) ? " " + ConvertToWords(number % 100000) : "");

            return ConvertToWords(number / 10000000) + " কোটি" + ((number % 10000000 > 0) ? " " + ConvertToWords(number % 10000000) : "");
        }
    }


}
