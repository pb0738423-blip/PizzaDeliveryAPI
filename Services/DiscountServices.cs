namespace PizzaDeliveryAPI.Services
{
    public class DiscountService
    {
        public decimal GetDiscount(decimal subTotal)
        {
            if (subTotal >= 999) return subTotal * 0.20m;
            if (subTotal >= 499) return subTotal * 0.10m;
            return 0;
        }
    }
}