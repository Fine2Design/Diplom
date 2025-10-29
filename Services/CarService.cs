using Microsoft.EntityFrameworkCore;
using AutomatedVehicleDirectory.Data;
using AutomatedVehicleDirectory.Models;

namespace AutomatedVehicleDirectory.Services
{
    public class CarService
    {
        private readonly ApplicationDbContext _context;

        public CarService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Car>> GetAllCarsAsync()
        {
            return await _context.Cars.OrderBy(c => c.Manufacturer).ThenBy(c => c.Year).ToListAsync();
        }

        public async Task<Car?> GetCarByIdAsync(int id)
        {
            return await _context.Cars.FindAsync(id);
        }

        public async Task<Car?> GetCarByVinAsync(string vin)
        {
            return await _context.Cars.FirstOrDefaultAsync(c => c.VIN == vin);
        }

        public async Task<bool> AddCarAsync(Car car)
        {
            if (await _context.Cars.AnyAsync(c => c.VIN == car.VIN))
            {
                Console.WriteLine("Ошибка: Автомобиль с таким VIN уже существует.");
                return false;
            }

            try
            {
                _context.Cars.Add(car);
                await _context.SaveChangesAsync();
                Console.WriteLine("Автомобиль успешно добавлен!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении автомобиля: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateCarAsync(Car car)
        {
            var existingCar = await _context.Cars.FindAsync(car.Id);
            if (existingCar == null)
            {
                Console.WriteLine("Ошибка: Автомобиль не найден.");
                return false;
            }

            if (car.VIN != existingCar.VIN && await _context.Cars.AnyAsync(c => c.VIN == car.VIN))
            {
                Console.WriteLine("Ошибка: Автомобиль с таким VIN уже существует.");
                return false;
            }

            try
            {
                existingCar.VIN = car.VIN;
                existingCar.EnginePower = car.EnginePower;
                existingCar.BodyType = car.BodyType;
                existingCar.Doors = car.Doors;
                existingCar.Manufacturer = car.Manufacturer;
                existingCar.Year = car.Year;

                await _context.SaveChangesAsync();
                Console.WriteLine("Автомобиль успешно обновлен!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении автомобиля: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteCarAsync(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null)
            {
                Console.WriteLine("Ошибка: Автомобиль не найден.");
                return false;
            }

            try
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
                Console.WriteLine("Автомобиль успешно удален!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении автомобиля: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Car>> SearchCarsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllCarsAsync();
            }

            var term = searchTerm.ToLower();
            return await _context.Cars
                .Where(c => c.VIN.ToLower().Contains(term) ||
                           c.Manufacturer.ToLower().Contains(term) ||
                           c.BodyType.ToLower().Contains(term) ||
                           c.Year.ToString().Contains(term))
                .OrderBy(c => c.Manufacturer)
                .ThenBy(c => c.Year)
                .ToListAsync();
        }

        public void DisplayCar(Car car)
        {
            Console.WriteLine($"ID: {car.Id}");
            Console.WriteLine($"VIN: {car.VIN}");
            Console.WriteLine($"Производитель: {car.Manufacturer}");
            Console.WriteLine($"Год: {car.Year}");
            Console.WriteLine($"Тип кузова: {car.BodyType}");
            Console.WriteLine($"Количество дверей: {car.Doors}");
            Console.WriteLine($"Мощность двигателя: {car.EnginePower} л.с.");
            Console.WriteLine(new string('-', 40));
        }

        public void DisplayCars(List<Car> cars)
        {
            if (!cars.Any())
            {
                Console.WriteLine("Автомобили не найдены.");
                return;
            }

            Console.WriteLine($"Найдено автомобилей: {cars.Count}");
            Console.WriteLine(new string('=', 50));
            foreach (var car in cars)
            {
                DisplayCar(car);
            }
        }
    }
}
