using CarDealership.Client.Models;
using System.Net.Http.Json;

var httpClient = new HttpClient();

httpClient.BaseAddress = new Uri("https://localhost:7028/");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("АВТОСАЛОН");
    Console.WriteLine("1. Получить все автомобили");
    Console.WriteLine("2. Получить автомобиль по ID");
    Console.WriteLine("3. Добавить автомобиль");
    Console.WriteLine("4. Изменить автомобиль");
    Console.WriteLine("5. Удалить автомобиль");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            await GetAllCars();
            break;

        case "2":
            await GetCarById();
            break;

        case "3":
            await CreateCar();
            break;

        case "4":
            await UpdateCar();
            break;

        case "5":
            await DeleteCar();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Неверный выбор.");
            break;
    }
}

async Task GetAllCars()
{
    var cars = await httpClient.GetFromJsonAsync<List<Car>>("Car");

    if (cars == null || cars.Count == 0)
    {
        Console.WriteLine("Автомобилей нет.");
        return;
    }

    foreach (var car in cars)
    {
        Console.WriteLine(
            $"{car.Id} | {car.Brand} {car.Model} | {car.Year} | {car.Price} | {car.Color}");
    }
}

async Task GetCarById()
{
    Console.Write("Введите ID автомобиля: ");
    var id = Console.ReadLine();

    var response = await httpClient.GetAsync($"Car/{id}");

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine("Автомобиль не найден.");
        return;
    }

    var car = await response.Content.ReadFromJsonAsync<Car>();

    if (car != null)
    {
        Console.WriteLine($"{car.Brand} {car.Model}, {car.Year}, {car.Price}");
    }
}

async Task CreateCar()
{
    var car = ReadCarData();

    var response = await httpClient.PostAsJsonAsync("Car", car);

    if (response.IsSuccessStatusCode)
    {
        var createdCar = await response.Content.ReadFromJsonAsync<Car>();

        Console.WriteLine($"Автомобиль добавлен. ID: {createdCar?.Id}");
    }
    else
    {
        Console.WriteLine("Ошибка при добавлении автомобиля.");
    }
}

async Task UpdateCar()
{
    Console.Write("Введите ID автомобиля для изменения: ");
    var id = Console.ReadLine();

    var car = ReadCarData();

    var response = await httpClient.PutAsJsonAsync($"Car/{id}", car);

    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine("Автомобиль изменён.");
    }
    else
    {
        Console.WriteLine("Автомобиль не найден.");
    }
}

async Task DeleteCar()
{
    Console.Write("Введите ID автомобиля для удаления: ");
    var id = Console.ReadLine();

    var response = await httpClient.DeleteAsync($"Car/{id}");

    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine("Автомобиль удалён.");
    }
    else
    {
        Console.WriteLine("Автомобиль не найден.");
    }
}

Car ReadCarData()
{
    Console.Write("Марка: ");
    var brand = Console.ReadLine() ?? "";

    Console.Write("Модель: ");
    var model = Console.ReadLine() ?? "";

    Console.Write("Год выпуска: ");
    int year = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Цена: ");
    decimal price = decimal.Parse(Console.ReadLine() ?? "0");

    Console.Write("Цвет: ");
    var color = Console.ReadLine() ?? "";

    return new Car
    {
        Brand = brand,
        Model = model,
        Year = year,
        Price = price,
        Color = color
    };
}
