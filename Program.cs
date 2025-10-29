using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using AutomatedVehicleDirectory.Data;
using AutomatedVehicleDirectory.Services;
using AutomatedVehicleDirectory.Helpers;

namespace AutomatedVehicleDirectory
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                // Настройка конфигурации
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // Настройка подключения к базе данных
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                optionsBuilder.UseNpgsql(connectionString);

                // Создание контекста базы данных
                using var context = new ApplicationDbContext(optionsBuilder.Options);

                // Проверка подключения к базе данных
                try
                {
                    await context.Database.EnsureCreatedAsync();
                    Console.WriteLine("Подключение к базе данных установлено успешно.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка подключения к базе данных: {ex.Message}");
                    Console.WriteLine("Убедитесь, что:");
                    Console.WriteLine("1. PostgreSQL запущен");
                    Console.WriteLine("2. База данных 'VehicleDirectory' создана");
                    Console.WriteLine("3. Параметры подключения в appsettings.json корректны");
                    Console.WriteLine("Нажмите любую клавишу для выхода...");
                    Console.ReadKey();
                    return;
                }

                // Создание сервисов
                var authService = new AuthService(context);
                var carService = new CarService(context);
                var menuHelper = new MenuHelper(authService, carService);

                // Запуск главного меню
                await menuHelper.ShowMainMenuAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }
}
