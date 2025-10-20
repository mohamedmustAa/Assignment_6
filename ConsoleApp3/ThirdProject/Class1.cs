using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3.ThirdProject
{
    abstract class Discount
    {
        public string Name { get; set; }

        public Discount(string name)
        {
            Name = name;
        }

        public abstract decimal CalculateDiscount(decimal price, int quantity);
    }
    class PercentageDiscount : Discount
    {
        public decimal Percentage { get; set; }

        public PercentageDiscount(decimal percentage)
            : base("Percentage Discount")
        {
            Percentage = percentage;
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }
    }
    class FlatDiscount : Discount
    {
        public decimal FlatAmount { get; set; }

        public FlatDiscount(decimal flatAmount)
            : base("Flat Discount")
        {
            FlatAmount = flatAmount;
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return FlatAmount * Math.Min(quantity, 1);
        }
    }
    class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount()
            : base("Buy One Get One Discount")
        {
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return (price / 2) * (quantity / 2);
        }
    }

}
