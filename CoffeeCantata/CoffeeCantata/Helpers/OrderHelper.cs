using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeeCantata.Helpers
{
    public class OrderItem
    {
        public Models.Towars Product { get; set; }
        public int Quantity { get; set; }
        public double TotalPrice => Product.Price * Quantity;
        public double DiscountedTotal => TotalPrice - (TotalPrice * Product.ActiveDiscount / 100);
    }

    public class OrderHelper
    {
        public static List<OrderItem> CurrentOrder = new List<OrderItem>();
        public static int CurrentOrderNumber = 0;
        public static string PickupCode = "";

        public static void AddToOrder(Models.Towars product)
        {
            var existing = CurrentOrder.FirstOrDefault(x => x.Product.IDTovar == product.IDTovar);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                CurrentOrder.Add(new OrderItem { Product = product, Quantity = 1 });
            }
        }

        public static void RemoveFromOrder(int productId)
        {
            var item = CurrentOrder.FirstOrDefault(x => x.Product.IDTovar == productId);
            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    CurrentOrder.Remove(item);
                }
            }
        }

        public static void RemoveComplete(int productId)
        {
            var item = CurrentOrder.FirstOrDefault(x => x.Product.IDTovar == productId);
            if (item != null)
            {
                CurrentOrder.Remove(item);
            }
        }

        public static double GetTotalSum()
        {
            return CurrentOrder.Sum(x => x.TotalPrice);
        }

        public static double GetDiscountSum()
        {
            return CurrentOrder.Sum(x => x.TotalPrice - x.DiscountedTotal);
        }

        public static double GetFinalSum()
        {
            return CurrentOrder.Sum(x => x.DiscountedTotal);
        }

        public static int GetTotalItems()
        {
            return CurrentOrder.Sum(x => x.Quantity);
        }

        public static int GetDeliveryDays()
        {
            if (!CurrentOrder.Any())
                return 3;

            bool allInStock = CurrentOrder.All(x => x.Product.StockQuantity > 3);
            return allInStock ? 3 : 6;
        }

        public static void ClearOrder()
        {
            CurrentOrder.Clear();
        }

        public static int GeneratePickupCode()
        {
            Random rand = new Random();
            return rand.Next(1000, 9999);
        }

        public static int GetNextOrderNumber()
        {
            using (var db = new Models.УП_01Entities())
            {
                if (db.Orders.Any())
                {
                    return db.Orders.Max(x => x.OrderNumber) + 1;
                }
                return 1;
            }
        }
    }
}