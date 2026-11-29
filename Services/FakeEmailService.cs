namespace ProductStore.Services
{
    public class FakeEmailService : IEmailService
    {
        public int SentCount = 0;
        public string LastTo = "" ;
        public Task SendAsync(string email, string message)
        {
            SentCount++;
            LastTo = email;
            return Task.CompletedTask;
        }
    }
}
