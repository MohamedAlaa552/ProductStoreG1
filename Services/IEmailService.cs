namespace ProductStore.Services
{
    public interface IEmailService
    {
        Task SendAsync(string email, string message);
    }
}
