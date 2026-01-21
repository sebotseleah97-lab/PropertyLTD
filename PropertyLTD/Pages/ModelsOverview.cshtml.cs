using Microsoft.AspNetCore.Mvc.RazorPages;
using PropertyLTD.RequirementModels;
using PropertyLTD.ArchitectureModels;
using System.Collections.Generic;

namespace PropertyLTD.Pages
{
    public class ModelsOverviewModel : PageModel
    {
        // Lists to hold Requirement and Architecture Models
        public List<ProductRequirement> Requirements { get; set; } = new List<ProductRequirement>();
        public List<StoreArchitecture> Architectures { get; set; } = new List<StoreArchitecture>();

        // OnGet runs when the page is loaded
        public void OnGet()
        {
            // Sample Requirement Models
            Requirements.Add(new ProductRequirement
            {
                Id = 1,
                Name = "House",
                Description = "3 Bedroom Family House",
                Price = 150000,
                StockQuantity = 2
            });

            Requirements.Add(new ProductRequirement
            {
                Id = 2,
                Name = "Apartment",
                Description = "2 Bedroom Apartment",
                Price = 90000,
                StockQuantity = 5
            });

            // Sample Architecture Models
            Architectures.Add(new StoreArchitecture
            {
                Layer = "UI Layer",
                Responsibility = "Handles the user interface and pages"
            });

            Architectures.Add(new StoreArchitecture
            {
                Layer = "Business Layer",
                Responsibility = "Handles logic and rules of the system"
            });

            Architectures.Add(new StoreArchitecture
            {
                Layer = "Data Layer",
                Responsibility = "Manages database and data storage"
            });
        }
    }
}
