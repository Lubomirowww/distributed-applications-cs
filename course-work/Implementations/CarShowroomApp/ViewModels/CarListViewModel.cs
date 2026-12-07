using System.Collections.Generic;
using CarShowroomApp.Models;

namespace CarShowroomApp.ViewModels
{
    public class CarListViewModel
    {
        public IEnumerable<Car> Cars { get; set; } = new List<Car>();
        public int AccessLevel { get; set; }

        public string? SearchText { get; set; }
        public double? MaxPrice { get; set; }

        public string SortBy { get; set; } = "Price";
        public bool SortDesc { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 4;
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
    }
}