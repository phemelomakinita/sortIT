
using System.Globalization;

namespace sortIT.Services
{
    public class DueDateParser : IDueDateParser
    {
        public DateTime? Parse(string? dueDate, DateTime referenceDate)
        {
            if (string.IsNullOrWhiteSpace(dueDate))
                return null;

            string value = dueDate.Trim().ToLowerInvariant();

            DateTime reference = referenceDate.Date;

            switch (value)
            {
                case "today":
                    return reference;

                case "tomorrow":
                    return reference.AddDays(1);

                case "yesterday":
                    return reference.AddDays(-1);
            }

            // Explicit calendar dates.
            string[] formats =
            [
                "d MMMM yyyy",
                "d MMM yyyy",
                "yyyy-MM-dd"
            ];

            if (DateTime.TryParseExact(
                value,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime parsedDate))
            {
                return parsedDate.Date;
            }

            // Relative weekday expressions.
            bool isNextWeek = value.StartsWith("next ");

            string weekdayText = isNextWeek
                ? value[5..]
                : value;

            if (!Enum.TryParse<DayOfWeek>(
                weekdayText, true, out var weekday))
            {
                return null;
            }

            if (isNextWeek)
            {
                int daysUntilNextMonday =
                    7 - ((int)reference.DayOfWeek + 6) % 7;

                DateTime nextMonday =
                    reference.AddDays(daysUntilNextMonday);

                int weekdayOffset =
                    ((int)weekday + 6) % 7;

                return nextMonday.AddDays(weekdayOffset);
            }

            int daysUntil =
                ((int)weekday - (int)reference.DayOfWeek + 7) % 7;

            return reference.AddDays(daysUntil);
        }
    }
}
