using System;
using System.Collections.Generic;

namespace InternetShop
{
    // Перечисление категорий товаров
    public enum ProductCategory
    {
        Electronics,
        Books,
        Clothing,
        Food,
        Other
    }

    // Класс Товар
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public double Price { get; private set; }
        public ProductCategory Category { get; private set; }

        public Product(int id, string name, double price, ProductCategory category)
        {
            Id = id;
            Name = name;
            Price = price > 0 ? price : throw new ArgumentException("Цена должна быть положительной");
            Category = category;
        }

        ~Product() // деструктор
        {
            Console.WriteLine($"Объект товара '{Name}' удалён из памяти.");
        }

        public override string ToString()
        {
            return $"{Id}. {Name} ({Category}) - {Price:F2} руб.";
        }
    }

    // Класс элемент заказа
    public class OrderItem
    {
        public Product Product { get; private set; }
        public int Quantity { get; private set; }

        public OrderItem(Product product, int quantity)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            if (quantity <= 0) throw new ArgumentException("Количество должно быть положительным");
            Quantity = quantity;
        }

        public double GetTotal()
        {
            checked // защита от переполнения
            {
                return Product.Price * Quantity;
            }
        }

        public override string ToString()
        {
            return $"{Product.Name} x{Quantity} = {GetTotal():F2} руб.";
        }

        ~OrderItem()
        {
            Console.WriteLine($"Элемент заказа '{Product.Name}' освобождён.");
        }
    }

    // Класс Заказ
    public class Order
    {
        public string CustomerLastName { get; private set; }
        private List<OrderItem> items = new();

        public Order(string customerLastName)
        {
            if (string.IsNullOrWhiteSpace(customerLastName))
                throw new ArgumentException("Фамилия не может быть пустой");
            CustomerLastName = customerLastName.Trim();
        }

        public void AddItem(Product product, int quantity)
        {
            items.Add(new OrderItem(product, quantity));
        }

        public double GetTotalSum()
        {
            double total = 0;
            foreach (var item in items)
            {
                checked
                {
                    total += item.GetTotal();
                }
            }
            return total;
        }

        public void PrintOrder()
        {
            Console.WriteLine($"Заказ клиента: {CustomerLastName}");
            foreach (var item in items)
                Console.WriteLine(item);
            Console.WriteLine($"Итого: {GetTotalSum():F2} руб.\n");
        }

        ~Order()
        {
            Console.WriteLine($"Заказ клиента {CustomerLastName} уничтожен.");
        }
    }

    // Класс Магазин
    public class Store
    {
        public List<Product> Products { get; private set; } = new();
        public List<Order> Orders { get; private set; } = new();

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }

        public Product? FindProductById(int id)
        {
            return Products.Find(p => p.Id == id);
        }

        public void AddOrder(Order order)
        {
            Orders.Add(order);
        }

        public void ShowOrdersByCustomer(string lastName)
        {
            foreach (var order in Orders)
            {
                if (order.CustomerLastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
                {
                    order.PrintOrder();
                    return;
                }
            }
            Console.WriteLine("Заказов с такой фамилией не найдено.\n");
        }

        ~Store()
        {
            Console.WriteLine("Магазин закрыт, все данные очищены.");
        }
    }

    // Основная программа
    class Program
    {
        static void Main()
        {
            Store store = new Store();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Добавить товар");
                Console.WriteLine("2. Показать список товаров");
                Console.WriteLine("3. Создать заказ");
                Console.WriteLine("4. Показать заказы по фамилии");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddProductMenu(store);
                            break;
                        case "2":
                            ShowProducts(store);
                            break;
                        case "3":
                            CreateOrderMenu(store);
                            break;
                        case "4":
                            ShowOrdersMenu(store);
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Неверный ввод.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            Console.WriteLine("Программа завершена.");
        }

        static void AddProductMenu(Store store)
        {
            Console.Write("Введите ID товара (целое число): ");
            int id = ReadInt(1, int.MaxValue);

            Console.Write("Введите название товара: ");
            string name = Console.ReadLine() ?? "Без названия";

            Console.Write("Введите цену товара: ");
            double price = ReadDouble(0.01, 1_000_000);

            Console.WriteLine("Выберите категорию: 0 - Электроника, 1 - Книги, 2 - Одежда, 3 - Еда, 4 - Другое");
            int cat = ReadInt(0, 4);
            ProductCategory category = (ProductCategory)cat;

            store.AddProduct(new Product(id, name, price, category));
            Console.WriteLine("Товар успешно добавлен!");
        }

        static void ShowProducts(Store store)
        {
            if (store.Products.Count == 0)
            {
                Console.WriteLine("Нет товаров.");
                return;
            }

            Console.WriteLine("\nСписок товаров:");
            foreach (var p in store.Products)
                Console.WriteLine(p);
        }

        static void CreateOrderMenu(Store store)
        {
            if (store.Products.Count == 0)
            {
                Console.WriteLine("Сначала добавьте товары!");
                return;
            }

            Console.Write("Введите фамилию клиента: ");
            string lastName = Console.ReadLine() ?? "";

            Order order = new Order(lastName);

            while (true)
            {
                ShowProducts(store);
                Console.Write("Введите ID товара для заказа (0 - завершить): ");
                int id = ReadInt(0, int.MaxValue);
                if (id == 0) break;

                var product = store.FindProductById(id);
                if (product == null)
                {
                    Console.WriteLine("Товар не найден!");
                    continue;
                }

                Console.Write("Введите количество: ");
                int quantity = ReadInt(1, 1000);

                order.AddItem(product, quantity);
            }

            store.AddOrder(order);
            Console.WriteLine("Заказ успешно создан!");
        }

        static void ShowOrdersMenu(Store store)
        {
            Console.Write("Введите фамилию клиента: ");
            string lastName = Console.ReadLine() ?? "";
            store.ShowOrdersByCustomer(lastName);
        }

        // Методы проверки ввода
        static int ReadInt(int min, int max)
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value) || value < min || value > max)
                Console.Write($"Введите корректное число ({min}-{max}): ");
            return value;
        }

        static double ReadDouble(double min, double max)
        {
            double value;
            while (!double.TryParse(Console.ReadLine(), out value) || value < min || value > max)
                Console.Write($"Введите корректное число ({min}-{max}): ");
            return value;
        }
    }
}
