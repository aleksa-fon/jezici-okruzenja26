using JorisKonzolnaAplikacija.Modeli;
using JorisKonzolnaAplikacija.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace JorisKonzolnaAplikacija
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ServiceCollection services = new ServiceCollection();
            services.AddSingleton<IStudentRepository, InMemoryRepository>();
            var serviceProvider = services.BuildServiceProvider();

            var mainController = new MainController();
            mainController.Start(serviceProvider);
        }
    }
}
