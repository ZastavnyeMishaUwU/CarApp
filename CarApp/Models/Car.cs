using System.ComponentModel.DataAnnotations;

namespace CarApp.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введіть марку автомобіля")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть модель автомобіля")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть рік випуску")]
        [Range(1900, 2026, ErrorMessage = "Рік має бути від 1900 до 2026")]
        public int Year { get; set; }
    }
}