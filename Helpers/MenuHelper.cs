using AutomatedVehicleDirectory.Models;
using AutomatedVehicleDirectory.Services;

namespace AutomatedVehicleDirectory.Helpers
{
    public class MenuHelper
    {
        private readonly AuthService _authService;
        private readonly CarService _carService;

        public MenuHelper(AuthService authService, CarService carService)
        {
            _authService = authService;
            _carService = carService;
        }

        public async Task ShowMainMenuAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== АВТОМАТИЗИРОВАННЫЙ СПРАВОЧНИК АВТОМОБИЛЕЙ ===");
                Console.WriteLine();
                Console.WriteLine("1. Вход");
                Console.WriteLine("2. Регистрация");
                Console.WriteLine("3. Выход");
                Console.WriteLine();
                Console.Write("Выберите опцию: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await HandleLoginAsync();
                        break;
                    case "2":
                        await HandleRegistrationAsync();
                        break;
                    case "3":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public async Task ShowUserMenuAsync()
        {
            while (_authService.IsLoggedIn)
            {
                Console.Clear();
                Console.WriteLine($"=== ПАНЕЛЬ ПОЛЬЗОВАТЕЛЯ - {_authService.CurrentUser!.Username} ===");
                Console.WriteLine();
                Console.WriteLine("1. Просмотр всех автомобилей");
                Console.WriteLine("2. Поиск автомобилей");
                Console.WriteLine("3. Выход из системы");
                Console.WriteLine();
                Console.Write("Выберите опцию: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await ShowAllCarsAsync();
                        break;
                    case "2":
                        await SearchCarsAsync();
                        break;
                    case "3":
                        _authService.Logout();
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public async Task ShowAdminMenuAsync()
        {
            while (_authService.IsLoggedIn)
            {
                Console.Clear();
                Console.WriteLine($"=== ПАНЕЛЬ АДМИНИСТРАТОРА - {_authService.CurrentUser!.Username} ===");
                Console.WriteLine();
                Console.WriteLine("1. Просмотр всех автомобилей");
                Console.WriteLine("2. Добавить автомобиль");
                Console.WriteLine("3. Редактировать автомобиль");
                Console.WriteLine("4. Удалить автомобиль");
                Console.WriteLine("5. Поиск автомобилей");
                Console.WriteLine("6. Выход из системы");
                Console.WriteLine();
                Console.Write("Выберите опцию: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        await ShowAllCarsAsync();
                        break;
                    case "2":
                        await AddCarAsync();
                        break;
                    case "3":
                        await EditCarAsync();
                        break;
                    case "4":
                        await DeleteCarAsync();
                        break;
                    case "5":
                        await SearchCarsAsync();
                        break;
                    case "6":
                        _authService.Logout();
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private async Task HandleLoginAsync()
        {
            Console.Clear();
            Console.WriteLine("=== ВХОД В СИСТЕМУ ===");
            Console.WriteLine();
            Console.Write("Имя пользователя: ");
            var username = Console.ReadLine();
            Console.Write("Пароль: ");
            var password = Console.ReadLine();

            if (await _authService.LoginAsync(username!, password!))
            {
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();

                if (_authService.IsAdmin)
                {
                    await ShowAdminMenuAsync();
                }
                else
                {
                    await ShowUserMenuAsync();
                }
            }
            else
            {
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        private async Task HandleRegistrationAsync()
        {
            Console.Clear();
            Console.WriteLine("=== РЕГИСТРАЦИЯ ===");
            Console.WriteLine();
            Console.Write("Имя пользователя: ");
            var username = Console.ReadLine();
            Console.Write("Пароль: ");
            var password = Console.ReadLine();

            await _authService.RegisterAsync(username!, password!);
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private async Task ShowAllCarsAsync()
        {
            Console.Clear();
            Console.WriteLine("=== ВСЕ АВТОМОБИЛИ ===");
            Console.WriteLine();

            var cars = await _carService.GetAllCarsAsync();
            _carService.DisplayCars(cars);

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private async Task SearchCarsAsync()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК АВТОМОБИЛЕЙ ===");
            Console.WriteLine();
            Console.Write("Введите поисковый запрос (VIN, производитель, тип кузова, год): ");
            var searchTerm = Console.ReadLine();

            var cars = await _carService.SearchCarsAsync(searchTerm!);
            _carService.DisplayCars(cars);

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private async Task AddCarAsync()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ АВТОМОБИЛЯ ===");
            Console.WriteLine();

            var car = new Car();

            Console.Write("VIN (17 символов): ");
            car.VIN = Console.ReadLine() ?? "";

            Console.Write("Производитель: ");
            car.Manufacturer = Console.ReadLine() ?? "";

            Console.Write("Год выпуска: ");
            if (int.TryParse(Console.ReadLine(), out int year))
                car.Year = year;

            Console.Write("Тип кузова: ");
            car.BodyType = Console.ReadLine() ?? "";

            Console.Write("Количество дверей: ");
            if (int.TryParse(Console.ReadLine(), out int doors))
                car.Doors = doors;

            Console.Write("Мощность двигателя (л.с.): ");
            if (int.TryParse(Console.ReadLine(), out int power))
                car.EnginePower = power;

            await _carService.AddCarAsync(car);
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private async Task EditCarAsync()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ АВТОМОБИЛЯ ===");
            Console.WriteLine();

            Console.Write("Введите ID автомобиля для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int carId))
            {
                Console.WriteLine("Неверный ID.");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                return;
            }

            var existingCar = await _carService.GetCarByIdAsync(carId);
            if (existingCar == null)
            {
                Console.WriteLine("Автомобиль не найден.");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Текущие данные автомобиля:");
            _carService.DisplayCar(existingCar);
            Console.WriteLine();

            var car = new Car { Id = existingCar.Id };

            Console.Write($"VIN (17 символов) [{existingCar.VIN}]: ");
            var vinInput = Console.ReadLine();
            car.VIN = string.IsNullOrEmpty(vinInput) ? existingCar.VIN : vinInput;

            Console.Write($"Производитель [{existingCar.Manufacturer}]: ");
            var manufacturerInput = Console.ReadLine();
            car.Manufacturer = string.IsNullOrEmpty(manufacturerInput) ? existingCar.Manufacturer : manufacturerInput;

            Console.Write($"Год выпуска [{existingCar.Year}]: ");
            var yearInput = Console.ReadLine();
            car.Year = string.IsNullOrEmpty(yearInput) ? existingCar.Year : int.Parse(yearInput);

            Console.Write($"Тип кузова [{existingCar.BodyType}]: ");
            var bodyTypeInput = Console.ReadLine();
            car.BodyType = string.IsNullOrEmpty(bodyTypeInput) ? existingCar.BodyType : bodyTypeInput;

            Console.Write($"Количество дверей [{existingCar.Doors}]: ");
            var doorsInput = Console.ReadLine();
            car.Doors = string.IsNullOrEmpty(doorsInput) ? existingCar.Doors : int.Parse(doorsInput);

            Console.Write($"Мощность двигателя (л.с.) [{existingCar.EnginePower}]: ");
            var powerInput = Console.ReadLine();
            car.EnginePower = string.IsNullOrEmpty(powerInput) ? existingCar.EnginePower : int.Parse(powerInput);

            await _carService.UpdateCarAsync(car);
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private async Task DeleteCarAsync()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ АВТОМОБИЛЯ ===");
            Console.WriteLine();

            Console.Write("Введите ID автомобиля для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int carId))
            {
                Console.WriteLine("Неверный ID.");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                return;
            }

            var car = await _carService.GetCarByIdAsync(carId);
            if (car == null)
            {
                Console.WriteLine("Автомобиль не найден.");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Автомобиль для удаления:");
            _carService.DisplayCar(car);
            Console.WriteLine();
            Console.Write("Вы уверены, что хотите удалить этот автомобиль? (да/нет): ");
            var confirmation = Console.ReadLine();

            if (confirmation?.ToLower() == "да" || confirmation?.ToLower() == "yes")
            {
                await _carService.DeleteCarAsync(carId);
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
