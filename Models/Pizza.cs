namespace PizzaDeliveryAPI.Models
{
    public class Pizza
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string Size { get; set; } = "";
        public string Category { get; set; } = "Veg";
        public int Stock { get; set; } = 10;
        public bool IsAvailable { get; set; } = true;
    }

    
}