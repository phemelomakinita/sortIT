
namespace sortIT.Services
{
    public interface IDueDateParser
    {
        DateTime? Parse(string? dueDate, DateTime referenceDate);
    }
}
