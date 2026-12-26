namespace sortIT.Services
{
    public interface ITaskService
    {
        Task<int> GetTotalTaskCountAsync();
    }
}
