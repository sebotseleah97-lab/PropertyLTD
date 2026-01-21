using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace PropertyLTD.Pages
{
    public class CartModel : PageModel
    {
        // Load the cart from FruitStore
        public List<Fruit> Cart { get; set; } = FruitStoreModel.Cart;

        // Bind properties for Remove and Update actions
        [BindProperty]
        public string RemoveFruit { get; set; }

        [BindProperty]
        public string UpdateFruit { get; set; }

        [BindProperty]
        public int NewQuantity { get; set; }

        public string Message { get; set; }

        // Calculate total price
        public decimal TotalPrice => Cart.Sum(f => f.Price * f.StockQuantity);

        public void OnGet()
        {
            // Cart already loaded from static list
        }

        // Remove fruit from cart
        public IActionResult OnPostRemove()
        {
            var fruit = Cart.FirstOrDefault(f => f.Name == RemoveFruit);
            if (fruit != null)
            {
                var stockFruit = FruitStoreModel.FruitsStock.FirstOrDefault(f => f.Name == fruit.Name);
                if (stockFruit != null)
                    stockFruit.StockQuantity += fruit.StockQuantity;

                Cart.Remove(fruit);
                Message = $"{RemoveFruit} removed from cart!";
            }
            return Page();
        }

        // Update quantity of a fruit in cart
        public IActionResult OnPostUpdate()
        {
            var fruit = Cart.FirstOrDefault(f => f.Name == UpdateFruit);
            var stockFruit = FruitStoreModel.FruitsStock.FirstOrDefault(f => f.Name == UpdateFruit);

            if (fruit != null && stockFruit != null)
            {
                int diff = NewQuantity - fruit.StockQuantity;

                if (diff > 0 && stockFruit.StockQuantity >= diff)
                {
                    fruit.StockQuantity = NewQuantity;
                    stockFruit.StockQuantity -= diff;
                    Message = $"{UpdateFruit} quantity updated!";
                }
                else if (diff < 0)
                {
                    fruit.StockQuantity = NewQuantity;
                    stockFruit.StockQuantity += -diff;
                    Message = $"{UpdateFruit} quantity updated!";
                }
                else if (diff > 0 && stockFruit.StockQuantity < diff)
                {
                    Message = $"Not enough stock to increase {UpdateFruit}!";
                }
            }

            return Page();
        }
    }

    // Fruit class used for cart and stock
    public class Fruit
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
