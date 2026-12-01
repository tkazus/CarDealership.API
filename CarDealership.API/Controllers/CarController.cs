
using CarDealership.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarDealership.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CarController : ControllerBase
    {
        private static List<Car> Cars = new List<Car>
        {
            new Car
            {
                Id = Guid.NewGuid(),
                Brand = "BMW",
                Model = "X5",
                Year = 2023,
                Price = 7500000,
                Color = "Black"
            },
            new Car
            {
                Id = Guid.NewGuid(),
                Brand = "Mercedes-Benz",
                Model = "E-Class",
                Year = 2022,
                Price = 6500000,
                Color = "White"
            },
            new Car
            {
                Id = Guid.NewGuid(),
                Brand = "Audi",
                Model = "A6",
                Year = 2024,
                Price = 5800000,
                Color = "Grey"
            }
        };

        // READ: получение всех автомобилей
        [HttpGet]
        public ActionResult<List<Car>> Get()
        {
            return Ok(Cars);
        }

        // READ: получение автомобиля по ID
        [HttpGet("{id:guid}")]
        public ActionResult<Car> Get(Guid id)
        {
            var car = Cars.FirstOrDefault(car => car.Id == id);

            if (car == null)
            {
                return NotFound();
            }

            return Ok(car);
        }

        // CREATE: добавление автомобиля
        [HttpPost]
        public ActionResult<Car> Create(Car car)
        {
            car.Id = Guid.NewGuid();

            Cars.Add(car);

            return Ok(car);
        }

        // UPDATE: изменение автомобиля
        [HttpPut("{id:guid}")]
        public ActionResult<Car> Update(Guid id, Car car)
        {
            var updatingCar = Cars.FirstOrDefault(car => car.Id == id);

            if (updatingCar == null)
            {
                return NotFound();
            }

            updatingCar.Brand = car.Brand;
            updatingCar.Model = car.Model;
            updatingCar.Year = car.Year;
            updatingCar.Price = car.Price;
            updatingCar.Color = car.Color;

            return Ok(updatingCar);
        }

        // DELETE: удаление автомобиля
        [HttpDelete("{id:guid}")]
        public ActionResult Delete(Guid id)
        {
            var car = Cars.FirstOrDefault(car => car.Id == id);

            if (car == null)
            {
                return NotFound();
            }

            Cars.Remove(car);

            return NoContent();
        }
    }
}
