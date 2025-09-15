namespace HelloWorld
{
    public class MyRepository : IRepository
    {
        private readonly ILogger<MyRepository> logger;

        public MyRepository(ILogger<MyRepository> logger)
        {
            this.logger = logger;

            logger.LogInformation("New MyRepository");
        }
        public string TestFunc(string id) => $"Your ID : {id}";
    }
}
