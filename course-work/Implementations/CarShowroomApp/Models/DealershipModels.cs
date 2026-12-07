using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarShowroomApp.Models
{
    public class Showroom
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на автосалона е задължително.")]
        [StringLength(100, ErrorMessage = "Максимум 100 символа.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Градът е задължителен.")]
        [StringLength(60, ErrorMessage = "Максимум 60 символа.")]
        public string City { get; set; } = string.Empty;

        [Required]
        [Range(100.0, 50000.0, ErrorMessage = "Площта трябва да е между 100 и 50000 кв.м.")]
        public double AreaSqMeters { get; set; }

        [Required]
        [Range(1L, 5000L, ErrorMessage = "Капацитетът трябва да е поне 1 автомобил.")]
        public long ParkingCapacity { get; set; }

        [Required]
        public DateTime OpenedAt { get; set; }

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }

    public class Car
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Автосалон")]
        public int ShowroomId { get; set; }

        [ForeignKey(nameof(ShowroomId))]
        public Showroom? Showroom { get; set; }

        [Required(ErrorMessage = "VIN номерът е задължителен.")]
        [StringLength(17, ErrorMessage = "VIN номерът е до 17 символа.")]
        public string Vin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Марката и моделът са задължителни.")]
        [StringLength(120, ErrorMessage = "Максимум 120 символа.")]
        public string MakeAndModel { get; set; } = string.Empty;

        [StringLength(40, ErrorMessage = "Максимум 40 символа.")]
        public string? Color { get; set; }

        [Required]
        [Range(1000.0, 2000000.0, ErrorMessage = "Цената трябва да е между 1000 и 2 000 000.")]
        public double Price { get; set; }

        [Required]
        [Range(0L, 1000000L, ErrorMessage = "Пробегът не може да е отрицателен.")]
        public long MileageKm { get; set; }

        [Required]
        public DateTime ManufacturedDate { get; set; }

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }

    public class Sale
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Автомобил")]
        public int CarId { get; set; }

        [ForeignKey(nameof(CarId))]
        public Car? Car { get; set; }

        [Required(ErrorMessage = "Номерът на договора е задължителен.")]
        [StringLength(25, ErrorMessage = "Максимум 25 символа.")]
        public string ContractNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Името на купувача е задължително.")]
        [StringLength(120, ErrorMessage = "Максимум 120 символа.")]
        public string BuyerName { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Максимум 300 символа.")]
        public string? Notes { get; set; }

        [Required]
        [Range(500.0, 2000000.0, ErrorMessage = "Крайната цена трябва да е положителна.")]
        public double FinalPrice { get; set; }

        [Required]
        [Range(1L, 120L, ErrorMessage = "Гаранцията трябва да е между 1 и 120 месеца.")]
        public long WarrantyMonths { get; set; }

        [Required]
        public DateTime SaleDate { get; set; }
    }
}