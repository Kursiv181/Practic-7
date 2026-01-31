using System;
using System.Collections.Generic;
using System.Linq;

namespace OrdersSystem
{
    
    public class Order
    {
        
        public string OrderNumber { get; set; }
        public string Customer { get; set; }
        public decimal TotalPrice { get; set; }

        
        public Order(string orderNumber, string customer, decimal totalPrice)
        {
            OrderNumber = orderNumber;
            Customer = customer;
            TotalPrice = totalPrice;
        }

        
        public override string ToString()
        {
            return $"Заказ #{OrderNumber}, Клиент: {Customer}, Сумма: {TotalPrice:C}";
        }
    }

    
    public class OrderManager
    {
        
        private List<Order> orders;

        
        public OrderManager()
        {
            orders = new List<Order>();
        }

        
        public void AddOrder(Order order)
        {
            orders.Add(order);
            Console.WriteLine($"Добавлен заказ: {order}");
        }

        
        public List<Order> FindOrdersByCustomer(string customerName)
        {
            
            return orders.Where(o =>
                o.Customer.ToLower().Contains(customerName.ToLower())).ToList();
        }

        
        public decimal CalculateTotalOrdersSum()
        {
            return orders.Sum(o => o.TotalPrice);
        }

        
        public List<Order> GetAllOrders()
        {
            return new List<Order>(orders);
        }

        
        public void DemonstrateStringOperations()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Нет заказов для демонстрации операций со строками.");
                return;
            }

            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ РАБОТЫ СО СТРОКАМИ ===");

            
            Order firstOrder = orders[0];
            string customerName = firstOrder.Customer;

            
            Console.WriteLine($"1. Длина имени клиента '{customerName}': {customerName.Length} символов");

            
            Console.WriteLine($"2. Имя клиента в верхнем регистре: {customerName.ToUpper()}");
            Console.WriteLine($"   Имя клиента в нижнем регистре: {customerName.ToLower()}");

           
            string searchTerm = "ов";
            bool containsSubstring = customerName.Contains(searchTerm);
            Console.WriteLine($"3. Имя клиента содержит '{searchTerm}': {containsSubstring}");

            
            string[] nameParts = customerName.Split(' ');
            Console.WriteLine($"4. Разделение имени клиента по пробелам:");
            for (int i = 0; i < nameParts.Length; i++)
            {
                Console.WriteLine($"   Часть {i + 1}: '{nameParts[i]}'");
            }

            
            string replacedName = customerName.Replace('а', '@').Replace('о', '0');
            Console.WriteLine($"5. Замена символов в имени: {replacedName}");

            
            if (customerName.Length >= 3)
            {
                string firstThreeChars = customerName.Substring(0, 3);
                Console.WriteLine($"6. Первые 3 символа имени: '{firstThreeChars}'");
            }

            
            string searchName = "ива";
            int index = customerName.ToLower().IndexOf(searchName);
            if (index >= 0)
            {
                Console.WriteLine($"7. Подстрока '{searchName}' найдена в имени на позиции {index}");
            }
            else
            {
                Console.WriteLine($"7. Подстрока '{searchName}' не найдена в имени");
            }
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ЗАКАЗАМИ ===\n");

            
            OrderManager orderManager = new OrderManager();

            
            Order order1 = new Order("ORD001", "Иванов Иван", 15000.50m);
            Order order2 = new Order("ORD002", "Петров Петр", 22500.75m);
            Order order3 = new Order("ORD003", "Сидорова Анна", 18000.00m);
            Order order4 = new Order("ORD004", "Иванова Мария", 32000.25m);
            Order order5 = new Order("ORD005", "Алексеев Алексей", 12500.00m);

            
            orderManager.AddOrder(order1);
            orderManager.AddOrder(order2);
            orderManager.AddOrder(order3);
            orderManager.AddOrder(order4);
            orderManager.AddOrder(order5);

            
            Console.WriteLine("\n=== ВСЕ ЗАКАЗЫ ===");
            List<Order> allOrders = orderManager.GetAllOrders();
            foreach (var order in allOrders)
            {
                Console.WriteLine(order);
            }

            
            Console.WriteLine("\n=== ПОИСК ЗАКАЗОВ ПО КЛИЕНТУ ===");

            
            string searchCustomer = "Иванов";
            List<Order> ivanovOrders = orderManager.FindOrdersByCustomer(searchCustomer);
            Console.WriteLine($"Заказы клиентов, содержащих '{searchCustomer}':");
            if (ivanovOrders.Count > 0)
            {
                foreach (var order in ivanovOrders)
                {
                    Console.WriteLine($"  • {order}");
                }
            }
            else
            {
                Console.WriteLine("  Заказы не найдены");
            }

            
            searchCustomer = "Петр";
            List<Order> petrOrders = orderManager.FindOrdersByCustomer(searchCustomer);
            Console.WriteLine($"\nЗаказы клиентов, содержащих '{searchCustomer}':");
            if (petrOrders.Count > 0)
            {
                foreach (var order in petrOrders)
                {
                    Console.WriteLine($"  • {order}");
                }
            }
            else
            {
                Console.WriteLine("  Заказы не найдены");
            }

            
            decimal totalSum = orderManager.CalculateTotalOrdersSum();
            Console.WriteLine($"\n=== ОБЩАЯ СУММА ВСЕХ ЗАКАЗОВ ===");
            Console.WriteLine($"Итого: {totalSum:C}");

            
            orderManager.DemonstrateStringOperations();

            
            Console.WriteLine("\n=== ДОПОЛНИТЕЛЬНАЯ ДЕМОНСТРАЦИЯ ===");

            
            Console.WriteLine("\nПоиск с пустой строкой (должен вернуть все заказы):");
            List<Order> allWithEmptySearch = orderManager.FindOrdersByCustomer("");
            Console.WriteLine($"Найдено заказов: {allWithEmptySearch.Count}");

            
            Console.WriteLine("\nПоиск несуществующего клиента:");
            List<Order> noOrders = orderManager.FindOrdersByCustomer("Несуществующий");
            Console.WriteLine($"Найдено заказов: {noOrders.Count}");

            Console.WriteLine("\n=== ПРОГРАММА ЗАВЕРШЕНА ===");
        }
    }
}