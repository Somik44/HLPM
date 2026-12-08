using System.Text;

namespace Lab_3;

class Lab1
{
    public static void Run()
    {
        Console.WriteLine("Система обработки заказов интернет-магазина");
        Console.WriteLine();

        var products = new List<Product>
        {
            new(1, "Кофе", 129.90m, 12),
            new(2, "Наушники", 2490m, 5),
            new(3, "Клавиатура", 1790m, 8),
            new(4, "Мышь", 990m, 15),
            new(5, "Флеш-накопитель", 650m, 10)
        };

        var manager = new OrderManager(products);
        var customer = new Customer(Program.ReadText("Имя покупателя: "));
        var order = new Order(customer);
        bool finished = false;

        while (!finished)
        {
            Console.WriteLine();
            Console.WriteLine("1. Показать товары и остатки");
            Console.WriteLine("2. Добавить товар с указанным количеством");
            Console.WriteLine("3. Добавить несколько разных товаров по одной штуке");
            Console.WriteLine("4. Показать корзину");
            Console.WriteLine("5. Оформить заказ и получить чек");
            Console.WriteLine("0. Отменить заказ и вернуться");

            int choice = Program.ReadInt("Действие: ", 0, 5);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    manager.PrintProducts();
                    break;
                case 2:
                    manager.PrintProducts();
                    int productId = Program.ReadInt("Номер товара: ", 1, products.Count);
                    int quantity = Program.ReadInt("Количество: ", 1, 1000);
                    Product selected = manager.FindProduct(productId);

                    if (manager.AddProduct(order, in selected, ref quantity))
                    {
                        Console.WriteLine($"Добавлено в заказ: {selected.Name}, {quantity} шт.");
                    }
                    else
                    {
                        Console.WriteLine("Товар не добавлен. Проверьте остаток и состояние заказа.");
                    }

                    break;
                case 3:
                    manager.PrintProducts();
                    string numbers = Program.ReadText("Номера товаров через запятую: ");
                    var chosen = new List<Product>();

                    foreach (string part in numbers.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (int.TryParse(part, out int id) && id >= 1 && id <= products.Count)
                        {
                            chosen.Add(manager.FindProduct(id));
                        }
                        else
                        {
                            Console.WriteLine($"Номер «{part}» пропущен.");
                        }
                    }

                    if (chosen.Count > 0)
                    {
                        var selectedProducts = new Product[chosen.Count];

                        for (int i = 0; i < chosen.Count; i++)
                        {
                            selectedProducts[i] = chosen[i];
                        }

                        int added = manager.AddProduct(order, selectedProducts);
                        Console.WriteLine($"Добавлено товаров: {added}.");
                    }
                    else
                    {
                        Console.WriteLine("Не выбрано ни одного товара.");
                    }

                    break;
                case 4:
                    manager.PrintOrder(order);
                    break;
                case 5:
                    if (manager.Checkout(order, out string receipt))
                    {
                        Console.WriteLine(receipt);
                        finished = true;
                    }
                    else
                    {
                        Console.WriteLine(receipt);
                    }

                    break;
                case 0:
                    manager.Cancel(order);
                    Console.WriteLine("Заказ отменён.");
                    finished = true;
                    break;
            }
        }
    }
}

class Product
{
    public Product(int id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; set; }
}

class Customer
{
    public Customer(string name)
    {
        Name = name;
    }

    public string Name { get; }
}

class Order
{
    public Order(Customer customer)
    {
        Customer = customer;
    }

    public Customer Customer { get; }
    public List<OrderLine> Lines { get; } = new();
    public bool IsClosed { get; set; }
}

class OrderLine
{
    public OrderLine(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public Product Product { get; }
    public int Quantity { get; }
    public decimal Total => Product.Price * Quantity;
}

class OrderManager
{
    private readonly List<Product> _products;

    public OrderManager(List<Product> products)
    {
        _products = products;
    }

    public Product FindProduct(int id)
    {
        return _products[id - 1];
    }

    public void PrintProducts()
    {
        Console.WriteLine("Товары на складе:");

        foreach (Product product in _products)
        {
            Console.WriteLine($"{product.Id}. {product.Name} — {product.Price:C2}, остаток: {product.Stock}");
        }
    }

    public bool AddProduct(Order order, Product product)
    {
        return AddProduct(order, product, 1);
    }

    public bool AddProduct(Order order, Product product, int quantity)
    {
        int adjustedQuantity = quantity;
        return AddProduct(order, in product, ref adjustedQuantity);
    }

    public bool AddProduct(Order order, in Product product, ref int quantity)
    {
        if (order.IsClosed || quantity <= 0 || !HasStock(in product, quantity))
        {
            quantity = 0;
            return false;
        }

        int requestedQuantity = quantity;
        quantity = Math.Min(quantity, product.Stock);

        if (quantity < requestedQuantity)
        {
            Console.WriteLine($"Количество скорректировано до доступного остатка: {quantity} шт.");
        }

        product.Stock -= quantity;
        order.Lines.Add(new OrderLine(product, quantity));
        return true;
    }

    public int AddProduct(Order order, params Product[] products)
    {
        int added = 0;

        foreach (Product product in products)
        {
            if (AddProduct(order, product))
            {
                added++;
            }
        }

        return added;
    }

    public decimal CalculateTotal(Order order)
    {
        decimal total = 0;

        foreach (OrderLine line in order.Lines)
        {
            total += line.Total;
        }

        return total;
    }

    public decimal CalculateTotal(Order order, decimal discountPercent)
    {
        decimal discount = Math.Clamp(discountPercent, 0m, 100m);
        return CalculateTotal(order) * (100m - discount) / 100m;
    }

    public void PrintOrder(Order order)
    {
        if (order.Lines.Count == 0)
        {
            Console.WriteLine("Корзина пуста.");
            return;
        }

        Console.WriteLine($"Корзина покупателя {order.Customer.Name}:");

        foreach (OrderLine line in order.Lines)
        {
            Console.WriteLine($"{line.Product.Name}: {line.Quantity} шт. × {line.Product.Price:C2} = {line.Total:C2}");
        }

        Console.WriteLine($"Сумма без скидки: {CalculateTotal(order):C2}");
    }

    public bool Checkout(Order order, out string result)
    {
        if (order.IsClosed || order.Lines.Count == 0)
        {
            result = "Нельзя оформить пустой или закрытый заказ.";
            return false;
        }

        decimal subtotal = CalculateTotal(order);
        decimal discountPercent = subtotal >= 10000m ? 10m : subtotal >= 5000m ? 5m : 0m;
        decimal discount = subtotal - CalculateTotal(order, discountPercent);
        decimal finalTotal = CalculateTotal(order, discountPercent);
        var receipt = new StringBuilder();

        receipt.AppendLine("Итоговый чек");
        receipt.AppendLine($"Покупатель: {order.Customer.Name}");
        receipt.AppendLine(new string('-', 42));

        foreach (OrderLine line in order.Lines)
        {
            receipt.AppendLine($"{line.Product.Name,-22} {line.Quantity,3} × {line.Product.Price,8:C2} {line.Total,10:C2}");
        }

        receipt.AppendLine(new string('-', 42));
        receipt.AppendLine($"Покупка: {subtotal:C2}");
        receipt.AppendLine($"Скидка ({discountPercent}%): {discount:C2}");
        receipt.AppendLine($"К оплате: {finalTotal:C2}");
        order.IsClosed = true;
        result = receipt.ToString();
        return true;
    }

    public void Cancel(Order order)
    {
        if (order.IsClosed)
        {
            return;
        }

        foreach (OrderLine line in order.Lines)
        {
            line.Product.Stock += line.Quantity;
        }

        order.Lines.Clear();
        order.IsClosed = true;
    }

    private static bool HasStock(in Product product, int quantity)
    {
        return product.Stock > 0 && quantity > 0;
    }
}
