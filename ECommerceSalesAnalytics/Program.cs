using ECommerceSalesAnalytics.Models;
namespace ECommerceSalesAnalytics
{
    class Program
    {
        static void Main()
        {
            List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };
            var highValueOrders = orders.Where(o => o.TotalAmount > 500);
            Console.WriteLine("High Value Orders:");
            highValueOrders.ToList().ForEach(o =>
            Console.WriteLine($"{o.CustomerName} - {o.TotalAmount}"));
            var deliveredOrders = orders.Where(o => o.IsDelivered);
            Console.WriteLine("\nDelivered Orders: " + deliveredOrders.Count());
            var totalSales = orders.Sum(o => o.TotalAmount);
            Console.WriteLine("\nTotal Sales: " + totalSales);
            var averageSales = orders.Average(o => o.TotalAmount);
            Console.WriteLine("\nAverage Order Value: " + averageSales);
            var electronicsOrders = orders.Where(o => o.Category == "Electronics");
            Console.WriteLine("\nElectronics Orders: " + electronicsOrders.Count());
            var highestOrder = orders.OrderByDescending(o => o.TotalAmount).First();
            Console.WriteLine("\nHighest Order: " + highestOrder.CustomerName + " - " + highestOrder.TotalAmount);
            var categorySales = orders.GroupBy(o => o.Category);
            Console.WriteLine("\nCategory Wise Sales:");
            categorySales.ToList().ForEach(g =>
                Console.WriteLine(g.Key + " - " + g.Sum(o => o.TotalAmount)));
        }
    }

}
