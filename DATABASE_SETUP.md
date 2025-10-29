# Команды для настройки базы данных

## 1. Установка инструментов EF Core
```bash
dotnet tool install --global dotnet-ef
```

## 2. Создание миграции
```bash
dotnet ef migrations add InitialCreate
```

## 3. Применение миграции к базе данных
```bash
dotnet ef database update
```

## 4. Создание базы данных PostgreSQL
```sql
CREATE DATABASE VehicleDirectory;
```

## 5. Настройка подключения в appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=VehicleDirectory;Username=your_username;Password=your_password"
  }
}
```

## 6. Запуск приложения
```bash
dotnet run
```

## Примечания
- Убедитесь, что PostgreSQL запущен
- Замените your_username и your_password на реальные учетные данные
- При первом запуске приложение автоматически создаст таблицы в базе данных
