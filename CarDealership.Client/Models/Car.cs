namespace CarDealership.Client.Models
{
    public class Car
    {
        public Guid Id { get; set; }

        public string Brand { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public decimal Price { get; set; }

        public string Color { get; set; } = string.Empty;
    }
}
