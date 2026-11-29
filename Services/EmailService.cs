namespace ProductStore.Services
{
    public class EmailService : IEmailService
    {
        public Task SendAsync(string email, string message)
        {
            // Send Email 
            Console.WriteLine($"{message} For Email: {email}"); 
            return Task.CompletedTask;
        }
    }
}
