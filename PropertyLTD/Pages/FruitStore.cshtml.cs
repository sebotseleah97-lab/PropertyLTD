using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace PropertyLTD.Pages
{
    public class FruitStoreModel : PageModel
    {
        // Static list keeps the stock
        private static List<Fruit> FruitsStock = new List<Fruit>
        {
            new Fruit { Name = "Apple", Price = 10, StockQuantity = 20 },
            new Fruit { Name = "Banana", Price = 5, StockQuantity = 25 },
            new Fruit { Name = "Orange", Price = 8, StockQuantity = 15 },
            new Fruit { Name = "Grapes", Price = 15, StockQuantity = 10 },
            new Fruit { Name = "Mango", Price = 12, StockQuantity = 18 }
        };

        // Static cart to store purchased fruits
        public static List<Fruit> Cart = new List<Fruit>();

        [BindProperty]
        public string SelectedFruit { get; set; }

        public List<Fruit> Fruits { get; set; } = new List<Fruit>();
        public string Message { get; set; }

        public void OnGet()
        {
            Fruits = FruitsStock;
        }

        // Buy button: reduces stock by 1
        public IActionResult OnPostBuy()
        {
            var fruit = FruitsStock.FirstOrDefault(f => f.Name == SelectedFruit);
            if (fruit != null && fruit.StockQuantity > 0)
            {
                fruit.StockQuantity--;
                Message = $"You bought 1 {fruit.Name}!";
            }
            else
            {
                Message = $"Sorry, {SelectedFruit} is out of stock!";
            }

            Fruits = FruitsStock;
            return Page();
        }

        // Add to Cart button
        public IActionResult OnPostAddToCart()
        {
            var fruit = FruitsStock.FirstOrDefault(f => f.Name == SelectedFruit);
            if (fruit != null && fruit.StockQuantity > 0)
            {
                // Reduce stock and add to cart
                fruit.StockQuantity--;
                var cartFruit = Cart.FirstOrDefault(f => f.Name == fruit.Name);
                if (cartFruit == null)
                {
                    Cart.Add(new Fruit { Name = fruit.Name, Price = fruit.Price, StockQuantity = 1 });
                }
                else
                {
                    cartFruit.StockQuantity++;
                }
                Message = $"{fruit.Name} added to cart!";
            }
            else
            {
                Message = $"Cannot add {SelectedFruit}, out of stock!";
            }

            Fruits = FruitsStock;
            return Page();
        }
    }

    public class Fruit
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
